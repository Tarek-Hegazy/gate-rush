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

        /// <summary>
        /// The built-in Standard shader is only packed when something references it. A WebGL build
        /// that strips it falls back to Legacy Diffuse, which cannot instance the crowd at all.
        /// </summary>
        private static void EnsureAlwaysIncludedShaders()
        {
            var wanted = new[] { "Standard", "Sprites/Default", "Unlit/Color", "Unlit/Texture", "Particles/Standard Unlit" };
            var graphics = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
            if (graphics == null) return;

            var so = new SerializedObject(graphics);
            SerializedProperty list = so.FindProperty("m_AlwaysIncludedShaders");
            if (list == null) return;

            foreach (string name in wanted)
            {
                Shader shader = Shader.Find(name);
                if (shader == null) continue;
                bool present = false;
                for (int i = 0; i < list.arraySize; i++)
                {
                    if (list.GetArrayElementAtIndex(i).objectReferenceValue == shader) { present = true; break; }
                }
                if (present) continue;
                list.InsertArrayElementAtIndex(list.arraySize);
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = shader;
            }
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        // Quaternius "Stylized Nature" pack, CC0, mirrored on GitHub: no account, no purchase.
        private const string PropBaseUrl =
            "https://raw.githubusercontent.com/tilakpatell/tilakverse-assets/main/quaternius/stylized-nature-megakit/FBX%20(Unity)/";

        private static readonly string[] PropFiles =
        {
            "DeadTree_1", "DeadTree_2", "DeadTree_3", "Bush_Large", "Fern_1",
            "Rock_Big_1", "Rock_Medium_1", "Grass_Common_Tall"
        };

        /// <summary>Pulls the CC0 prop models into Resources so the build ships real meshes, not just primitives.</summary>
        private static void FetchCc0Props()
        {
            const string dir = "Assets/Resources/Nature";
            if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
            if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets/Resources", "Nature");

            int fetched = 0;
            using (var client = new System.Net.WebClient())
            {
                foreach (string name in PropFiles)
                {
                    string path = dir + "/" + name + ".fbx";
                    if (File.Exists(path)) { fetched++; continue; }
                    try
                    {
                        client.DownloadFile(PropBaseUrl + name + ".fbx", path);
                        fetched++;
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning("[GateRush] prop download failed for " + name + ": " + e.Message);
                    }
                }
            }
            AssetDatabase.Refresh();
            Debug.Log("[GateRush] CC0 props available: " + fetched + "/" + PropFiles.Length);
        }

        /// <summary>
        /// Creates Resources/Mats/Solid so a Standard-shader material ships with the build and the
        /// crowd can keep GPU instancing instead of the Legacy fallback that draws nothing.
        /// </summary>
        private static void EnsureMaterialTemplates()
        {
            const string dir = "Assets/Resources/Mats";
            const string path = dir + "/Solid.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;

            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) return;

            if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
            if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets/Resources", "Mats");

            var mat = new Material(shader) { name = "Solid" };
            mat.enableInstancing = true;
            mat.SetFloat("_Glossiness", 0.15f);
            AssetDatabase.CreateAsset(mat, path);
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Gate Rush/Prepare project assets")]
        public static void PrepareProject()
        {
            GraphicsSettings.defaultRenderPipeline = null;
            EnsureAlwaysIncludedShaders();
            EnsureMaterialTemplates();
            FetchCc0Props();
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
