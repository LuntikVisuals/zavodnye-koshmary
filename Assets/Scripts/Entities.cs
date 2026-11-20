// Runtime state objects — same fields as the JS objects of v4.0.1 (mkSurv/mkKiller/newRound in e_game.js).
using System.Collections.Generic;
using UnityEngine;

namespace WW
{
    public class P { public float x, y; public P() { } public P(float x, float y) { this.x = x; this.y = y; } }
    public class Interact { public string type, label; public object o; public bool hold; }
    public class ItemSlot { public string type; public int uses; }
    public class Act { public string type; public object o; public float t, dur; }
    public class Chan { public string type; public float t, dur, beat; public Surv tgt; public Gen gen; }

    public class AI
    {
        public List<int[]> path; public int pi; public float repath, think, fear, hideT, lastKt = -99, stuckT, lx, ly, jit, jitA, gx, gy, fleeT, braceUntil, think2, litSeen = -99, litOther, wwHes;
        public bool hasLk; public float lkx, lky; public P flee, spot, wand; public Gen gen, repairGen; public Hide hideTgt; public Gate gate; public int lastTile = -1;
        // killer
        public string state = "patrol"; public Surv tgt, dnT; public float lastX, lastY, seenT, noSeeT, invX, invY, invT, huntT, lookT, patrolT, lingerT, lastVX, lastVY; public bool hasP; public float pX, pY;
        public P patrol, wander; public Hide sawHide, spotH; public bool searchedHere;
        public Dictionary<string, float> searched = new Dictionary<string, float>(); public Dictionary<int, float> tried = new Dictionary<int, float>();
        public int blockDoorI = -1; public float blockDoorUntil;
    }

    public abstract class Ent
    {
        public char kind; public Ch ch; public bool bot; public float x, y, r, face, wantX, wantY; public bool moving; public Door doorHit; public Interact ctx; public AI ai = new AI();
        public float stepT;
    }
    public class Surv : Ent
    {
        public int idx; public float hp, maxHp; public string state = "normal"; public float stamina = 1; public bool exhausted, sprint;
        public ItemSlot item; public float abCd = 6, boost, invis, inv, bleed, stageT, wiggle, trapped, revealT, cocoon, burst, holy, movedT = 9, ventT, noiseT, scratchT;
        public int stageCount, slot = -1; public Hide hide; public Act act; public Chan chan; public Vent vent; public Gen repairing; public string fate = ""; public P hidePrev; public bool webbed; public Surv helper; public float stageMax;
        public bool __strobe; public float tentWarn = -9;
    }
    public class Killer : Ent
    {
        public float atkCd, swing, lunge, lungeCd = 2, bashCd, wipe, stun, powCd = 12, charge, channel, channelMax = 1, unseen, servoT, count, mergeT; public bool gone;
        public Surv carry; public Killer partner; public P channelTo; public Search search; public bool noInvest; public string half; public P patrolPt;
    }
    public class Search { public Hide h; public float t; }
    public class Gen { public int id, tx, ty; public float x, y, prog, rep, noiseT, spark; public bool done; public string mgNext; }
    public class Gate { public GateDef def; public int side; public bool open; public float prog, x, y, lx, ly, anim; }
    public class Hide { public string type; public int tx, ty; public float x, y, shake; public Surv occ; }
    public class Vent { public float x, y; public P to; }
    public class Item { public string type; public int uses; public float x, y; }
    public class Noise { public float x, y, r, t, t0; public string kind; public Ent src; }
    public class Scratch { public float x, y, a, t; }
    public class Trap { public float x, y, t; }
    public class Fx { public string type; public float x, y, t, a, r; public string col; public bool small; }
    public class Decoy { public float x0, y0, x, y, t; public bool popped; public Surv by; }
    public class Msg { public string text, col; public float t; }
    public class Note { public string id; public float x, y; }
    public class Jump { public string id; public Ch ch; public float t, dur; }
    public class Stats { public int gens, hits, downs, elims, rescues, revives, stuns, hides, steps, gotHit, breaks, traps, trapCoins, tentEsc, portals; public float braceT; }
}
