using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using GateRush.Data;

namespace GateRush.EditorTools
{
    /// <summary>
    /// Build entry points for CI and for Tarek's local menu.
    /// The project deliberately generates its scene and theme asset here instead of
    /// committing hand-written YAML, so a build can never fail on a stale asset file.
    /// </summary>
    public static class BuildScript
    {
        private const string ScenePath = "Assets/Scenes/Bootstrap.unity";
        private const string ThemePath = "Assets/Resources/Theme/PharaohTheme.asset";
        private const string AndroidOut = "build/Android/GateRush.apk";
        private const string WebGlOut = "build/WebGL";

        [MenuItem("Gate Rush/Build Android APK")]
        public static void BuildAndroid()
        {
            PrepareProject();

            PlayerSettings.companyName = "Shams AI";
            PlayerSettings.productName = "Pharaoh Army";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.tarekh.gaterush");
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            Directory.CreateDirectory("build/Android");
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = AndroidOut,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Report(report);
        }

        [MenuItem("Gate Rush/Build WebGL (screenshots)")]
        public static void BuildWebGL()
        {
            PrepareProject();

            PlayerSettings.companyName = "Shams AI";
            PlayerSettings.productName = "Pharaoh Army";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.runInBackground = true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.WebGL, ScriptingImplementation.IL2CPP);
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.template = "PROJECT:GateRush";

            Directory.CreateDirectory(WebGlOut);
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = WebGlOut,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Report(report);
        }

        [MenuItem("Gate Rush/Prepare project assets")]
        public static void PrepareProject()
        {
            GraphicsSettings.defaultRenderPipeline = null;
            QualitySettings.renderPipeline = null;
            QualitySettings.antiAliasing = 2;
            QualitySettings.vSyncCount = 0;

            EnsureTheme();
            EnsureScene();

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        private static void EnsureTheme()
        {
            if (File.Exists(ThemePath)) return;
            Directory.CreateDirectory("Assets/Resources/Theme");
            AssetDatabase.Refresh();
            ThemeConfig theme = ScriptableObject.CreateInstance<ThemeConfig>();
            AssetDatabase.CreateAsset(theme, ThemePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[GateRush] Created " + ThemePath);
        }

        private static void EnsureScene()
        {
            if (File.Exists(ScenePath)) return;
            Directory.CreateDirectory("Assets/Scenes");
            AssetDatabase.Refresh();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[GateRush] Created " + ScenePath);
        }

        private static void Report(BuildReport report)
        {
            if (report == null)
            {
                Debug.LogError("[GateRush] Build produced no report.");
                EditorApplication.Exit(1);
                return;
            }

            BuildSummary summary = report.summary;
            Debug.Log(string.Format("[GateRush] Build {0}: {1} bytes, {2} errors, {3:0.0}s",
                summary.result, summary.totalSize, summary.totalErrors, summary.totalTime.TotalSeconds));

            if (summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}
