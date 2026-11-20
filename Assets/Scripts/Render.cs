// renderGame / renderDark / computeVision — port of i_render.js (v4.0.1). Draws through Cv (UI Toolkit) at device resolution;
// the darkness mask is a GPU render texture built exactly like the canvas 'destination-out' version (Dark.cs).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;

namespace WW
{
    public class Vis { public float x, y, face, near, len, half; public List<float> cone = new List<float>(), circ = new List<float>(); }

    public static partial class Dr
    {
        public static float W, H, VS = 1;
        public static void Resize(float w, float h) { W = w; H = h; VS = clamp(H / 380f, 0.72f, 2.2f); if (W / VS < 520) VS = W / 520; }
        public static Ent viewEnt() { if (G.role == 'k') return G.you; var y = (Surv)G.you; if (y.state == "dead" || y.state == "escaped") return (Ent)G.spect ?? y; return y; }
        public static Vector3 viewParams(Ent e)
        {
            if (e is Killer k) { if (Game.kBlindP(k)) return new Vector3(58, 92, 0.55f); if (k.count > 0) return new Vector3(30, 40, 0.3f); return new Vector3(200, 370, 0.62f); }
            var s = (Surv)e; var ch = e.ch; float len = 255 * ch.light, half = ch.id == "pavel" ? 0.62f : 0.5f, near = 74;
            if (G.outage > 0) { len *= 0.55f; near *= 0.75f; }
            if (s.state == "hidden") { len = 120; half = 0.4f; near = 46; }
            if (s.state == "downed" || s.state == "carried") { len = 110; near = 60; }
            if (s.state == "stage") { len = 150; near = 90; }
            return new Vector3(near, len, half);
        }
        public static Vis computeVision(Ent e, byte[] mark, int nCone, int nCirc)
        {
            var p = viewParams(e); var v = new Vis { x = e.x, y = e.y, face = e.face, near = p.x, len = p.y, half = p.z };
            for (int i = 0; i <= nCone; i++) { float a = e.face - v.half + 2 * v.half * i / nCone; float d = castRay(e.x, e.y, a, v.len, mark); v.cone.Add(e.x + Mathf.Cos(a) * d); v.cone.Add(e.y + Mathf.Sin(a) * d); }
            for (int i = 0; i < nCirc; i++) { float a = i / (float)nCirc * TAU; float d = castRay(e.x, e.y, a, v.near, mark); v.circ.Add(e.x + Mathf.Cos(a) * d); v.circ.Add(e.y + Mathf.Sin(a) * d); }
            return v;
        }
        public static bool canView(Vis v, float x, float y)
        {
            float d = dxy(v.x, v.y, x, y); if (d > 520) return false;
            if (d < v.near) return los(v.x, v.y, x, y);
            bool inCone = d < v.len && Mathf.Abs(angDiff(v.face, Mathf.Atan2(y - v.y, x - v.x))) < v.half + 0.06f;
            if (!inCone && !(litAt(x, y, G) > 0.22f) && !crossLit(x, y)) return false;
            return los(v.x, v.y, x, y);
        }
        public static bool crossLit(float x, float y) => false;            // v3.x cross-map lights: none on the ported maps yet
        public static bool lampHidden(Lamp l, Ent V) => false;
        static void polyPath(Cv c, List<float> pts, float ox, float oy) { c.beginPath(); c.moveTo(ox, oy); for (int i = 0; i < pts.Count; i += 2) c.lineTo(pts[i], pts[i + 1]); c.closePath(); }

        public static Vis vis; public static float camX, camY, x0, y0, vw, vh;
        public static Texture mapTex; public static string mapTexId;
        static readonly List<Ent> ents = new List<Ent>(); static readonly List<Killer> kShown = new List<Killer>(); static readonly Dictionary<Killer, float> kA = new Dictionary<Killer, float>();

