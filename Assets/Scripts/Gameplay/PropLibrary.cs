using System.Collections.Generic;
using UnityEngine;

namespace GateRush.Gameplay
{
    /// <summary>
    /// Hands out the CC0 models that ship in Resources/Models. glTFast imports the .glb files at
    /// build time, so they are ordinary prefabs here: no runtime parsing and nothing to await.
    /// Models stay optional — a missing file falls back to the world's own primitives.
    /// </summary>
    public static class PropLibrary
    {
        // Kenney "Mini Arena" / "City Builder" props.
        private static readonly string[] Props =
        {
            "column", "column-damaged", "statue", "banner", "bricks",
            "building-small-a", "building-small-b", "grass-trees"
        };

        // Kenney "Animated Characters Retro" (CC0), supplied by Tarek.
        private static readonly string[] Characters =
        {
            "Characters/character-medium",
            "Characters/character-large",
            "Characters/character-feminine",
            "Characters/anim-walk",
            "Characters/anim-attack",
            "Characters/anim-idle"
        };

        private static readonly Dictionary<string, GameObject> Prefabs = new Dictionary<string, GameObject>();
        private static bool _loaded;

        public static int LoadedCount { get { return Prefabs.Count; } }

        public static bool Has(string name)
        {
            return Prefabs.ContainsKey(name);
        }

        public static void LoadAll()
        {
            if (_loaded) return;
            _loaded = true;

            foreach (string name in Props) Load("Models/" + name);
            foreach (string name in Characters) Load("Models/" + name);

            // Diagnostics: what the importer actually produced under Resources/Models.
            var found = Resources.LoadAll<GameObject>("Models");
            var names = new List<string>();
            foreach (var go in found) names.Add(go.name);
            Debug.LogError("[GateRush] models loaded: " + Prefabs.Count + "/" + (Props.Length + Characters.Length) +
                " | Resources/Models GameObjects: " + found.Length + " [" + string.Join(", ", names) + "]");
        }

        private static void Load(string resourcePath)
        {
            var prefab = Resources.Load<GameObject>(resourcePath);
            if (prefab == null)
            {
                Debug.LogWarning("[GateRush] model missing: " + resourcePath);
                return;
            }
            Prefabs[resourcePath.Substring("Models/".Length)] = prefab;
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
            if (filter != null) return filter.sharedMesh;
            var skinned = prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
            return skinned != null ? skinned.sharedMesh : null;
        }
    }
}
