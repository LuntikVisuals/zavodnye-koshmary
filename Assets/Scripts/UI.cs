// Screen/UI root (UI Toolkit). Phase-1 core: CSS-pixel metrics + toast; screens are added in UI*.cs files.
using UnityEngine;
namespace WW
{
    public static partial class UI
    {
        public static float DPR => Mathf.Max(1, Screen.dpi > 0 ? Mathf.Min(Screen.dpi / 160f, 4) : 1);
        public static float W => Screen.width / DPR; public static float H => Screen.height / DPR;
        public static string toastText; public static float toastUntil;
        public static void Toast(string t, float ms) { toastText = t; toastUntil = Time.unscaledTime + ms / 1000f; }
    }
}
