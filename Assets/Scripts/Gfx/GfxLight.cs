// WW engine graphics: own 2D lighting. Lights are visibility fans (CPU ray casts on the game's tile grid, so walls and
// closed doors cast real shadows), accumulated additively in one draw into a low-res light buffer; surfaces multiply by it.
// Everything is one dynamic mesh + one draw call: cheap on mobile GPUs (Adreno 6xx class).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace WW.Gfx
{
    public class GfxLight
    {
        public RenderTexture rt; Material lightMat, texMat; Mesh mesh; CommandBuffer cb;
        readonly List<Vector3> v = new List<Vector3>(4096); readonly List<Color> col = new List<Color>(4096);
        readonly List<Vector4> uOff = new List<Vector4>(4096); readonly List<Vector3> uDir = new List<Vector3>(4096);
        readonly List<Vector4> uP = new List<Vector4>(4096); readonly List<int> tri = new List<int>(12288);
        byte[] solid; int MW, MH, TS; readonly Dictionary<long, Vector2[]> staticFans = new Dictionary<long, Vector2[]>();
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        struct LV { public Vector3 pos; public Vector3 nrm; public Vector4 col; public Vector4 a; public Vector4 b; }
        LV[] vb; static readonly VertexAttributeDescriptor[] layout = {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4) };
        public static bool DebugTex, ForceLDR; public static float LightScaleK = 1; Material dbgMat;
        public Color ambient = Color.black; public int count;
        Mesh expQuad; public Texture expTex; public Color expColor;
        public static int ID_Light = Shader.PropertyToID("_WWLightTex"), ID_Main = Shader.PropertyToID("_WWMainLight"), ID_Flip = Shader.PropertyToID("_WWLightFlip");

        public GfxLight()
        {
            lightMat = new Material(Resources.Load<Shader>("gfx/WWLight")); texMat = new Material(Resources.Load<Shader>("gfx/WWTexLight"));
            mesh = new Mesh { name = "lights" }; cb = new CommandBuffer { name = "WW lights" };
            Shader.SetGlobalVector(ID_Flip, Vector4.zero);
        }
        public void SetMap(GfxMap m)
        {
            MW = m.MW; MH = m.MH; TS = m.TS; solid = new byte[MW * MH]; for (int i = 0; i < solid.Length; i++) solid[i] = m.tiles[i] == 1 ? (byte)1 : (byte)0;
            staticFans.Clear();
            expQuad = new Mesh(); expQuad.SetVertices(new[] { new Vector3(0, 0), new Vector3(MW * TS, 0), new Vector3(MW * TS, -MH * TS), new Vector3(0, -MH * TS) });
            expQuad.SetUVs(0, new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) }); expQuad.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
        }
        // closed doors block light (2 = door closed, 1 = wall)
        public void SetDoor(int tx, int ty, bool closed) { if (solid == null || tx < 0 || ty < 0 || tx >= MW || ty >= MH) return; int i = ty * MW + tx; if (solid[i] != 1) solid[i] = closed ? (byte)2 : (byte)0; }
        bool Solid(int x, int y, bool doors) { if (x < 0 || y < 0 || x >= MW || y >= MH) return true; byte s = solid[y * MW + x]; return s == 1 || (doors && s == 2); }

        public void Begin() { v.Clear(); col.Clear(); uOff.Clear(); uP.Clear(); uDir.Clear(); tri.Clear(); count = 0; }

        // grid ray cast (DDA) from (x,y) along angle a up to r; returns travelled distance, + pen px into the blocking tile
        float Ray(float x, float y, float dx, float dy, float r, float pen, bool doors)
        {
            int tx = Mathf.FloorToInt(x / TS), ty = Mathf.FloorToInt(y / TS);
            if (Solid(tx, ty, doors)) return Mathf.Min(r, pen);
            int sx = dx > 0 ? 1 : -1, sy = dy > 0 ? 1 : -1;
            float tdx = Mathf.Abs(dx) < 1e-6f ? 1e9f : TS / Mathf.Abs(dx), tdy = Mathf.Abs(dy) < 1e-6f ? 1e9f : TS / Mathf.Abs(dy);
            float nx = dx > 0 ? ((tx + 1) * TS - x) / dx : (Mathf.Abs(dx) < 1e-6f ? 1e9f : (tx * TS - x) / dx);
            float ny = dy > 0 ? ((ty + 1) * TS - y) / dy : (Mathf.Abs(dy) < 1e-6f ? 1e9f : (ty * TS - y) / dy);
            while (true)
            {
                float t; if (nx < ny) { t = nx; nx += tdx; tx += sx; } else { t = ny; ny += tdy; ty += sy; }
                if (t >= r) return r;
                if (Solid(tx, ty, doors)) return Mathf.Min(r, t + pen);
            }
        }
        static readonly List<Vector2> tmp = new List<Vector2>(1024);
        // visibility fan endpoints (offsets from centre) for an arc
        void Fan(float x, float y, float r, float a0, float a1, float stepDeg, bool doors, List<Vector2> outPts)
        {
            outPts.Clear(); float span = a1 - a0; int n = Mathf.Max(3, Mathf.CeilToInt(span * Mathf.Rad2Deg / stepDeg));
            for (int i = 0; i <= n; i++) { float a = a0 + span * i / n; float dx = Mathf.Cos(a), dy = Mathf.Sin(a); float d = Ray(x, y, dx, dy, r, 12f, doors); outPts.Add(new Vector2(dx * d, dy * d)); }
        }
        /// <summary>Adds a light in game coordinates. face/half in radians (half&lt;0 = full circle). shadows: 0 none, 1 dynamic (doors too), 2 static (cached, walls only)</summary>
        public void Add(float x, float y, float r, Color c, float intensity, float face, float half, int shadows, float falloffPow = 1.6f, float innerFrac = 0f, float softDeg = 10f)
        {
            if (intensity <= 0.002f || r < 2 || solid == null) return;
            count++;
            bool full = half < 0 || half >= Mathf.PI - 0.01f;
            float a0 = full ? 0 : face - half - softDeg * Mathf.Deg2Rad * 0.5f, a1 = full ? Mathf.PI * 2 : face + half + softDeg * Mathf.Deg2Rad * 0.5f;
            List<Vector2> pts;
            if (shadows == 0) { tmp.Clear(); int n = full ? 24 : 12; for (int i = 0; i <= n; i++) { float a = a0 + (a1 - a0) * i / n; tmp.Add(new Vector2(Mathf.Cos(a) * r * 1.1f, Mathf.Sin(a) * r * 1.1f)); } pts = tmp; }
            else if (shadows == 2)
            {
                long key = ((long)Mathf.RoundToInt(x) * 100000 + Mathf.RoundToInt(y)) * 1000 + Mathf.RoundToInt(r);
                if (!staticFans.TryGetValue(key, out var arr)) { Fan(x, y, r, 0, Mathf.PI * 2, GfxQuality.StaticRayDeg, false, tmp); arr = tmp.ToArray(); staticFans[key] = arr; }
                tmp.Clear(); tmp.AddRange(arr); pts = tmp;
            }
            else { Fan(x, y, r, a0, a1, GfxQuality.RayDeg, true, tmp); pts = tmp; }
            float co = full ? -2f : Mathf.Cos(half + softDeg * Mathf.Deg2Rad * 0.5f), ci = full ? -2f : Mathf.Cos(Mathf.Max(0, half - softDeg * Mathf.Deg2Rad * 0.5f));
            var p = new Vector4(co, ci, innerFrac, 0); var dir = new Vector3(Mathf.Cos(face), Mathf.Sin(face), innerFrac);
            var cc = new Color(c.r, c.g, c.b, intensity);
            int b = v.Count;
            v.Add(new Vector3(x, -y)); col.Add(cc); uOff.Add(new Vector4(0, 0, r, falloffPow)); uP.Add(p); uDir.Add(dir);
            for (int i = 0; i < pts.Count; i++) { var o = pts[i]; v.Add(new Vector3(x + o.x, -(y + o.y))); col.Add(cc); uOff.Add(new Vector4(o.x, o.y, r, falloffPow)); uP.Add(p); uDir.Add(dir); }
            for (int i = 0; i + 1 < pts.Count; i++) { tri.Add(b); tri.Add(b + 1 + i); tri.Add(b + 2 + i); }
        }

        public string Dbg() { var sb = new System.Text.StringBuilder("v=" + v.Count + " t=" + tri.Count); for (int i = 0; i < Mathf.Min(6, v.Count); i++) sb.Append(" [" + v[i] + " o=" + uOff[i] + " p=" + uP[i] + " c=" + col[i] + "]"); return sb.ToString(); }
        // renders the light buffer for the camera (same view as the scene camera)
        public void Render(Camera cam, Vector2 mainLight, float mainR, float mainK)
        {
            int w = Mathf.Max(64, Mathf.RoundToInt(cam.pixelWidth * GfxQuality.LightScale)), h = Mathf.Max(64, Mathf.RoundToInt(cam.pixelHeight * GfxQuality.LightScale));
            if (rt == null || rt.width != w || rt.height != h || (ForceLDR && rt.format != RenderTextureFormat.ARGB32))
            {
                if (rt != null) rt.Release();
                // half float when the GPU can blend it (Adreno/Mali/desktop); else 8 bit storing light/2 (overbright up to 2x)
                bool half = SystemInfo.IsFormatSupported(UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat, UnityEngine.Experimental.Rendering.GraphicsFormatUsage.Blend) && !ForceLDR;
                LightScaleK = half ? 1f : 0.5f;
                rt = new RenderTexture(w, h, 0, half ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { name = "WWLight", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; rt.Create();
                Debug.Log("WW_GFX light buffer " + w + "x" + h + " " + rt.format);
            }
            int nv = v.Count; if (vb == null || vb.Length < nv) vb = new LV[Mathf.NextPowerOfTwo(Mathf.Max(nv, 1024))];
            for (int i = 0; i < nv; i++) { var c = col[i]; vb[i] = new LV { pos = v[i], nrm = uDir[i], col = new Vector4(c.r, c.g, c.b, c.a), a = uOff[i], b = uP[i] }; }
            mesh.Clear();
            mesh.SetVertexBufferParams(nv, layout);
            mesh.SetVertexBufferData(vb, 0, 0, nv, 0, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds);
            mesh.SetIndexBufferParams(tri.Count, IndexFormat.UInt32);
            mesh.SetIndexBufferData(tri, 0, 0, tri.Count, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds);
            mesh.subMeshCount = 1; mesh.SetSubMesh(0, new SubMeshDescriptor(0, tri.Count), MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices);
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(1e6f, 1e6f, 10));
            cb.Clear(); cb.SetRenderTarget(rt); cb.ClearRenderTarget(false, true, ambient * LightScaleK); Shader.SetGlobalFloat("_WWLightK", LightScaleK);
            cb.SetViewProjectionMatrices(cam.worldToCameraMatrix, GL.GetGPUProjectionMatrix(cam.projectionMatrix, true));
            if (expTex != null && expQuad != null && expColor.a > 0.001f) { texMat.mainTexture = expTex; texMat.color = new Color(expColor.r, expColor.g, expColor.b, expColor.a * LightScaleK); cb.DrawMesh(expQuad, Matrix4x4.identity, texMat, 0, 0); }
            if (tri.Count > 0) { if (DebugTex && dbgMat == null) { dbgMat = new Material(texMat.shader); dbgMat.mainTexture = Texture2D.whiteTexture; dbgMat.color = new Color(1, 0, 0, 0.3f); } cb.DrawMesh(mesh, Matrix4x4.identity, DebugTex ? dbgMat : lightMat, 0, 0); }
            Graphics.ExecuteCommandBuffer(cb);
            Shader.SetGlobalTexture(ID_Light, rt);
            Shader.SetGlobalVector(ID_Main, new Vector4(mainLight.x, mainLight.y, mainR, mainK));
        }
    }

    // quality presets (Low / Medium / High). Android defaults to Medium (Adreno 619-class GPUs), desktop to High.
    public static class GfxQuality
    {
        public enum Q { Low, Medium, High }
        public static Q Level = Application.isMobilePlatform ? Q.Medium : Q.High;
        public static float LightScale => Level == Q.Low ? 0.33f : Level == Q.Medium ? 0.5f : 0.75f;
        public static float RayDeg => Level == Q.Low ? 2.0f : Level == Q.Medium ? 1.0f : 0.5f;
        public static float StaticRayDeg => Level == Q.Low ? 2.0f : Level == Q.Medium ? 1.0f : 0.5f;
        public static int MaxLamps => Level == Q.Low ? 6 : Level == Q.Medium ? 12 : 24;
        public static bool Bloom => Level != Q.Low;
        public static bool Grain => Level != Q.Low;
        public static bool Chroma => Level == Q.High;
        public static int Particles => Level == Q.Low ? 40 : Level == Q.Medium ? 120 : 300;
        public static void Parse(string s)
        {
            if (string.IsNullOrEmpty(s)) return; s = s.ToLowerInvariant();
            if (s.StartsWith("l")) Level = Q.Low; else if (s.StartsWith("m")) Level = Q.Medium; else if (s.StartsWith("h")) Level = Q.High;
        }
    }
}
