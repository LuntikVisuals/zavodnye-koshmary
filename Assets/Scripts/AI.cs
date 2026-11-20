// Port of g_ai.js + v3.6.2 item-channel bot wrappers + v3.9 hesitation / hide-unseen wrappers.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;

namespace WW
{
    public partial class Game
    {
        bool aiBlockActive(Ent e) => e.kind == 'k' && e.ai.blockDoorI >= 0 && e.ai.blockDoorUntil > t;
        public bool aiGo(Ent e, float tx, float ty, float dt, Avoid avoid = null)
        {
            var ai = e.ai; ai.repath -= dt;
            float dTo = dxy(e.x, e.y, tx, ty);
            if (dTo < 5) { e.wantX = e.wantY = 0; return true; }
            ai.stuckT += dt; if (ai.stuckT > 0.7f) { float mv = dxy(e.x, e.y, ai.lx, ai.ly); if (mv < 6 && (e is Killer kk ? killerSpeed(kk) : survSpeed((Surv)e)) > 0) { ai.repath = 0; ai.jit = 0.35f; ai.jitA = rnd(0, TAU); } ai.stuckT = 0; ai.lx = e.x; ai.ly = e.y; }
            if (ai.jit > 0) { ai.jit -= dt; e.wantX = Mathf.Cos(ai.jitA); e.wantY = Mathf.Sin(ai.jitA); return false; }
            if (dTo < 260 && avoid == null && !aiBlockActive(e) && clearPath(e.x, e.y, tx, ty, e.r - 1)) { e.wantX = (tx - e.x) / dTo; e.wantY = (ty - e.y) / dTo; ai.path = null; return false; }
            if (ai.path == null || ai.repath <= 0 || dxy(ai.gx, ai.gy, tx, ty) > 48)
            {
                // JS indexes DOORLIST by tile index here (d.i) — kept as is
                Door bdk = aiBlockActive(e) && ai.blockDoorI < DOORLIST.Count && !DOORLIST[ai.blockDoorI].open ? DOORLIST[ai.blockDoorI] : null;
                if (bdk != null) PF_BLOCK = I(bdk.x, bdk.y);
                ai.path = findPath(FT(e.x), FT(e.y), FT(tx), FT(ty), e.kind == 'k', avoid); PF_BLOCK = -1;
                if (bdk != null && ai.path == null) { ai.blockDoorI = -1; ai.path = findPath(FT(e.x), FT(e.y), FT(tx), FT(ty), true, avoid); }
                ai.pi = 0; ai.repath = 0.9f + random() * 0.5f; ai.gx = tx; ai.gy = ty;
            }
            var p = ai.path;
            if (p == null || p.Count == 0) { e.wantX = (tx - e.x) / dTo; e.wantY = (ty - e.y) / dTo; return false; }
            while (ai.pi < p.Count) { float wx0 = p[ai.pi][0] * TS + 16, wy0 = p[ai.pi][1] * TS + 16; if (dxy(e.x, e.y, wx0, wy0) < 12) ai.pi++; else break; }
            if (ai.pi + 1 < p.Count) { float nx = p[ai.pi + 1][0] * TS + 16, ny = p[ai.pi + 1][1] * TS + 16; if (tiles[I(p[ai.pi][0], p[ai.pi][1])] != 2 && clearPath(e.x, e.y, nx, ny, e.r - 1)) ai.pi++; }
            float wx, wy; if (ai.pi >= p.Count) { wx = tx; wy = ty; } else { wx = p[ai.pi][0] * TS + 16; wy = p[ai.pi][1] * TS + 16; }
            float d = dxy(e.x, e.y, wx, wy); if (d == 0) d = 1; e.wantX = (wx - e.x) / d; e.wantY = (wy - e.y) / d;
            return false;
        }
        public P repairSpot(int gtx, int gty, float gx, float gy, Ent e)
        {
            P best = null; float bd = 1e9f;
            foreach (var dd in N4)
            {
                int tx = gtx + dd[0], ty = gty + dd[1]; if (solidT(tx, ty) && tiles[I(tx, ty)] != 2) continue; float x = tx * TS + 16, y = ty * TS + 16;
                float d = dxy(e.x, e.y, x, y) + surv.Count(o => o != e && dxy(o.x, o.y, x, y) < 14) * 200; if (d < bd) { bd = d; best = new P(x, y); }
            }
            return best ?? new P(gx, gy + TS);
        }
        P repairSpot(Gen g, Ent e) => repairSpot(g.tx, g.ty, g.x, g.y, e);
        P repairSpot(Hide h, Ent e) => repairSpot(h.tx, h.ty, h.x, h.y, e);
        readonly Dictionary<int, float> deCache = new Dictionary<int, float>();
        float deadEndPen(int tx, int ty)
        {
            int key = tx * 1000 + ty; if (deCache.TryGetValue(key, out var v)) return v;
            int open = 0; foreach (var d in new[] { new[] { 3, 0 }, new[] { -3, 0 }, new[] { 0, 3 }, new[] { 0, -3 }, new[] { 2, 2 }, new[] { -2, 2 }, new[] { 2, -2 }, new[] { -2, -2 } })
                if (walkT(tx + d[0], ty + d[1]) && clearPath(tx * TS + 16, ty * TS + 16, (tx + d[0]) * TS + 16, (ty + d[1]) * TS + 16, 6)) open++;
            float pen = open <= 1 ? 260 : open == 2 ? 90 : 0; deCache[key] = pen; return pen;
        }
        P chooseFlee(Surv s, float kx, float ky)
        {
            P best = null; float bs = -1e9f; float dirK = atan2(ky - s.y, kx - s.x);
            for (int i = 0; i < 16; i++)
            {
                float a = rnd(0, TAU), r = rnd(170, 430); float x = s.x + Mathf.Cos(a) * r, y = s.y + Mathf.Sin(a) * r; int tx = FT(x), ty = FT(y);
                if (!walkT(tx, ty) || tiles[I(tx, ty)] != 0) continue;
                float sc = dxy(x, y, kx, ky) + Mathf.Abs(angDiff(a, dirK)) * 110 + (hides.Any(h => h.occ == null && dxy(h.x, h.y, x, y) < 70) ? 60 : 0) - deadEndPen(tx, ty) - surv.Count(o => o != s && o.state == "normal" && dxy(o.x, o.y, x, y) < 90) * 70;
                if (sc > bs) { bs = sc; best = new P(tx * TS + 16, ty * TS + 16); }
            }
            return best;
        }
        bool litBySurv(Surv s, Killer k)
        {
            if (s.state != "normal") return false; float d = dist(s, k); float len = 255 * s.ch.light * (outage > 0 ? 0.55f : 1); if (d > len) return false;
            float half = s.ch.id == "pavel" ? 0.62f : 0.5f; if (d > 40 && Mathf.Abs(angDiff(s.face, atan2(k.y - s.y, k.x - s.x))) > half) return false; return los(s.x, s.y, k.x, k.y);
        }
        bool botSeesUnseen(Surv s, Killer k)
        {
            var ai = s.ai; if (litBySurv(s, k)) { ai.litSeen = t; return true; }
            if (litByFlashlight(k)) { if (!(ai.litOther > t - 1.5f)) ai.litOther = t + 0.5f + random() * 0.5f; return t >= ai.litOther && dist(s, k) < 330; }
            ai.litOther = 0; return ai.litSeen > t - 0.4f;
        }
        public bool killerVisibleTo(Surv s, Killer k)
        {
            k = k ?? nearestKiller(s); if (k.channel > 0 || k.gone) return false; float d = dist(s, k);
            if (k.unseen > 0 && d > 100 && !botSeesUnseen(s, k)) return false; return d < 330 && los(s.x, s.y, k.x, k.y);
        }
        // ---- v3.9 wrappers ----
        bool wwHesitate(Ent e, float dt)
        {
            var D = diff; if (!(D.mist > 0)) return false; var A = e.ai;
            if (A.wwHes > 0) { A.wwHes -= dt; e.wantX = e.wantY = 0; if (e is Surv s) s.sprint = false; return true; }
            if (random() < D.mist * dt * 0.25f) { A.wwHes = 0.35f + random() * 0.8f; return true; }
            return false;
        }
        List<(Killer, float, float)> wwHideUnseen(Surv s)
        {
            var o = new List<(Killer, float, float)>();
            foreach (var k in killers)
            {
                if (k.gone || !(k.unseen > 0)) continue; float d = dist(s, k); if (d <= 55) continue;
                bool sees = botSeesUnseen(s, k) && d < 330 && los(s.x, s.y, k.x, k.y); if (sees) continue;
                var ai = s.ai; float px, py;
                if (ai.lastKt > t - 8 && ai.hasLk) { px = ai.lkx; py = ai.lky; }
                else { float a = atan2(k.y - s.y, k.x - s.x) + Mathf.PI; px = clamp(s.x + Mathf.Cos(a) * 900, TS * 1.5f, MW * TS - TS * 1.5f); py = clamp(s.y + Mathf.Sin(a) * 900, TS * 1.5f, MH * TS - TS * 1.5f); }
                o.Add((k, k.x, k.y)); k.x = px; k.y = py;
            }
            return o;
        }
        void botSurv(Surv s, float dt)
        {
            // zd_v39 (outermost): hesitation + hide unseen killers
            if (s.bot && s.state == "normal" && wwHesitate(s, dt)) return;
            var hid = s.bot ? wwHideUnseen(s) : null;
            try
            {
                // z7 _b2: bandage proactively when hurt and the killer is far
                if (s.state == "normal" && s.chan == null && s.item != null && s.item.type == "med" && s.hp < s.maxHp && s.act == null && s.hide == null)
                { var k0 = nearestKiller(s); if (k0 == null || k0.gone || dist(s, k0) > 340 && !killerVisibleTo(s, k0)) { if (useItem(s)) return; } }
                // z7 _b: stay still while channelling an item, abort if the killer comes close
                if (isItemChan(s.chan) && s.state == "normal")
                {
                    var k1 = nearestKiller(s); float dk1 = k1 != null ? dist(s, k1) : 1e9f; bool seeK1 = k1 != null && killerVisibleTo(s, k1);
                    if (k1 != null && !k1.gone && k1.stun <= 0 && k1.channel <= 0 && (dk1 < 150 || (seeK1 && dk1 < 240))) { chanStop(s, "flee"); s.ai.fear = Math.Max(s.ai.fear, 3); s.ai.flee = null; }
                    else { s.wantX = s.wantY = 0; s.act = null; return; }
                }
                botSurvBase(s, dt);
            }
            finally { if (hid != null) foreach (var (k, x, y) in hid) { k.x = x; k.y = y; } }
        }
        void botSurvBase(Surv s, float dt)
        {
            var k = nearestKiller(s); var ai = s.ai; var D = diff;
            s.wantX = s.wantY = 0; s.sprint = false;
            if (s.cocoon > 0 && s.state == "normal") { s.act = null; return; }
            if (s.state == "dead" || s.state == "escaped" || s.state == "stage" || s.state == "vent" || s.state == "carried" || s.state == "tent") { if (s.state == "carried") s.wiggle += dt / 22 * (0.6f + D.sSmart * 0.5f); return; }
            ai.think -= dt;
            float dk = dist(s, k); bool seeK = killerVisibleTo(s, k);
            float sense = k.unseen > 0 ? 55 : 120 * kTerrorMul(k);
            bool threat = k.stun <= 0 && k.channel <= 0 && (dk < sense || (seeK && dk < 280) || (revealKiller > 0 && dk < 220));
            if (threat) { ai.fear = Math.Max(ai.fear, 3 + D.sSmart); ai.lkx = k.x; ai.lky = k.y; ai.hasLk = true; ai.lastKt = t; }
            float ksx, ksy; if (ai.lastKt > t - 8 && ai.hasLk) { ksx = ai.lkx; ksy = ai.lky; } else { ksx = k.x; ksy = k.y; }
            ai.fear -= dt;
            if (s.state == "downed")
            {
                var ally = nearS(surv, s, 1200, o => o != s && o.state == "normal");
                P tgt; if (ally != null && dk > 140) tgt = new P(ally.x, ally.y);
                else if (ai.flee != null && dxy(s.x, s.y, ai.flee.x, ai.flee.y) > 20) tgt = ai.flee; else tgt = ai.flee = chooseFlee(s, ksx, ksy);
                if (tgt != null) aiGo(s, tgt.x, tgt.y, dt); return;
            }
            if (s.state == "hidden") { ai.hideT -= dt; if ((ai.hideT <= 0 && dk > 300) || ai.hideT < -14) exitHide(s); return; }
            if (s.act != null && s.act.type == "brace")
            {
                var d = (Door)s.act.o;
                if (s.stamina < 0.18f || t > ai.braceUntil || dk > 460 || k.stun > 0 || d.open) { s.act = null; ai.fear = Math.Max(ai.fear, 2.5f); ai.flee = null; }
                else { s.face = atan2(d.y * TS + 16 - s.y, d.x * TS + 16 - s.x); return; }
            }
            if (s.act != null) { if (threat && dk < (s.act.type == "gate" ? 90 : 170)) s.act = null; else return; }
            if (ai.repairGen != null)
            {
                var g = ai.repairGen;
                if (threat || g.done || power) ai.repairGen = null;
                else
                {
                    s.face = atan2(g.y - s.y, g.x - s.x); g.rep++;
                    if (s.abCd <= 0 && s.ch.id == "marina" && g.prog < 0.95f) { useAbility(s); return; }
                    if (s.item != null && s.item.type == "tool" && random() < dt * 0.2f) { useItem(s); return; }
                    genAddProgress(g, dt / 70 * s.ch.rep * D.sRep, s);
                    s.noiseT -= dt; if (s.noiseT <= 0) { s.noiseT = 3; makeNoise(g.x, g.y, 190 * s.ch.stealth, "repair", s); }
                    if (random() < dt * 0.022f * (2 - D.sSmart)) { makeNoise(g.x, g.y, 560, "fail", s); g.prog = Math.Max(Mathf.Floor(g.prog / 0.5f) * 0.5f, g.prog - 0.04f); AU.spark(); fx.Add(new Fx { type = "spark", x = g.x, y = g.y }); }
                    if (s.hp == 1 && s.item != null && s.item.type == "med") useItem(s);
                    return;
                }
            }
            // FLEE
            if (ai.fear > 0 && dk < 380 && k.stun <= 0)
            {
                if (dk < 240)
                {
                    if (s.ch.id == "artem" && s.abCd <= 0) useAbility(s);
                    if (s.ch.id == "gleb" && s.abCd <= 0 && dk < 200) useAbility(s);
                    if (s.ch.id == "pavel" && s.abCd <= 0) useAbility(s);
                    if (s.ch.id == "lida" && s.abCd <= 0 && s.hp == 1) useAbility(s);
                    if ((s.ch.id == "ksenia" && s.abCd <= 0 || s.item != null && s.item.type == "torch") && dk < 170 && seeK && random() < dt * 1.2f * D.sSmart)
                    { float old = s.face; s.face = atan2(k.y - s.y, k.x - s.x); if (s.ch.id == "ksenia" && s.abCd <= 0) useAbility(s); else useItem(s); s.face = old; }
                    if (s.item != null && s.item.type == "decoy" && random() < dt * 0.5f) { float old = s.face; s.face = atan2(s.y - k.y, s.x - k.x) + rnd(-1.2f, 1.2f); useItem(s); s.face = old; }
                }
                if (!seeK && dk > 110 && ai.think <= 0) { ai.think = 1.2f; var h = nearH(hides, s.x, s.y, 110, q => q.occ == null); if (h != null && random() < 0.45f * D.sSmart) ai.hideTgt = h; }
                if (ai.hideTgt != null)
                {
                    var h = ai.hideTgt; if (h.occ != null) ai.hideTgt = null;
                    else { if (dxy(s.x, s.y, h.x, h.y) < 44) { enterHide(s, h); ai.hideTgt = null; ai.hideT = rnd(4, 10); return; } s.sprint = true; aiGo(s, h.x, h.y, dt); return; }
                }
                if (ai.flee == null || dxy(s.x, s.y, ai.flee.x, ai.flee.y) < 30 || ai.fleeT < t) { ai.flee = chooseFlee(s, ksx, ksy) ?? new P(s.x, s.y); ai.fleeT = t + 1.6f; }
                s.sprint = dk < 300;
                int prevT = I(FT(s.x), FT(s.y));
                aiGo(s, ai.flee.x, ai.flee.y, dt, new Avoid { x = ksx, y = ksy, r = 170 });
                if (ai.lastTile >= 0 && ai.lastTile != prevT && tiles[ai.lastTile] == 2)
                {
                    DOORS.TryGetValue(ai.lastTile, out var d);
                    if (d != null && d.open && !d.broken && dk < 260 && random() < 0.5f * D.sSmart)
                    {
                        var g0 = this;
                        After(0.15f, () =>
                        {
                            if (G != g0 || !d.open || s.state != "normal") return; toggleDoor(d, s);
                            if (!d.open && s.act == null && s.stamina > 0.45f && dxy(s.x, s.y, d.x * TS + 16, d.y * TS + 16) < 60 && dist(s, killer) < 300 && random() < 0.4f + 0.3f * D.sSmart)
                            { s.act = new Act { type = "brace", o = d, dur = 1e9f }; d.brace = s; s.ai.braceUntil = t + rnd(3, 7); }
                        });
                    }
                }
                ai.lastTile = prevT;
                return;
            }
            ai.hideTgt = null;
            // ESCAPE
            if (power)
            {
                var open = gates.Where(g => g.open).ToList();
                if (open.Count > 0) { var g = nearestBy(open, s.x, s.y, 1e9f, null, q => new Vector2(q.x, q.y)); aiGo(s, g.x + (g.side < 0 ? -6 : 6), g.y, dt); s.sprint = true; return; }
                var gg = ai.gate != null && !ai.gate.open ? ai.gate : (ai.gate = nearestBy(gates, s.x, s.y, 1e9f, null, q => new Vector2(q.x, q.y)));
                if (dxy(s.x, s.y, gg.lx, gg.ly) < 36) { startAct(s, "gate", gg); return; }
                aiGo(s, gg.lx, gg.ly, dt); return;
            }
            // REVIVE
            var dn = nearS(surv, s, 1100, o => o != s && o.state == "downed" && dist(o, nearestKiller(o)) > 200);
            if (dn != null && (dn.helper == null || dn.helper == s || dn.helper.state != "normal")) { dn.helper = s; if (dist(s, dn) < 36) { startAct(s, "revive", dn); return; } aiGo(s, dn.x, dn.y, dt); return; }
            // RESCUE
            var cp = surv.FirstOrDefault(o => o.state == "stage" && (o.helper == null || o.helper == s || o.helper.state != "normal"));
            if (cp != null && dk > 240) { cp.helper = s; if (dist(s, cp) < 48) { startAct(s, cp.webbed ? "unweb" : "rescue", cp); return; } s.sprint = cp.stageT < 15; aiGo(s, cp.x, cp.y + 20, dt); return; }
            if (s.hp == 1 && s.item != null && s.item.type == "med") useItem(s);
            if (s.ch.id == "lida" && s.abCd <= 0 && surv.Any(o => o.state == "normal" && o.hp == 1 && dist(o, s) < 140)) useAbility(s);
            // ITEM
            if (s.item == null && !s.ch.noItems) { var it = nearestBy(items, s.x, s.y, 300, null, q => new Vector2(q.x, q.y)); if (it != null) { if (dxy(s.x, s.y, it.x, it.y) < 30) { doInteractS(s, new Interact { type = "item", o = it }); return; } aiGo(s, it.x, it.y, dt); return; } }
            // GENERATOR
            if (ai.gen == null || ai.gen.done || ai.think2 < t)
            {
                ai.think2 = t + rnd(8, 14); Gen best = null; float bs = 1e9f;
                foreach (var g in gens)
                {
                    if (g.done) continue; int others = surv.Count(o => o != s && o.ai.gen == g && o.state == "normal");
                    float sc = dist(s, g) + others * 260 - g.prog * 260; if (ai.lastKt > t - 20 && dxy(g.x, g.y, ai.lkx, ai.lky) < 300) sc += 500; if (sc < bs) { bs = sc; best = g; }
                }
                ai.gen = best; ai.spot = best != null ? repairSpot(best, s) : null;
            }
            if (ai.gen != null)
            {
                if (ai.spot == null) ai.spot = repairSpot(ai.gen, s);
                if (dxy(s.x, s.y, ai.spot.x, ai.spot.y) < 10 || dist(s, ai.gen) < 40) { ai.repairGen = ai.gen; s.noiseT = rnd(0, 3); return; }
                aiGo(s, ai.spot.x, ai.spot.y, dt); return;
            }
        }
        static float dist(Ent a, Gen g) => dxy(a.x, a.y, g.x, g.y);
        // ---------- killer bot ----------
        public bool killerSees(Killer k, Surv s)
        {
            if (s.state != "normal" || s.invis > 0) return false;
            float d = dist(k, s); var D = diff;
            if (kBlind(k)) return d < 72 && los(k.x, k.y, s.x, s.y);
            float R = 290 * D.kVis * k.ch.vis * (s.ch.detect > 0 ? s.ch.detect : 1); if (litAt(s.x, s.y, this) > 0.3f) R *= 1.25f; if (s.sprint && s.moving) R *= 1.1f;
            if (d < 60) return los(k.x, k.y, s.x, s.y);
            if (d > R) return false;
            float a = atan2(s.y - k.y, s.x - k.x); if (Mathf.Abs(angDiff(k.face, a)) > 1.4f && d > 140) return false;
            return los(k.x, k.y, s.x, s.y);
        }
        void killerHear(Killer k, float x, float y, float r, string kind, Ent src)
        {
            var ai = k.ai; if (kDeaf(k)) return; if (kBlind(k)) r *= 1.5f; if (dxy(k.x, k.y, x, y) > r) return;
            if (ai.state == "chase" || k.carry != null) return;
            if (kind == "walk") return;
            ai.state = "investigate"; ai.invX = x; ai.invY = y; ai.invT = kind == "repair" ? 1.5f : 2.5f; ai.path = null;
        }
        void botKiller(Killer k, float dt)
        {
            if (k.bot && k.carry == null && k.stun <= 0 && wwHesitate(k, dt)) return; // v3.9
            var ai = k.ai; var D = diff;
            k.wantX = k.wantY = 0;
            if (k.stun > 0 || k.channel > 0 || k.search != null || k.count > 0 || k.gone) return;
            if (k.lunge > 0 || k.charge > 0) { if (ai.tgt != null) { k.wantX = ai.tgt.x - k.x; k.wantY = ai.tgt.y - k.y; } return; }
            if (k.carry != null)
            {
                if (inStage(k.x, k.y) && k.y < (SZ_y1 + 1) * TS + 10) { placeOnStage(k); ai.state = "patrol"; ai.patrol = null; ai.lingerT = t + 2; return; }
                aiGo(k, STAGE_TGT[0] * TS + 16, STAGE_TGT[1] * TS + 16, dt); return;
            }
            Surv vis = null; float vd = 1e9f;
            foreach (var s in surv) { if (!killerSees(k, s)) continue; float sc = dist(k, s) - (s == ai.tgt ? 80 : 0); if (sc < vd) { vd = sc; vis = s; } }
            if (vis == null && revealSurv > 0 && ai.state != "chase") { var s = nearS(surv, k, 1e9f, q => q.state == "normal" && q.invis <= 0); if (s != null) { ai.state = "hunt"; ai.lastX = s.x; ai.lastY = s.y; ai.huntT = 4; } }
            var rv = surv.FirstOrDefault(s => s.revealT > 0 && s.state == "normal"); if (vis == null && rv != null && ai.state != "chase") { ai.state = "hunt"; ai.lastX = rv.x; ai.lastY = rv.y; ai.huntT = 4; }
            var dn = nearS(surv, k, 500, s => s.state == "downed" && (!kBlind(k) || dist(k, s) < 140) && los(k.x, k.y, s.x, s.y) && !killers.Any(o => o != k && !o.gone && o.ai.dnT == s && dist(o, s) < dist(k, s)));
            if (dn != null && (vis == null || dist(k, vis) > 150 || vis.hp == 0)) { ai.tgt = null; ai.dnT = dn; if (dist(k, dn) < 34) { pickUp(k, dn); ai.dnT = null; return; } aiGo(k, dn.x, dn.y, dt); return; }
            if (vis != null)
            {
                if (ai.state != "chase") { ai.state = "chase"; ai.seenT = t; ai.tgt = vis; }
                if (ai.tgt != vis && (ai.tgt == null || !killerSees(k, ai.tgt))) ai.tgt = vis;
                var tg = ai.tgt; ai.lastX = tg.x; ai.lastY = tg.y; ai.lastVX = tg.x - (ai.hasP ? ai.pX : tg.x); ai.lastVY = tg.y - (ai.hasP ? ai.pY : tg.y); ai.pX = tg.x; ai.pY = tg.y; ai.hasP = true; ai.noSeeT = 0;
                bool react = t - ai.seenT < D.kReact;
                float d = dist(k, tg);
                if (!react)
                {
                    if (d < k.r + tg.r + 22 && k.atkCd <= 0) { k.face = atan2(tg.y - k.y, tg.x - k.x); killerAttack(k); return; }
                    if (d > 55 && d < 135 && k.lungeCd <= 0 && k.atkCd <= 0 && clearPath(k.x, k.y, tg.x, tg.y, 8) && random() < dt * 4) { k.face = atan2(tg.y - k.y, tg.x - k.x); killerLunge(k); return; }
                    if (k.powCd <= 0)
                    {
                        string id = k.ch.id;
                        if (id == "midnight" && d < 320) killerPower(k);
                        if (id == "huntsman" && d < 200 && random() < dt * 0.6f) killerPower(k);
                    }
                }
                float lead = Math.Min(1, d / 200) * 8; aiGo(k, tg.x + ai.lastVX * lead, tg.y + ai.lastVY * lead, dt);
                if (react) { k.wantX *= 0.4f; k.wantY *= 0.4f; }
                return;
            }
            if (ai.state == "chase") { ai.state = "hunt"; ai.huntT = 5; ai.lastX += ai.lastVX * 10; ai.lastY += ai.lastVY * 10; ai.searchedHere = false; }
            if (ai.sawHide != null && ai.sawHide.occ != null)
            {
                var h = ai.sawHide; if (dxy(k.x, k.y, h.x, h.y) < 46) { k.face = atan2(h.y - k.y, h.x - k.x); if (random() < D.kSearch + 0.3f) doInteractK(k, new Interact { type = "search", o = h }); ai.sawHide = null; return; }
                var sp = repairSpot(h, k); aiGo(k, sp.x, sp.y, dt); return;
            }
            ai.sawHide = null;
            if (ai.state == "hunt")
            {
                ai.huntT -= dt;
                if (dxy(k.x, k.y, ai.lastX, ai.lastY) < 40 || ai.huntT < 2)
                {
                    if (!ai.searchedHere)
                    {
                        ai.searchedHere = true; var h = nearH(hides, ai.lastX, ai.lastY, 150, q => q.occ != null);
                        if (h != null && random() < D.kSearch) { ai.state = "searchSpot"; ai.spotH = h; return; }
                        var h2 = nearH(hides, ai.lastX, ai.lastY, 120, q => q.occ == null && !(ai.searched.TryGetValue(q.tx + "," + q.ty, out var st) && st > t - 30)); if (h2 != null && random() < 0.25f) { ai.state = "searchSpot"; ai.spotH = h2; return; }
                    }
                    if (ai.wander == null || dxy(k.x, k.y, ai.wander.x, ai.wander.y) < 30) { float a = rnd(0, TAU), r = rnd(60, 200); int tx = FT(ai.lastX + Mathf.Cos(a) * r), ty = FT(ai.lastY + Mathf.Sin(a) * r); ai.wander = walkT(tx, ty) ? new P(tx * TS + 16, ty * TS + 16) : null; }
                    if (ai.wander != null) aiGo(k, ai.wander.x, ai.wander.y, dt);
                }
                else aiGo(k, ai.lastX, ai.lastY, dt);
                if (ai.huntT <= 0) { ai.state = "patrol"; ai.patrol = null; }
                return;
            }
            if (ai.state == "searchSpot")
            {
                var h = ai.spotH; if (h == null) { ai.state = "patrol"; return; }
                if (dxy(k.x, k.y, h.x, h.y) < 48) { k.face = atan2(h.y - k.y, h.x - k.x); doInteractK(k, new Interact { type = "search", o = h }); ai.state = "patrol"; ai.patrol = null; ai.spotH = null; return; }
                var sp = repairSpot(h, k); aiGo(k, sp.x, sp.y, dt); return;
            }
            if (ai.state == "investigate")
            {
                if (dxy(k.x, k.y, ai.invX, ai.invY) < 46) { ai.invT -= dt; k.face += dt * 2.5f; if (ai.invT <= 0) { ai.state = "hunt"; ai.lastX = ai.invX; ai.lastY = ai.invY; ai.huntT = 3; ai.searchedHere = false; } }
                else aiGo(k, ai.invX, ai.invY, dt);
                return;
            }
            // patrol
            ai.noSeeT += dt;
            if (k.powCd <= 0)
            {
                string id = k.ch.id;
                if (id == "chorist" && ai.noSeeT > 6) killerPower(k);
                else if (id == "announcer" && ai.noSeeT > 5) { var p = powerTarget(null); if (dxy(k.x, k.y, p.x, p.y) > 500) killerPower(k); }
                else if (id == "huntsman" && traps.Count < 3 && ai.patrol != null && dxy(k.x, k.y, ai.patrol.x, ai.patrol.y) < 90) killerPower(k);
                else if (id == "midnight" && ai.noSeeT > 14 && random() < dt * 0.2f) killerPower(k);
            }
            if (ai.patrol == null || dxy(k.x, k.y, ai.patrol.x, ai.patrol.y) < 40 || ai.patrolT < t)
            {
                ai.patrolT = t + rnd(12, 20); P p;
                if (k.patrolPt != null) { float a = rnd(0, TAU), r = rnd(40, 200); int tx = FT(k.patrolPt.x + Mathf.Cos(a) * r), ty = FT(k.patrolPt.y + Mathf.Sin(a) * r); p = walkT(tx, ty) ? new P(tx * TS + 16, ty * TS + 16) : new P(k.patrolPt.x, k.patrolPt.y); }
                else if (power) { var g = pick(gates); p = new P(g.lx, g.ly); }
                else
                {
                    var gs = gens.Where(g => !g.done).ToList(); var w = gs.Select(g => 0.4f + g.prog * 2 + (g.rep > 0 ? 1.5f : 0)).ToList();
                    float tot = w.Sum(), rr = random() * tot; Gen ch = gs.Count > 0 ? gs[0] : null; for (int i = 0; i < gs.Count; i++) { rr -= w[i]; if (rr <= 0) { ch = gs[i]; break; } }
                    if (ch != null && random() < 0.8f) p = repairSpot(ch, k); else { var f = randomFloor(); p = new P(f[0] * TS + 16, f[1] * TS + 16); }
                }
                ai.patrol = p;
            }
            aiGo(k, ai.patrol.x, ai.patrol.y, dt);
            if (random() < dt * 0.04f * D.kSearch) { var h = nearH(hides, k.x, k.y, 60); if (h != null && !(ai.searched.TryGetValue(h.tx + "," + h.ty, out var st) && st > t - 40)) { k.face = atan2(h.y - k.y, h.x - k.x); doInteractK(k, new Interact { type = "search", o = h }); } }
        }
    }
}
