// Port of f_update.js (control, per-entity update, lamps, game tick, audio state) + zb_v373 FREE_ST rule + e1FinishNow.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;

namespace WW
{
    public static class IN
    {
        public static float mx, my; public static HashSet<string> btn = new HashSet<string>(), pressed = new HashSet<string>();
        public static float kx, ky; // keyboard
        public static (float x, float y, float m) inputVec()
        {
            float x = mx + kx, y = my + ky; float m = hypot(x, y); if (m > 1) { x /= m; y /= m; }
            return (x, y, Math.Min(1, m));
        }
        public static bool P(string k) => pressed.Contains(k);
        public static bool B(string k) => btn.Contains(k);
    }

    public partial class Game
    {
        static readonly float[] FB_MEL = { };
        void controlSurvPlayer(Surv s, float dt)
        {
            s.wantX = s.wantY = 0; s.ctx = null;
            if (s.state == "dead" || s.state == "escaped" || s.state == "vent") return;
            var v = IN.inputVec();
            if (s.state == "carried") { if (IN.P("act") || IN.P("run") || IN.P("abl") || IN.P("item")) s.wiggle += 0.05f; return; }
            if (s.state == "stage" || s.state == "tent") return;
            if (s.cocoon > 0) { if (IN.P("act") || IN.P("run") || IN.P("abl") || IN.P("item")) s.cocoon = Math.Max(0, s.cocoon - 0.12f); return; }
            if (s.state == "hidden") { if (v.m > 0.6f || IN.P("act")) exitHide(s); return; }
            if (s.state == "downed") { s.wantX = v.x; s.wantY = v.y; return; }
            if (Minigame.MG != null) return;
            if (s.chan != null) { if (v.m > 0.5f) chanStop(s, "move"); return; }
            if (s.act != null) { if (v.m > 0.35f || !IN.B("act")) { if (s.act.type == "doorpress" && v.m <= 0.35f) openDoorBy(s, (Door)s.act.o); s.act = null; } return; }
            s.wantX = v.x; s.wantY = v.y;
            s.sprint = IN.B("run") && v.m > 0.2f;
            s.ctx = findInteractS(s);
            if (IN.P("act") && s.ctx != null) doInteractS(s, s.ctx);
            if (IN.P("abl")) useAbility(s);
            if (IN.P("item")) useItem(s);
        }
        void controlKillerPlayer(Killer k, float dt)
        {
            k.wantX = k.wantY = 0; var v = IN.inputVec();
            k.ctx = findInteractK(k);
            if (k.search != null || k.stun > 0 || k.channel > 0) return;
            if (you != k) return; if (k.count > 0) return;
            k.wantX = v.x; k.wantY = v.y;
            if (IN.P("atk")) killerAttack(k);
            if (IN.P("lunge")) killerLunge(k);
            if (IN.P("pow")) killerPower(k);
            if (IN.P("act") && k.ctx != null) doInteractK(k, k.ctx);
        }
        void updateSurv(Surv s, float dt)
        {
            if (s.state == "dead" || s.state == "escaped") return;
            s.inv = Math.Max(0, s.inv - dt); s.burst = Math.Max(0, s.burst - dt); s.boost = Math.Max(0, s.boost - dt); s.invis = Math.Max(0, s.invis - dt); s.abCd = Math.Max(0, s.abCd - dt); s.trapped = Math.Max(0, s.trapped - dt); s.revealT = Math.Max(0, s.revealT - dt); s.cocoon = Math.Max(0, s.cocoon - dt); s.movedT += dt;
            s.holy = Math.Max(0, s.holy - dt); chanUpdate(s, dt);
            if (s.state == "vent") { s.ventT -= dt; if (s.ventT <= 0) { s.x = s.vent.to.x; s.y = s.vent.to.y; s.state = "normal"; s.vent = null; AU.locker(vAt(s.x, s.y, 400)); } return; }
            if (s.state == "carried") { var k = killers.FirstOrDefault(kk => kk.carry == s) ?? killer; s.x = k.x; s.y = k.y; s.face = k.face; s.wiggle += dt / 20; if (s.wiggle >= 1) dropCarried(k, true); return; }
            if (s.state == "stage") { s.stageT -= dt; if (s.stageT <= 0) elimSurv(s, "stage"); return; }
            if (s.state == "hidden") return;
            if (s.state == "downed") { bool beingRevived = surv.Any(o => o.act != null && o.act.o == s); if (!beingRevived) s.bleed -= dt; if (s.bleed <= 0) { elimSurv(s, "bleed"); return; } }
            if (s.act != null) updateAct(s, dt);
            bool sprinting = s.sprint && s.moving && s.state == "normal" && s.boost <= 0 && !s.exhausted;
            if (sprinting) { s.stamina -= dt / (4 * s.ch.sta); if (s.stamina <= 0) { s.stamina = 0; s.exhausted = true; } }
            else if (!(s.act != null && s.act.type == "brace")) { s.stamina = Math.Min(1, s.stamina + dt * 0.16f); if (s.exhausted && s.stamina > 0.4f) s.exhausted = false; }
            integrate(s, dt);
            if (s.moving) s.movedT = 0;
            if (s.state != "normal" && s.state != "downed") return;
            if (s.state == "normal") for (int i = traps.Count - 1; i >= 0; i--)
                {
                    var tp = traps[i]; if (tp.t > 0.6f && dxy(s.x, s.y, tp.x, tp.y) < 16)
                    { traps.RemoveAt(i); s.trapped = 3; s.revealT = 5; AU.trap(); makeNoise(s.x, s.y, 900, "trap", null); msg(s.ch.name + " в капкане!", "#ffb020"); fx.Add(new Fx { type = "ring", x = s.x, y = s.y, col = "#ffb020" }); if (s == you) { shake = 0.4f; Vib(150); } }
                }
            if (s.state == "normal" && (s.x < TS * 0.75f || s.x > MW * TS - TS * 0.75f)) escapeSurv(s);
            if (s.moving)
            {
                s.stepT -= dt; bool fast = s.sprint || s.boost > 0;
                if (s.stepT <= 0)
                {
                    s.stepT = fast ? 0.27f : 0.42f; if (s.state == "downed") s.stepT = 0.8f;
                    float v = vAt(s.x, s.y, s == listener() ? 100 : fast ? 420 : 260) * (s == listener() ? 0.5f : 1) * s.ch.stealth; AU.step(v, false);
                    if (fast && s.invis <= 0) makeNoise(s.x, s.y, 260 * s.ch.stealth, "run", s);
                }
                if (fast && s.invis <= 0 && s.state == "normal") { s.scratchT -= dt; if (s.scratchT <= 0) { s.scratchT = 0.16f; scratches.Add(new Scratch { x = s.x + rnd(-8, 8), y = s.y + rnd(-8, 8), a = rnd(0, TAU) }); if (scratches.Count > 140) scratches.RemoveAt(0); } }
            }
            if (s.repairing != null) { s.noiseT -= dt; if (s.noiseT <= 0) { s.noiseT = 2.4f; makeNoise(s.repairing.x, s.repairing.y, 170 * s.ch.stealth, "repair", s); } }
        }
        void updateKiller(Killer k, float dt)
        {
            k.atkCd = Math.Max(0, k.atkCd - dt); k.bashCd = Math.Max(0, k.bashCd - dt); k.lungeCd = Math.Max(0, k.lungeCd - dt); k.powCd = Math.Max(0, k.powCd - dt); k.unseen = Math.Max(0, k.unseen - dt);
            k.wipe = Math.Max(0, k.wipe - dt); k.swing = Math.Max(0, k.swing - dt);
            if (k.gone) { k.moving = false; return; }
            if (k.stun > 0) { k.stun -= dt; k.lunge = 0; k.charge = 0; k.moving = false; return; }
            if (k.count > 0) { k.moving = false; return; }
            if (k.search != null) { k.search.t -= dt; if (k.search.t <= 0) finishSearch(k); k.moving = false; return; }
            if (k.channel > 0)
            {
                k.channel -= dt; k.moving = false;
                if (k.channel <= 0 && k.channelTo != null)
                {
                    fx.Add(new Fx { type = "puff", x = k.x, y = k.y }); k.x = k.channelTo.x; k.y = k.channelTo.y; k.channelTo = null; fx.Add(new Fx { type = "puff", x = k.x, y = k.y }); AU.servo(vAt(k.x, k.y, 600));
                    if (k.bot && !k.noInvest) { k.ai.path = null; k.ai.state = "investigate"; var p = powerTarget(k); k.ai.invX = p.x; k.ai.invY = p.y; k.ai.invT = 3; }
                }
                return;
            }
            var r = integrate(k, dt);
            if (k.lunge > 0) { k.lunge -= dt; var tg = findHitTarget(k, 14); if (tg != null) { hurtSurv(tg, k); k.lunge = 0; k.atkCd = 1.6f; k.wipe = 1.1f; } else if (k.lunge <= 0) { k.atkCd = 0.7f; k.wipe = 0.5f; } }
            if (k.charge > 0) { k.charge -= dt; var tg = findHitTarget(k, 12); if (tg != null) { hurtSurv(tg, k); k.charge = 0; k.atkCd = 1.4f; k.wipe = 1.2f; } else if (r.blocked && r.moved < 300 * dt * 0.5f) { k.charge = 0; stunKiller(k, 1.3f, null); AU.bang(vAt(k.x, k.y, 700)); shake = Math.Max(shake, vAt(k.x, k.y, 500) * 0.6f); } else if (k.charge <= 0) k.wipe = 0.6f; }
            if (k.carry != null) { k.carry.x = k.x; k.carry.y = k.y; }
            k.noInvest = false;
            if (k.moving)
            {
                k.stepT -= dt; if (k.stepT <= 0) { k.stepT = k.charge > 0 ? 0.2f : 0.45f; AU.step(vAt(k.x, k.y, 520) * (k == listener() ? 0.35f : 1), true); }
                k.servoT -= dt; if (k.servoT <= 0) { k.servoT = rnd(0.5f, 1.3f); AU.servo(vAt(k.x, k.y, 480) * (k == listener() ? 0.3f : 0.9f)); }
            }
        }
        public static void updateLamps(float dt, Game g, float now)
        {
            var KS = g != null ? g.killers.Where(kk => !kk.gone).ToList() : new List<Killer>();
            foreach (var l in LAMPS)
            {
                float v = l.i; float t = (g != null ? g.t : now) + l.ph;
                if (l.type == 1) { if (Mathf.Sin(t * 1.7f) > 0.93f || random() < 0.004f) v *= random() < 0.5f ? 0.15f : 0.6f; }
                else if (l.type == 2) { float n = Mathf.Sin(t * 7) + Mathf.Sin(t * 13.3f) + Mathf.Sin(t * 2.1f); v *= n > 1.2f ? 0.05f : n > 0.4f ? 0.5f + random() * 0.3f : 1; if (random() < 0.03f) v *= 0.1f; }
                else v *= 0.95f + Mathf.Sin(t * 3) * 0.03f;
                foreach (var k in KS) if (dxy(k.x, k.y, l.x, l.y) < 170) { if (random() < 0.25f) v *= random() * 0.5f; break; }
                if (g != null && g.outage > 0) v = g.outage < 0.6f && random() < 0.5f ? v * 0.4f : 0;
                l.cur = v;
            }
        }
        public void Tick(float dt)
        {
            // timers that the JS did with setTimeout
            for (int i = timers.Count - 1; i >= 0; i--) if (t >= timers[i].at) { var a = timers[i].a; timers.RemoveAt(i); a(); }
            updateGame(dt);
        }
        void updateGame(float dt)
        {
            if (over) return;
            t += dt;
            if (endT < 0)
            {
                timer -= dt;
                if (timer <= 0) { timer = 0; foreach (var s in surv) if (s.state != "dead" && s.state != "escaped") { if (s.hide != null) { s.hide.occ = null; s.hide = null; } elimSurv(s, "time"); } msg("Время вышло!", "#ff5060"); }
            }
            outage = Math.Max(0, outage - dt); revealSurv = Math.Max(0, revealSurv - dt); revealKiller = Math.Max(0, revealKiller - dt);
            shake = Math.Max(0, shake - dt * 2); flash = Math.Max(0, flash - dt * 2.5f); redFlash = Math.Max(0, redFlash - dt * 1.8f);
            if (jump != null) { jump.t += dt; if (jump.t > jump.dur) jump = null; }
            updateLamps(dt, this, 0);
            foreach (var g in gens) g.rep = 0;
            foreach (var s in surv) { if (s.bot) botSurv(s, dt); else controlSurvPlayer(s, dt); }
            foreach (var k in killers.ToList()) { if (k.gone) continue; if (k.bot) botKiller(k, dt); else controlKillerPlayer(k, dt); }
            foreach (var s in surv) updateSurv(s, dt);
            foreach (var k in killers) updateKiller(k, dt);
            if (you is Surv ys && ys.repairing != null) ys.repairing.rep++;
            foreach (var d in DOORLIST) { if (t - d.last > 0.25f) d.push = doorBraced(d) ? Math.Max(0, d.push - dt * 0.5f) : 0; d.anim += ((d.open ? 1 : 0) - d.anim) * Math.Min(1, dt * 10); if (d.brace != null && !doorBraced(d)) d.brace = null; }
            foreach (var g in gates) g.anim += ((g.open ? 1 : 0) - g.anim) * Math.Min(1, dt * 2);
            foreach (var h in hides) h.shake = Math.Max(0, h.shake - dt);
            for (int i = decoys.Count - 1; i >= 0; i--) { var d = decoys[i]; d.t += dt; if (d.t >= 0.6f && !d.popped) { d.popped = true; makeNoise(d.x, d.y, 750, "decoy", null); AU.pop(); fx.Add(new Fx { type = "confetti", x = d.x, y = d.y }); fx.Add(new Fx { type = "flash", x = d.x, y = d.y, r = 120 }); } if (d.t > 1.2f) decoys.RemoveAt(i); }
            foreach (var tp in traps) tp.t += dt;
            for (int i = noises.Count - 1; i >= 0; i--) { noises[i].t += dt; if (noises[i].t > 30) noises.RemoveAt(i); }
            for (int i = scratches.Count - 1; i >= 0; i--) { scratches[i].t += dt; if (scratches[i].t > 7) scratches.RemoveAt(i); }
            for (int i = fx.Count - 1; i >= 0; i--) { fx[i].t += dt; if (fx[i].t > 1.5f) fx.RemoveAt(i); }
            for (int i = msgs.Count - 1; i >= 0; i--) { msgs[i].t += dt; if (msgs[i].t > 4.5f) msgs.RemoveAt(i); }
            foreach (var g in gens) if (g.rep > 0 && !g.done) { g.noiseT -= dt; if (g.noiseT <= 0) { g.noiseT = rnd(0.8f, 1.6f); AU.tone(rnd(140, 260), 0.08f, "square", 0.06f * vAt(g.x, g.y, 380)); } }
            if (Minigame.MG != null) Minigame.Update(dt);
            updateAudioState(dt);
            if (role == 's') { var y = (Surv)you; if (y.state == "dead" || y.state == "escaped") { if (spect == null || spect.state == "dead" || spect.state == "escaped") spect = aliveSurv().FirstOrDefault(); } }
            if (endT < 0 && surv.All(s => s.state == "dead" || s.state == "escaped")) endT = t + 2.2f;
            if (endT > 0 && t >= endT) { over = true; EndRound(); }
            // v3.7.3: nobody left free → end now
            if (over) return;
            if (endT < 0 && surv.Any(s => s.state != "dead" && s.state != "escaped") && !surv.Any(s => FREE_ST.Contains(s.state)))
            {
                foreach (var k in killers) if (k.carry != null) k.carry = null;
                foreach (var s in surv) if (s.state != "dead" && s.state != "escaped") elimSurv(s, "stage"); msg("Спасать некому — ночь окончена", "#ff5060"); endT = t + 1.2f;
            }
        }
        // «Закончить сейчас» after the player escaped (v3.7.3)
        public void FinishNow()
        {
            if (over) return; bool open = power || gates.Any(g => g.open); int gd = gens.Count(g => g.done), gn = Math.Max(1, gens.Count);
            foreach (var k in killers) if (k.carry != null) { var s = k.carry; k.carry = null; s.state = "downed"; }
            foreach (var s in surv)
            {
                if (s.state == "dead" || s.state == "escaped") continue; if (s.hide != null) { s.hide.occ = null; s.hide = null; }
                bool free = FREE_ST.Contains(s.state) && s.hp > 0;
                float pEsc = free ? (open ? 0.9f : 0.25f + 0.55f * gd / gn) * (s.hp >= s.maxHp ? 1 : 0.8f) : 0;
                if (random() < pEsc) { s.state = "escaped"; s.fate = "esc"; } else { s.state = "dead"; s.fate = free ? "time" : "stage"; }
            }
            timeScale = 1; over = true; EndRound();
        }
        void updateAudioState(float dt)
        {
            var L = listener(); var k = L != null ? nearestKiller(L) : killer; float chase = 0;
            if (role == 's' && L is Surv ls && ls.state != "dead" && ls.state != "escaped")
            {
                float d = dist(L, k); float TR = 430 * kTerrorMul(k);
                if (d < TR) { heartT -= dt; float f = 1 - d / TR; if (heartT <= 0) { heartT = lerp(1.05f, 0.36f, f); AU.heart(0.25f + f * 0.6f); beat = 1; } }
                bool seen = d < 330 && los(L.x, L.y, k.x, k.y) && ls.state == "normal";
                if (seen) { chase = 0.5f + 0.4f * (1 - d / 330); if (t - lastSting > 14) { lastSting = t; AU.stinger(); flash = Math.Max(flash, 0.15f); } }
                if (killers.Any(kk => kk.bot && !kk.gone && kk.ai.tgt == L && kk.ai.state == "chase")) chase = Math.Max(chase, 0.7f);
            }
            else if (role == 'k')
            {
                if (!k.bot && !kBlind(k)) { var tg = surv.FirstOrDefault(s => s.state == "normal" && dist(s, k) < 300 && los(k.x, k.y, s.x, s.y) && s.invis <= 0); if (tg != null) chase = 0.45f; }
            }
            beat = Math.Max(0, beat - dt * 3);
            AU.setDrone(0.9f, chase);
        }
    }
}
