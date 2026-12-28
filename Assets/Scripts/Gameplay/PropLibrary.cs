using System.Collections.Generic;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

namespace GateRush.Gameplay
{
    /// <summary>
    /// Loads the CC0 glTF models that ship in StreamingAssets and hands out instances.
    /// Models stay optional: if a file is missing the world keeps its own primitives,
    /// so a build never depends on a download having succeeded.
    /// </summary>
    public static class PropLibrary
    {
        private static readonly string[] Names =
        {
            "character-soldier",
            "column",
            "column-damaged",
            "statue",
            "banner",
            "bricks",
            "building-small-a",
            "grass-trees"
        };

        private static readonly Dictionary<string, GameObject> Prefabs = new Dictionary<string, GameObject>();
        private static bool _started;

        public static int LoadedCount { get { return Prefabs.Count; } }

        public static bool Has(string name)
        {
            return Prefabs.ContainsKey(name);
        }

        public static async Task LoadAll()
        {
            if (_started) return;
            _started = true;

            var holder = new GameObject("PropLibrary");
            Object.DontDestroyOnLoad(holder);

            foreach (string name in Names)
            {
                string url = Application.streamingAssetsPath + "/Models/" + name + ".glb";
                try
                {
                    var gltf = new GltfImport();
                    bool ok = await gltf.Load(url);
                    if (!ok)
                    {
                        Debug.LogWarning("[GateRush] prop '" + name + "' failed to parse from " + url);
                        continue;
                    }

                    var go = new GameObject("prop_" + name);
                    go.transform.SetParent(holder.transform, false);
                    await gltf.InstantiateMainSceneAsync(go.transform);
                    go.SetActive(false);
                    Prefabs[name] = go;
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning("[GateRush] prop '" + name + "' failed: " + e.Message);
                }
            }

            Debug.LogError("[GateRush] props loaded: " + Prefabs.Count + "/" + Names.Length);
        }

        /// <summary>Returns an instance of a loaded model, or null when the model is not available.</summary>
        public static GameObject Spawn(string name, Transform parent, Vector3 pos, float scale, float yaw)
        {
            GameObject prefab;
            if (!Prefabs.TryGetValue(name, out prefab) || prefab == null) return null;

            GameObject go = Object.Instantiate(prefab, parent);
            go.name = name;
            go.SetActive(true);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = Vector3.one * scale;
            return go;
        }

        /// <summary>The first mesh of a loaded model, for the instanced crowd.</summary>
        public static Mesh FirstMesh(string name)
        {
            GameObject prefab;
            if (!Prefabs.TryGetValue(name, out prefab) || prefab == null) return null;
            var filter = prefab.GetComponentInChildren<MeshFilter>(true);
            return filter != null ? filter.sharedMesh : null;
        }
    }
}
