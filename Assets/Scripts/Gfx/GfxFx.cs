// WW engine graphics: blood, decals, particles, weather.
using System.Collections.Generic;
using UnityEngine;
namespace WW.Gfx
{
    public class GfxFx
    {
        readonly Transform parent; Transform root; GfxMap map;
        public GfxFx(Transform p) { parent = p; }
        public void Reset(GfxMap m) { map = m; if (root != null) Object.Destroy(root.gameObject); root = new GameObject("fx").transform; root.SetParent(parent, false); }
        public void Event(int type, float x, float y, float t) { }
        public void BeginSurv() { }
        public void Surv(int i, float x, float y, int st, int hp, bool moving, float t) { }
        public void Frame(float t, float dt) { }
    }
}
