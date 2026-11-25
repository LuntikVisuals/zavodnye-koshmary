using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace WW.EditorTools
{
    public static class WWBuild
    {
        const string SCENE = "Assets/Scenes/Main.unity";

        public static void Setup()
        {
            // native plugins: SkiaSharp per platform
            ConfigPlugin("Assets/Plugins/SkiaSharp/Linux/libSkiaSharp.so", BuildTarget.StandaloneLinux64, "x86_64");
            ConfigAndroid("Assets/Plugins/Android/libs/arm64-v8a/libSkiaSharp.so", "ARM64");
            ConfigAndroid("Assets/Plugins/Android/libs/x86_64/libSkiaSharp.so", "X86_64");
            var dll = AssetImporter.GetAtPath("Assets/Plugins/SkiaSharp/SkiaSharp.dll") as PluginImporter;
            if (dll != null) { dll.SetCompatibleWithAnyPlatform(true); dll.SetCompatibleWithEditor(true); dll.SaveAndReimport(); }

            if (!File.Exists(SCENE))
            {
                Directory.CreateDirectory("Assets/Scenes");
                var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var cam = new GameObject("Main Camera");
                var c = cam.AddComponent<Camera>(); c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; c.orthographic = true;
                cam.tag = "MainCamera";
                var boot = new GameObject("WW");
                boot.AddComponent<WW.Boot>();
                EditorSceneManager.SaveScene(sc, SCENE);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SCENE, true) };

            PlayerSettings.companyName = "LuntikVisuals"; PlayerSettings.productName = "Windup Wonderland";
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.allowUnsafeCode = true;
            PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Standalone, ApiCompatibilityLevel.NET_Standard);
            PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Android, ApiCompatibilityLevel.NET_Standard);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneLinux64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneLinux64, new[] { GraphicsDeviceType.OpenGLCore });
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            var be = System.Environment.GetEnvironmentVariable("WW_LINUX_BACKEND") == "il2cpp" ? ScriptingImplementation.IL2CPP : ScriptingImplementation.Mono2x;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, be);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.luntikvisuals.zavodnyekoshmary");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true; PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.bundleVersion = "5.0.0";
            PlayerSettings.Android.bundleVersionCode = 25;
            PlayerSettings.SplashScreen.show = false; PlayerSettings.SplashScreen.showUnityLogo = false; // no "Made with Unity" splash (Максим)
            PlayerSettings.MTRendering = false; // GPU Skia shares Unity's GL context on the main thread
            PlayerSettings.SetMobileMTRendering(NamedBuildTarget.Android, false);
            PlayerSettings.graphicsJobs = false;
            PlayerSettings.stripEngineCode = false;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Minimal);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Standalone, ManagedStrippingLevel.Minimal);
            // legacy input manager
            var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").FirstOrDefault();
            if (ps != null) { var so = new SerializedObject(ps); var p = so.FindProperty("activeInputHandler"); if (p != null) { p.intValue = 0; so.ApplyModifiedProperties(); } }
            GfxSetup.Ensure();
            AssetDatabase.SaveAssets();
        }

        static void ConfigPlugin(string path, BuildTarget t, string cpu)
        {
            var imp = AssetImporter.GetAtPath(path) as PluginImporter; if (imp == null) { Debug.LogError("WW_BUILD no plugin " + path); return; }
            imp.SetCompatibleWithAnyPlatform(false);
            imp.SetCompatibleWithEditor(true); imp.SetEditorData("CPU", cpu); imp.SetEditorData("OS", "Linux");
            imp.SetCompatibleWithPlatform(t, true); imp.SetPlatformData(t, "CPU", cpu);
            imp.SaveAndReimport();
        }
        static void ConfigAndroid(string path, string cpu)
        {
            var imp = AssetImporter.GetAtPath(path) as PluginImporter; if (imp == null) { Debug.LogError("WW_BUILD no plugin " + path); return; }
            imp.SetCompatibleWithAnyPlatform(false); imp.SetCompatibleWithEditor(false);
            imp.SetCompatibleWithPlatform(BuildTarget.Android, true); imp.SetPlatformData(BuildTarget.Android, "CPU", cpu);
            imp.SaveAndReimport();
        }

        static string[] Scenes => EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        public static void SetupAndBuildLinux() { Setup(); BuildLinux(); }
        public static void SetupAndBuildAndroid() { Setup(); BuildAndroid(); }
        public static void BuildLinux()
        {
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = Scenes, locationPathName = "Builds/Linux/WindupWonderland.x86_64", target = BuildTarget.StandaloneLinux64, options = BuildOptions.None });
            Report(r);
        }
        public static void BuildAndroid()
        {
            EditorUserBuildSettings.buildAppBundle = false;
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = Scenes, locationPathName = "Builds/Android/WindupWonderland-5.0.0.apk", target = BuildTarget.Android, options = BuildOptions.None });
            Report(r);
        }
        static void Report(BuildReport r)
        {
            Debug.Log("WW_BUILD " + r.summary.result + " errors=" + r.summary.totalErrors + " size=" + r.summary.totalSize + " t=" + r.summary.totalTime);
            if (Application.isBatchMode) EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
