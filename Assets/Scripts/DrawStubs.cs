// Art not yet transliterated — temporary fallbacks (tracked in PORT_PLAN.md, section "Art").
using System.Collections.Generic;
namespace WW
{
    public static partial class Dr
    {
        public static readonly HashSet<string> NEWK = new HashSet<string>();
        public static void drawAnimFace(Cv c, string id, float cx, float cy, float S, float t, float jaw, float glow, Ch chx = null) { }
        public static void drawPriestTop(Cv c, Surv s, float t) { }
        public static void drawJasonTop(Cv c, Ent e, float t, bool surv) { }
        public static void drawNewKillTop(Cv c, Killer k, float t) { }
        public static void skinTopFX(Cv c, Ent e, float t) { }
        public static void drawPumpkinHeadTop(Cv c, float x, float y, float r, float t, string eye) { }
    }
}
