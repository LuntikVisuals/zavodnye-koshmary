// WW engine graphics: characters with engine art (sprite sheets with normal maps, animated from the game state).
using System.Collections.Generic;
using UnityEngine;
namespace WW.Gfx
{
    public class GfxChars
    {
        readonly Transform root;
        public GfxChars(Transform parent) { root = new GameObject("chars").transform; root.SetParent(parent, false); }
        public void Begin() { }
        public void Surv(string id, float x, float y, float face, int st, bool moving, bool sprint, int hp, float alpha, bool busy, float burst, bool you, float t) { }
        public void Killer(string id, float x, float y, float face, bool moving, float alpha, float swing, float lunge, float wipe, float stun, bool you, string carry, float t) { }
        public void End() { }
    }
}
