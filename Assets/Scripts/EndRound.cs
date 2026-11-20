using System.Linq;
namespace WW
{
    public partial class Game
    {
        // TODO(port j_ui.js endRound: coins/xp/rank/results screen). Minimal version for the core loop:
        public System.Action OnEnd;
        void EndRound()
        {
            if (role == 's') { var y = (Surv)you; resultWin = y.state == "escaped"; }
            else resultWin = surv.Count(s => s.state == "dead") >= (surv.Count + 1) / 2;
            OnEnd?.Invoke();
        }
    }
}
