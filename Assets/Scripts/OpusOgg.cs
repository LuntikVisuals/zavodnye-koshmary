// Ogg Opus decoding (the 4.x game's voice lines voice/*.ogg and the base64 Arima voice are Ogg Opus; Android WebView decoded them natively).
// Minimal Ogg demuxer + Concentus (managed libopus port). Output 48 kHz float PCM per channel, pre-skip removed, end trimmed by granule.
using System;
using System.Collections.Generic;
using Concentus.Structs;

namespace WW
{
    public static class OpusOgg
    {
        public static bool IsOpus(byte[] d)
        {
            if (d == null || d.Length < 47 || d[0] != 'O' || d[1] != 'g' || d[2] != 'g' || d[3] != 'S') return false;
            int segs = d[26], off = 27 + segs;
            return off + 8 <= d.Length && d[off] == 'O' && d[off + 1] == 'p' && d[off + 2] == 'u' && d[off + 3] == 's' && d[off + 4] == 'H' && d[off + 5] == 'e' && d[off + 6] == 'a' && d[off + 7] == 'd';
        }
        static IEnumerable<(byte[] pkt, long granule, bool lastInPage)> Packets(byte[] d)
        {
            int p = 0; var cur = new List<byte>();
            while (p + 27 <= d.Length)
            {
                if (d[p] != 'O' || d[p + 1] != 'g' || d[p + 2] != 'g' || d[p + 3] != 'S') yield break;
                long gran = BitConverter.ToInt64(d, p + 6); int segs = d[p + 26]; int lace = p + 27; int body = lace + segs;
                if (body > d.Length) yield break;
                int q = body; var done = new List<byte[]>();
                for (int s = 0; s < segs; s++)
                {
                    int len = d[lace + s]; if (q + len > d.Length) yield break;
                    for (int k = 0; k < len; k++) cur.Add(d[q + k]); q += len;
                    if (len < 255) { done.Add(cur.ToArray()); cur.Clear(); }
                }
                for (int i = 0; i < done.Count; i++) yield return (done[i], gran, i == done.Count - 1);
                p = q;
            }
        }
        public static float[][] Decode(byte[] data)
        {
            int ch = 1, preskip = 0, idx = 0; OpusDecoder dec = null; var outL = new List<float>[2] { new List<float>(), new List<float>() };
            var pcm = new short[5760 * 2]; long lastGran = -1;
            foreach (var (pkt, gran, last) in Packets(data))
            {
                if (idx == 0)
                {
                    if (pkt.Length < 19) return null;
                    ch = Math.Max(1, Math.Min(2, (int)pkt[9])); preskip = pkt[10] | (pkt[11] << 8);
                    dec = OpusDecoder.Create(48000, ch);
                }
                else if (idx >= 2 && pkt.Length > 0)
                {
                    int n = dec.Decode(pkt, 0, pkt.Length, pcm, 0, 5760, false);
                    for (int i = 0; i < n; i++) for (int c = 0; c < ch; c++) outL[c].Add(pcm[i * ch + c] / 32768f);
                    if (last && gran >= 0) lastGran = gran;
                }
                idx++;
            }
            if (dec == null) return null;
            int total = outL[0].Count; int start = Math.Min(preskip, total); int end = total;
            if (lastGran > 0) end = (int)Math.Max(start, Math.Min(total, lastGran));
            var o = new float[ch][];
            for (int c = 0; c < ch; c++) { o[c] = new float[end - start]; outL[c].CopyTo(start, o[c], 0, end - start); }
            return o;
        }
    }
}
