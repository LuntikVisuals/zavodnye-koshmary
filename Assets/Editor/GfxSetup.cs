// WW graphics (engine render): creates the URP 2D renderer + pipeline asset once and makes it the active pipeline.
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace WW.EditorTools
{
    public static class GfxSetup
    {
        const string DIR = "Assets/Gfx/URP", R2D = DIR + "/WW2DRenderer.asset", URP = DIR + "/WWURP.asset";
        public static void Ensure()
        {
            Directory.CreateDirectory(DIR);
            var rd = AssetDatabase.LoadAssetAtPath<Renderer2DData>(R2D);
            if (rd == null)
            {
                rd = ScriptableObject.CreateInstance<Renderer2DData>();
                var ppd = typeof(PostProcessData).GetMethod("GetDefaultPostProcessData", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(null, null);
                typeof(Renderer2DData).GetField("m_PostProcessData", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(rd, ppd);
                AssetDatabase.CreateAsset(rd, R2D);
                ResourceReloader.ReloadAllNullIn(rd, "Packages/com.unity.render-pipelines.universal");
                EditorUtility.SetDirty(rd);
            }
            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(URP);
            if (urp == null)
            {
                urp = UniversalRenderPipelineAsset.Create(rd);
                AssetDatabase.CreateAsset(urp, URP);
            }
            urp.supportsHDR = false;          // gamma project, LDR is enough and cheaper on phones
            urp.msaaSampleCount = 1;
            urp.renderScale = 1f;
            EditorUtility.SetDirty(urp);
            GraphicsSettings.defaultRenderPipeline = urp;
            for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.renderPipeline = urp; }
            AssetDatabase.SaveAssets();
            Debug.Log("WW_GFX setup ok pp=" + (typeof(Renderer2DData).GetField("m_PostProcessData", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(rd) != null));
        }
        public static void EnsureBatch() { Ensure(); if (Application.isBatchMode) EditorApplication.Exit(0); }
    }
}
