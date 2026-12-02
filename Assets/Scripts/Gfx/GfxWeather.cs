// WW engine graphics: visual-only weather on outdoor rooms (castle garden/yard, park alleys and plazas).
// No vision penalty, no gameplay change. Rain is an unlit overlay so it still reads in the dark.
using System.Collections.Generic;
using UnityEngine;
namespace WW.Gfx
{
    public class GfxWeather
    {
        GfxMap map; Transform root; MeshFilter filter; Mesh mesh; Material mat;
        readonly List<Vector3> v = new List<Vector3>();
        readonly List<Vector2> uv = new List<Vector2>();
        readonly List<Color> col = new List<Color>();
        readonly List<int> tri = new List<int>();
        readonly List<Room> outdoor = new List<Room>();

        public void Reset(GfxMap m, Transform parent)
        {
            if (root != null) Object.Destroy(root.gameObject);
            map = m; mesh = null; filter = null; outdoor.Clear();
            if (m == null || !m.full || m.rooms == null) return;
            for (int i = 0; i < m.rooms.Length; i++) if (m.rooms[i] != null && m.rooms[i].outdoor) outdoor.Add(m.rooms[i]);
            if (outdoor.Count == 0) return;
            var go = new GameObject("weather"); go.transform.SetParent(parent, false);
            root = go.transform;
            filter = go.AddComponent<MeshFilter>();
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = Mat(); r.sortingOrder = 40;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            mesh = new Mesh { name = "rain" };
            filter.sharedMesh = mesh;
        }

        static Material Mat()
        {
            var sh = Shader.Find("Sprites/Default");
            if (sh == null) sh = Shader.Find("Unlit/Transparent");
            var m = new Material(sh != null ? sh : Shader.Find("Sprites/Default")) { name = "ww_rain" };
            m.color = Color.white;
            return m;
        }

        public void Tick(float t)
        {
            if (mesh == null || outdoor.Count == 0 || map == null) return;
            v.Clear(); uv.Clear(); col.Clear(); tri.Clear();
            int TS = map.TS;
            var streak = new Color(0.75f, 0.82f, 0.94f, 0.28f);
            var splash = new Color(0.67f, 0.78f, 0.90f, 0.30f);
            for (int ri = 0; ri < outdoor.Count; ri++)
            {
                var r = outdoor[ri];
                float X = r.x * TS, Y = r.y * TS, W = r.w * TS, H = r.h * TS;
                int n = Mathf.Max(8, r.w * r.h / 2);
                // falling streaks
                for (int i = 0; i < n; i++)
                {
                    float hx = Hash(i * 1.7f + r.x + 3);
                    float hy = Hash(i * 2.9f + r.y + 5);
                    float px = X + Mathf.Repeat(hx * W + t * 90f, W);
                    float py = Y + Mathf.Repeat(hy * H + t * 520f, H);
                    Quad(px, py, px - 3f, py - 14f, 1.1f, streak);
                }
                // ground ripples
                int ns = Mathf.Max(4, n / 3);
                for (int i = 0; i < ns; i++)
                {
                    float ph = Mathf.Repeat(t * 1.6f + Hash(i + r.x + 11), 1f);
                    int slot = Mathf.FloorToInt(t * 1.6f + Hash(i + r.x + 11));
                    float px = X + Hash(i * 3.1f + slot * 7.7f + r.y) * W;
                    float py = Y + Hash(i * 5.3f + slot * 3.3f + r.x) * H;
                    float rw = 1f + ph * 6f, rh = 0.6f + ph * 3f;
                    var c = splash; c.a *= 1f - ph;
                    Ring(px, py, rw, rh, c);
                }
            }
            mesh.Clear();
            if (v.Count == 0) return;
            mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetColors(col); mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
        }

        void Quad(float x0, float y0, float x1, float y1, float half, Color c)
        {
            // a thin billboard along the segment
            float dx = x1 - x0, dy = y1 - y0, len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.1f) return;
            float nx = -dy / len * half, ny = dx / len * half;
            int b = v.Count;
            v.Add(new Vector3(x0 + nx, -(y0 + ny))); v.Add(new Vector3(x0 - nx, -(y0 - ny)));
            v.Add(new Vector3(x1 - nx, -(y1 - ny))); v.Add(new Vector3(x1 + nx, -(y1 + ny)));
            uv.Add(new Vector2(0, 0)); uv.Add(new Vector2(1, 0)); uv.Add(new Vector2(1, 1)); uv.Add(new Vector2(0, 1));
            col.Add(c); col.Add(c); col.Add(c); col.Add(c);
            tri.Add(b); tri.Add(b + 1); tri.Add(b + 2); tri.Add(b); tri.Add(b + 2); tri.Add(b + 3);
        }
        void Ring(float cx, float cy, float rw, float rh, Color c)
        {
            const int n = 8; int b0 = v.Count;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * Mathf.PI * 2 / n, a1 = (i + 1) * Mathf.PI * 2 / n;
                float x0 = cx + Mathf.Cos(a0) * rw, y0 = cy + Mathf.Sin(a0) * rh;
                float x1 = cx + Mathf.Cos(a1) * rw, y1 = cy + Mathf.Sin(a1) * rh;
                float x2 = cx + Mathf.Cos(a1) * (rw - 0.7f), y2 = cy + Mathf.Sin(a1) * (rh - 0.45f);
                float x3 = cx + Mathf.Cos(a0) * (rw - 0.7f), y3 = cy + Mathf.Sin(a0) * (rh - 0.45f);
                int b = v.Count;
                v.Add(new Vector3(x0, -y0)); v.Add(new Vector3(x1, -y1)); v.Add(new Vector3(x2, -y2)); v.Add(new Vector3(x3, -y3));
                uv.Add(Vector2.zero); uv.Add(Vector2.one); uv.Add(Vector2.zero); uv.Add(Vector2.one);
                col.Add(c); col.Add(c); col.Add(c); col.Add(c);
                tri.Add(b); tri.Add(b + 1); tri.Add(b + 2); tri.Add(b); tri.Add(b + 2); tri.Add(b + 3);
            }
        }
        static float Hash(float n)
        {
            float x = Mathf.Sin(n * 127.1f + 311.7f) * 43758.5453f;
            return x - Mathf.Floor(x);
        }
    }
}
