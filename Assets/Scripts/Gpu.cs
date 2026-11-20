// Windup Wonderland (Unity): GPU-accelerated Skia (OpenGL / GLES on Unity's own context). Needs single-threaded rendering
// (Android: MT rendering off; Linux: -force-gfx-direct). Falls back to the CPU rasterizer when no GL context is current.
using System;
using SkiaSharp;
using UnityEngine;

namespace WW
{
    public static class Gpu
    {
        public static GRContext Ctx; public static int MaxTex = 4096; public static string Info = "cpu";
        public static bool TryInit()
        {
            try
            {
                if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.OpenGLCore && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3) { Info = "cpu (gfx " + SystemInfo.graphicsDeviceType + ")"; return false; }
                if (SystemInfo.renderingThreadingMode != UnityEngine.Rendering.RenderingThreadingMode.Direct) { Info = "cpu (render thread " + SystemInfo.renderingThreadingMode + ")"; return false; }
                var gi = GRGlInterface.Create();
                if ((gi == null || !gi.Validate()) && SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3) gi = GRGlInterface.CreateGles(name => EglProc(name));
                if (gi == null || !gi.Validate()) { Info = "cpu (no GL interface)"; return false; }
                Ctx = GRContext.CreateGl(gi);
                if (Ctx == null) { Info = "cpu (GRContext failed)"; return false; }
                Ctx.SetResourceCacheLimit(256L * 1024 * 1024);
                MaxTex = Math.Min(SystemInfo.maxTextureSize, Ctx.GetMaxSurfaceSampleCount(SKColorType.Rgba8888) > 0 ? 16384 : 4096);
                Info = "gpu " + SystemInfo.graphicsDeviceType + " " + SystemInfo.graphicsDeviceName + " max=" + MaxTex;
                return true;
            }
            catch (Exception e) { Info = "cpu (" + e.Message + ")"; Ctx = null; return false; }
        }
        [System.Runtime.InteropServices.DllImport("EGL")] static extern IntPtr eglGetProcAddress(string name);
        static IntPtr EglProc(string name) { try { return eglGetProcAddress(name); } catch (Exception) { return IntPtr.Zero; } }
        public static void Begin() { Ctx?.ResetContext(GRGlBackendState.All); }
        public static void End() { if (Ctx == null) return; Ctx.Flush(); GL.InvalidateState(); }
    }
}