        /// whole frame: c is in CSS px (root scale = DPR); dark = darkness RT (already rendered by Dark.Build)
        public static float shx, shy;
        /// camera + vision for this frame (before the darkness mask is built)
        public static Ent Prepare(float dt)
        {
            var V = viewEnt();
            G.cam.x += (V.x - G.cam.x) * Mathf.Min(1, dt * 8); G.cam.y += (V.y - G.cam.y) * Mathf.Min(1, dt * 8);
            if (Mathf.Abs(V.x - G.cam.x) > 400 || Mathf.Abs(V.y - G.cam.y) > 400) { G.cam.x = V.x; G.cam.y = V.y; }
            shx = 0; shy = 0; if (G.shake > 0 && Save.Set("shake", 1) != 0) { shx = rnd(-1, 1) * G.shake * 9; shy = rnd(-1, 1) * G.shake * 9; }
            camX = G.cam.x + shx / VS; camY = G.cam.y + shy / VS; vw = W / VS; vh = H / VS; x0 = camX - vw / 2; y0 = camY - vh / 2;
            bool markOK = G.role == 'k' || V == G.you;
            vis = computeVision(V, markOK ? G.explored : null, 48, 40);
            return V;
        }
        /// whole frame: c is in CSS px (root scale = DPR); dark = darkness RT (built by Dark.Build after Prepare)
        public static void renderGame(Cv c, Texture dark)
        {
            var V = viewEnt(); float t = G.t; float cx = camX, cy = camY;
            c.setTransform(1, 0, 0, 1, 0, 0); c.fillCol = "#000"; c.fillRect(0, 0, W, H);
            c.setTransform(VS, 0, 0, VS, W / 2 - cx * VS, H / 2 - cy * VS);
            float sx0 = clamp(x0, 0, MW * TS), sy0 = clamp(y0, 0, MH * TS), sx1 = clamp(x0 + vw, 0, MW * TS), sy1 = clamp(y0 + vh, 0, MH * TS);
            if (mapTexId != CUR_MAP) { mapTex = Resources.Load<Texture2D>("Art/map_" + CUR_MAP); mapTexId = CUR_MAP; }
            if (sx1 > sx0 && sy1 > sy0) c.drawImage(mapTex, sx0, sy0, sx1 - sx0, sy1 - sy0, sx0 / (MW * TS), sy0 / (MH * TS), sx1 / (MW * TS), sy1 / (MH * TS));
            bool inView(float x, float y, float m) => x > x0 - m && x < x0 + vw + m && y > y0 - m && y < y0 + vh + m;
            foreach (var d in DOORLIST) { float px = d.x * TS, py = d.y * TS; if (!inView(px, py, 40)) continue; drawDoor(c, d, px, py); }
            foreach (var g in G.gates) { if (!inView(g.x, g.y, 80)) continue; drawGate(c, g, t); }
            foreach (var g in G.gens) { if (!inView(g.x, g.y, 40)) continue; drawGen(c, g, t, Game.dist(V, new Surv { x = g.x, y = g.y }) < 140); }
            foreach (var h in G.hides) { if (h.shake > 0 && inView(h.x, h.y, 30)) { if (h.type == "locker") { c.fillCol = "#050405"; c.fillRect(h.tx * TS, h.ty * TS, TS, TS); drawLocker(c, h.tx * TS, h.ty * TS, 1); } else { c.fillCol = "rgba(200,200,200,.5)"; for (int i = 0; i < 3; i++) c.fillRect(h.x + rnd(-16, 16), h.y + rnd(-16, 16), 2, 2); } } }
            foreach (var it in G.items) { if (!inView(it.x, it.y, 30)) continue; float b = Mathf.Sin(t * 3 + it.x) * 2; c.fillCol = "rgba(255,230,150,.18)"; c.beginPath(); c.arc(it.x, it.y, 13, 0, TAU); c.fill(); drawItemIcon(c, it.type, it.x, it.y + b, 15); }
            foreach (var n in G.notes) { if (!inView(n.x, n.y, 30)) continue; float b = Mathf.Sin(t * 2.4f + n.x) * 1.5f, gl = 0.22f + Mathf.Sin(t * 4 + n.y) * 0.08f; c.fillCol = "rgba(180,230,255," + gl.ToString("0.000") + ")"; c.beginPath(); c.arc(n.x, n.y, 14, 0, TAU); c.fill(); c.save(); c.translate(n.x, n.y + b); c.rotate(-0.18f); c.fillCol = "#e8e0c8"; c.fillRect(-7, -9, 14, 18); c.fillCol = "#d0c6a8"; c.fillRect(3, -9, 4, 4); c.fillCol = "#6a604c"; for (int k2 = -5; k2 <= 5; k2 += 3) c.fillRect(-5, k2, 9, 1); c.restore(); }
            foreach (var tp in G.traps) { if (!inView(tp.x, tp.y, 30)) continue; c.strokeCol = "#888"; c.lineWidth = 2; c.beginPath(); c.arc(tp.x, tp.y, 9, 0, TAU); c.stroke(); c.fillCol = "#bbb"; for (int i = 0; i < 8; i++) { float a = i / 8f * TAU; c.fillRect(tp.x + Mathf.Cos(a) * 9 - 1, tp.y + Mathf.Sin(a) * 9 - 1, 2, 2); } c.fillCol = "#e33"; c.beginPath(); c.arc(tp.x, tp.y, 3, 0, TAU); c.fill(); }
            foreach (var d in G.decoys) { float f = Mathf.Min(1, d.t / 0.6f); float x = lerp(d.x0, d.x, f), y = lerp(d.y0, d.y, f) - Mathf.Sin(f * Mathf.PI) * 24; drawItemIcon(c, "decoy", x, y, 12); }
            ents.Clear(); kShown.Clear(); kA.Clear();
            foreach (var s in G.surv)
            {
                if (s.state == "dead" || s.state == "escaped" || s.state == "hidden" || s.state == "vent" || s.state == "carried" || s.state == "tent") continue;
                if (!inView(s.x, s.y, 40)) continue;
                bool show = s == V || canView(vis, s.x, s.y); if (G.role == 'k' && s.invis > 0) show = false; if (show) ents.Add(s);
            }
            foreach (var k in G.killers)
            {
                if (k.gone) continue; bool kShow = false; float kAlpha = 1;
                if (inView(k.x, k.y, 60) && k.channel <= 0.05f)
                {
                    kShow = V == k || canView(vis, k.x, k.y) || (G.role == 'k' && k.half != null && k.partner == V);
                    if (kShow && V != k && k.unseen > 0) { float dd = Game.dist(V, k); if (dd > 95) { if (G.litByFlashlight(k)) kAlpha = 0.4f; else kShow = false; } }
                }
                if (kShow) { ents.Add(k); kShown.Add(k); kA[k] = kAlpha; }
            }
            ents.Sort((a, b) => a.y.CompareTo(b.y));
            foreach (var e in ents)
            {
                if (e is Surv s)
                {
                    if (s.state == "stage") { c.strokeCol = "#d4a52a"; c.lineWidth = 2; c.strokeRect(s.x - 16, s.y - 16, 32, 32); }
                    if (s.invis > 0) c.globalAlpha = 0.4f; drawSurvTop(c, s, t); c.globalAlpha = 1;
                    if (s.state == "stage") { c.strokeCol = "#d4a52a"; c.lineWidth = 2; for (int i = -12; i <= 12; i += 6) { c.beginPath(); c.moveTo(s.x + i, s.y - 16); c.lineTo(s.x + i, s.y + 16); c.stroke(); } }
                    if (s.cocoon > 0 || s.webbed) drawCocoon(c, s, t);
                    if (s.trapped > 0) { c.strokeCol = "#bbb"; c.lineWidth = 2; c.beginPath(); c.arc(s.x, s.y + 4, 10, 0, TAU); c.stroke(); }
                }
                else
                {
                    var k = (Killer)e; float ka = kA[k]; if (ka < 1) c.globalAlpha = ka; drawKillTop(c, k, t); c.globalAlpha = 1;
                    if (k == V && k.unseen > 0) { c.strokeCol = "rgba(168,216,255,.5)"; c.lineWidth = 1.5f; c.beginPath(); c.arc(k.x, k.y, 24, 0, TAU); c.stroke(); }
                    if (G.role == 'k' && k != V && k.half != null && k.partner == V) { c.fillCol = "#ffcf4a"; c.font = "bold 9px sans-serif"; c.textAlign = "center"; c.fillText(k.half == "cat" ? "КОШКА" : "ПЁС", k.x, k.y - 24); }
                }
            }
            drawFx(c, t);
            // darkness (GPU mask, same maths as renderDark)
            c.setTransform(1, 0, 0, 1, 0, 0); c.globalAlpha = 1; c.drawImage(dark, 0, 0, W, H);
            c.setTransform(VS, 0, 0, VS, W / 2 - cx * VS, H / 2 - cy * VS);
            // warm light tint ('lighter' — drawn as soft additive-looking glows)
            foreach (var l in LAMPS) { if (l.cur < 0.05f || !inView(l.x, l.y, l.r) || lampHidden(l, V)) continue; var g = c.createRadialGradient(l.x, l.y, 0, l.x, l.y, l.r * 0.8f); g.addColorStop(0, hexA(l.col, 0.10f * l.cur)); g.addColorStop(1, "rgba(0,0,0,0)"); c.fillCol = g; c.beginPath(); c.arc(l.x, l.y, l.r * 0.8f, 0, TAU); c.fill(); }
            if (V is Surv) { var g = c.createRadialGradient(V.x, V.y, 10, V.x, V.y, vis.len); g.addColorStop(0, "rgba(255,230,170,.10)"); g.addColorStop(1, "rgba(255,230,170,0)"); c.fillCol = g; polyPath(c, vis.cone, V.x, V.y); c.fill(); }
            // overlays above dark
            if (V is Surv)
            {
                foreach (var k in G.killers)
                {
                    if (k.gone) continue;
                    if (!kShown.Contains(k) && k.channel <= 0 && Game.dist(V, k) < 560 && los(V.x, V.y, k.x, k.y) && (k.unseen <= 0 || Mathf.Sin(t * 1.7f + k.x * 0.01f) > 0.82f) && !(k.half == "cat" && !(k.mergeT > 0)) && !(k.count > 0))
                    { float px = -Mathf.Sin(k.face) * 4.5f, py = Mathf.Cos(k.face) * 4.5f; float ex = k.x + Mathf.Cos(k.face) * 9, ey = k.y + Mathf.Sin(k.face) * 9; float a = 0.55f + 0.45f * Mathf.Sin(t * 2.3f); glowDot(c, ex + px, ey + py, 2.2f, k.ch.eye, a); glowDot(c, ex - px, ey - py, 2.2f, k.ch.eye, a); }
                    if (G.revealKiller > 0) aura(c, k.x, k.y, 18, "#ff3040", t);
                }
                foreach (var s in G.surv)
                {
                    if (s == V || s.state == "dead" || s.state == "escaped") continue;
                    if (s.state == "downed" || s.state == "stage" || s.state == "carried") aura(c, s.x, s.y, 12, "#ffd23a", t);
                    else if (!ents.Contains(s) && s.state != "hidden" && s.state != "vent") { c.fillCol = "rgba(120,220,255,.35)"; c.beginPath(); c.arc(s.x, s.y, 4, 0, TAU); c.fill(); }
                }
                foreach (var n in G.notes)
                {
                    float dd = dxy(V.x, V.y, n.x, n.y); if (dd > 620 || !inView(n.x, n.y, 30)) continue; float a = (0.35f + 0.25f * Mathf.Sin(t * 3 + n.x)) * clamp(1.25f - dd / 620, 0.25f, 1);
                    var g = c.createRadialGradient(n.x, n.y, 0, n.x, n.y, 26); g.addColorStop(0, "rgba(170,225,255," + (a * 0.55f).ToString("0.000") + ")"); g.addColorStop(1, "rgba(0,0,0,0)"); c.fillCol = g; c.beginPath(); c.arc(n.x, n.y, 26, 0, TAU); c.fill();
                    c.globalAlpha = a * 0.8f; c.save(); c.translate(n.x, n.y + Mathf.Sin(t * 2.4f + n.x) * 1.5f); c.rotate(-0.18f); c.fillCol = "#e8e0c8"; c.fillRect(-6, -8, 12, 16); c.restore(); c.globalAlpha = 1;
                }
            }
            else
            {
                foreach (var sc2 in G.scratches) { if (!inView(sc2.x, sc2.y, 20)) continue; float a = 1 - sc2.t / 7; c.strokeCol = "rgba(255,40,60," + a * 0.75f + ")"; c.lineWidth = 1.6f; c.save(); c.translate(sc2.x, sc2.y); c.rotate(sc2.a); c.beginPath(); for (int i = -1; i <= 1; i++) { c.moveTo(-5, i * 3); c.lineTo(5, i * 3 + 1.5f); } c.stroke(); c.restore(); }
                foreach (var s in G.surv)
                {
                    if (s.state == "dead" || s.state == "escaped" || s.state == "hidden" || s.state == "vent") continue;
                    if ((G.revealSurv > 0 && s.invis <= 0) || s.revealT > 0 || s.state == "stage" || s.state == "downed") aura(c, s.x, s.y, 12, s.state == "stage" ? "#ffd23a" : "#ff3a5a", t);
                }
                var Vk = (Killer)V; bool deaf = Game.kDeafP(Vk), blind = Game.kBlindP(Vk);
                if (!deaf) foreach (var n in G.noises)
                    {
                        if (n.t > 1.6f || n.kind == "walk") continue; if (dxy(V.x, V.y, n.x, n.y) > (blind ? n.r * 1.6f + 300 : n.r + 120)) continue; float f = n.t / 1.6f;
                        c.strokeCol = "rgba(255,60,60," + (1 - f) + ")"; c.lineWidth = 3; c.beginPath(); c.arc(n.x, n.y, 10 + f * 40, 0, TAU); c.stroke(); c.fillCol = "rgba(255,80,80," + (1 - f) + ")"; c.font = "bold 16px sans-serif"; c.textAlign = "center"; c.fillText("!", n.x, n.y + 6);
                    }
            }
            var Y = G.you;
            if (Y is Surv ys && ys.chan != null) progRing(c, ys.x, ys.y - 26, ys.chan.t / ys.chan.dur, ys.chan.type == "pray" ? "#ffe9a8" : "#bfe8ff");
            if (Y is Surv ya && ya.act != null) { var a = ya.act; float f = a.type == "gate" ? ((Gate)a.o).prog : a.t / a.dur; progRing(c, ya.x, ya.y - 26, f, "#7fe0ff"); }
            if (Y is Killer yk) { if (yk.search != null) progRing(c, yk.x, yk.y - 30, 1 - yk.search.t / 0.9f, "#ff5a6a"); if (yk.channel > 0) progRing(c, yk.x, yk.y - 30, 1 - yk.channel / (yk.channelMax != 0 ? yk.channelMax : 1.1f), yk.ch.id == "springtrap" ? "#d8d27a" : "#c8ff4a"); if (yk.count > 0) progRing(c, yk.x, yk.y - 30, 1 - yk.count / 5, "#bfe8ff"); }
            foreach (var s in G.surv) { if (s.state == "downed" && inView(s.x, s.y, 20)) progRing(c, s.x, s.y - 22, s.bleed / 45, "#ff8a3a"); if (s.state == "stage" && inView(s.x, s.y, 20)) progRing(c, s.x, s.y - 24, s.stageT / (s.stageMax != 0 ? s.stageMax : (G.duo ? 50 : 40)), "#ff3a4a"); if (s.state == "carried" && s == G.you) progRing(c, s.x, s.y - 34, s.wiggle, "#7fe0ff"); }
            // screen space
            c.setTransform(1, 0, 0, 1, 0, 0);
            edgeMarkers(c, V, cx, cy);
            if (G.role == 'k') { c.fillCol = "rgba(120,0,20,.13)"; c.fillRect(0, 0, W, H); }
            bool inj = V is Surv vs && vs.hp == 1;
            { var vg = c.createRadialGradient(W / 2, H / 2, H * 0.35f, W / 2, H / 2, Mathf.Max(W, H) * 0.72f); vg.addColorStop(0, "rgba(0,0,0,0)"); vg.addColorStop(1, inj ? "rgba(70,0,0,.75)" : "rgba(0,0,0,.7)"); c.fillCol = vg; c.fillRect(0, 0, W, H); }
            if (G.beat > 0 && V is Surv) { float f = G.beat * 0.35f; var g = c.createRadialGradient(W / 2, H / 2, H * 0.3f, W / 2, H / 2, Mathf.Max(W, H) * 0.7f); g.addColorStop(0, "rgba(0,0,0,0)"); g.addColorStop(1, "rgba(200,0,20," + f + ")"); c.fillCol = g; c.fillRect(0, 0, W, H); }
            if (V is Surv v2 && v2.state == "hidden") drawHideOverlay(c, v2);
            if (V is Surv v3 && (v3.state == "downed" || v3.state == "stage" || v3.state == "carried")) { c.fillCol = "rgba(90,0,0,.25)"; c.fillRect(0, 0, W, H); }
            if (G.redFlash > 0) { c.fillCol = "rgba(255,0,0," + G.redFlash * 0.4f + ")"; c.fillRect(0, 0, W, H); }
            if (G.flash > 0) { c.fillCol = "rgba(255,255,255," + G.flash * 0.7f + ")"; c.fillRect(0, 0, W, H); }
            if (G.outage > 0 && random() < 0.06f) { c.fillCol = "rgba(0,0,0,.5)"; c.fillRect(0, 0, W, H); }
            Grain(c, 0.06f);
            drawHUD(c, V);
            if (G.jump != null) drawJump(c, G.jump);
        }
        static Texture2D grainTex;
        public static void Grain(Cv c, float a)
        {
            if (grainTex == null) { grainTex = new Texture2D(160, 160, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point }; var px = new Color32[160 * 160]; var r = new System.Random(7); for (int i = 0; i < px.Length; i++) { byte v = (byte)r.Next(256); px[i] = new Color32(v, v, v, 255); } grainTex.SetPixels32(px); grainTex.Apply(); }
            c.globalAlpha = a; float gx = -rnd(0, 160), gy = -rnd(0, 160); for (float y = gy; y < H; y += 160) for (float x = gx; x < W; x += 160) c.drawImage(grainTex, x, y, 160, 160); c.globalAlpha = 1;
        }
        public static void drawHideOverlay(Cv c, Surv V)
        {
            if (V.hide != null && V.hide.type == "locker") { c.fillCol = "rgba(0,0,0,.92)"; float sh = H * 0.11f; for (int i = 0; i < 9; i++) { float y = i * H / 9; c.fillRect(0, y, W, H / 9 - sh * 0.35f); } c.fillRect(0, 0, W * 0.18f, H); c.fillRect(W * 0.82f, 0, W * 0.18f, H); }
            else { c.fillCol = "rgba(0,0,0,.85)"; c.fillRect(0, 0, W, H * 0.28f); for (float x = 0; x < W; x += 24) { c.fillCol = ((int)(x / 24)) % 2 != 0 ? "#c22" : "#ddd"; c.fillRect(x, H * 0.24f, 24, H * 0.05f); } }
            c.fillCol = "#ccd"; c.font = "bold 13px sans-serif"; c.textAlign = "center"; c.fillText("Ты прячешься. Двинь джойстик, чтобы выйти.", W / 2, H * 0.88f);
        }
        class Mark { public float x, y, p; public string col, ic; }
        public static void edgeMarkers(Cv c, Ent V, float cx, float cy)
        {
            var marks = new List<Mark>();
            if (G.role == 's') { if (!G.power) { foreach (var g in G.gens) if (!g.done) marks.Add(new Mark { x = g.x, y = g.y, col = "#ffd23a", ic = "gen", p = g.prog }); } else foreach (var g in G.gates) marks.Add(new Mark { x = g.lx, y = g.ly, col = "#7fff9a", ic = "exit" }); }
            else
            {
                foreach (var g in G.gens) if (!g.done && g.prog > 0) marks.Add(new Mark { x = g.x, y = g.y, col = "#ff9a3a", ic = "gen", p = g.prog });
                if (G.power) foreach (var g in G.gates) marks.Add(new Mark { x = g.lx, y = g.ly, col = "#ff5a6a", ic = "exit" });
                if (((Killer)G.you).carry != null) marks.Add(new Mark { x = STAGE_TGT[0] * TS, y = STAGE_TGT[1] * TS, col = "#ffd23a", ic = "stage" });
            }
            if (G.role == 's' && V is Surv) foreach (var n in G.notes) if (dxy(V.x, V.y, n.x, n.y) < 900) marks.Add(new Mark { x = n.x, y = n.y, col = "#9fdcff", ic = "note" });
            foreach (var m in marks)
            {
                float sx = (m.x - cx) * VS + W / 2, sy = (m.y - cy) * VS + H / 2;
                if (sx > 20 && sx < W - 20 && sy > 20 && sy < H - 20) { if (m.ic == "note") continue; if (m.ic == "stage") { c.fillCol = "#ffd23a"; c.font = "bold 11px sans-serif"; c.textAlign = "center"; c.fillText("СЦЕНА", sx, sy); } continue; }
                float a = Mathf.Atan2(sy - H / 2, sx - W / 2); float mx = W / 2 - 34, my = H / 2 - 30; float ex = Mathf.Cos(a), ey = Mathf.Sin(a); float k = Mathf.Min(mx / Mathf.Abs(ex != 0 ? ex : 1e-6f), my / Mathf.Abs(ey != 0 ? ey : 1e-6f)); float px = W / 2 + ex * k, py = H / 2 + ey * k;
                c.save(); c.translate(px, py); c.globalAlpha = 0.85f; c.fillCol = "rgba(0,0,0,.6)"; c.beginPath(); c.arc(0, 0, 11, 0, TAU); c.fill(); c.strokeCol = m.col; c.lineWidth = 2; c.stroke();
                c.fillCol = m.col;
                if (m.ic == "gen") { c.font = "bold 12px sans-serif"; c.textAlign = "center"; c.textBaseline = "middle"; c.fillText("⚙", 0, 1); if (m.p > 0) { c.beginPath(); c.arc(0, 0, 11, -Mathf.PI / 2, -Mathf.PI / 2 + TAU * m.p); c.lineWidth = 3; c.stroke(); } }
                else if (m.ic == "exit") c.fillRect(-4, -6, 8, 12);
                else if (m.ic == "note") { c.save(); c.rotate(-0.15f); c.fillCol = "#e8e0c8"; c.fillRect(-4, -6, 8, 11); c.fillCol = "#6a604c"; c.fillRect(-2.5f, -3, 5, 1); c.fillRect(-2.5f, 0, 5, 1); c.restore(); c.fillCol = m.col; }
                else star(c, 0, 0, 6);
                c.rotate(a); c.beginPath(); c.moveTo(15, 0); c.lineTo(10, -4); c.lineTo(10, 4); c.fill(); c.restore();
            }
            c.globalAlpha = 1; c.textBaseline = "alphabetic";
        }
        // final dispatchers (v3.x+ wrappers fold in here as their art is transliterated)
        public static void drawSurvTop(Cv c, Surv s, float t) => drawSurvTopBase(c, s, t);
        public static void drawKillTop(Cv c, Killer k, float t) => drawKillTopBase(c, k, t);
        public static void drawCocoon(Cv c, Surv s, float t) { }
    }
}
