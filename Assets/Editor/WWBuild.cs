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
    /// Batch-mode project setup and builds (everything else is generated at runtime by Main.cs).
    public static class WWBuild
    {
        const string SCENE = "Assets/Scenes/Main.unity";
        [MenuItem("WW/Setup")]
        public static void Setup()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
            if (!File.Exists(SCENE)) { var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorSceneManager.SaveScene(sc, SCENE); }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SCENE, true) };
            PlayerSettings.companyName = "Luntiksss"; PlayerSettings.productName = "Windup Wonderland";
            PlayerSettings.colorSpace = ColorSpace.Gamma; // canvas-identical colour blending
            PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.resizableWindow = true; PlayerSettings.runInBackground = true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneLinux64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneLinux64, new[] { GraphicsDeviceType.OpenGLCore, GraphicsDeviceType.Vulkan });
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.luntiksss.windupwonderland.unity");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3, GraphicsDeviceType.Vulkan });
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true; PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.bundleVersion = "5.0.0";
            PlayerSettings.SplashScreen.showUnityLogo = false;
            AssetDatabase.SaveAssets();
            Debug.Log("WW_SETUP done");
        }
        static string[] Scenes => EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        public static void BuildLinux() { Setup(); Report(BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = Scenes, locationPathName = "Builds/Linux/WindupWonderland.x86_64", target = BuildTarget.StandaloneLinux64 })); }
        public static void BuildAndroid() { Setup(); EditorUserBuildSettings.buildAppBundle = false; Report(BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = Scenes, locationPathName = "Builds/Android/WindupWonderland-5.0.0-native.apk", target = BuildTarget.Android })); }
        static void Report(BuildReport r)
        {
            Debug.Log($"WW_BUILD {r.summary.platform} result={r.summary.result} size={r.summary.totalSize} errors={r.summary.totalErrors} time={r.summary.totalTime}");
            if (Application.isBatchMode) EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
