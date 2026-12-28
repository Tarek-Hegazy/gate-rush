using System.Collections.Generic;
using UnityEngine;

namespace GateRush.Data
{
    /// <summary>
    /// Which unit models dress a level. Every entry is a Resources path, so a new
    /// enemy type is a dropped .glb plus one line here: same rig, same animator,
    /// same crowd renderer.
    /// </summary>
    public static class UnitCatalog
    {
        public sealed class UnitSet
        {
            public string id;
            public string[] models;
            public Color tint;
            public float scale;
        }

        public static readonly UnitSet Pharaoh = new UnitSet
        {
            id = "pharaoh",
            models = new[] { "Models/Units/pharaoh", "Models/Units/spear-guard" },
            tint = Color.white,
            scale = 0.36f
        };

        public static readonly UnitSet Mummy = new UnitSet
        {
            id = "mummy",
            models = new[] { "Models/Units/mummy" },
            tint = new Color(0.96f, 0.92f, 0.84f),
            scale = 0.42f
        };

        public static readonly UnitSet[] All = { Pharaoh, Mummy };

        /// <summary>Levels 1-20 are pharaoh, 21-40 mummy, then it alternates.</summary>
        public static UnitSet ForLevel(int level)
        {
            if (level <= 20) return Pharaoh;
            if (level <= 40) return Mummy;
            return All[(level / 20) % All.Length];
        }

        public static Mesh[] LoadMeshes(UnitSet set, out bool anyLoaded)
        {
            Material[] mats;
            return LoadMeshes(set, out anyLoaded, out mats);
        }

        /// <summary>Loads the model's own mesh and its own material, so a Polyfork unit keeps
        /// its texture instead of inheriting the army's tint.</summary>
        public static Mesh[] LoadMeshes(UnitSet set, out bool anyLoaded, out Material[] materials)
        {
            var list = new List<Mesh>();
            var matList = new List<Material>();
            anyLoaded = false;
            if (set != null && set.models != null)
            {
                foreach (var path in set.models)
                {
                    var prefab = Resources.Load<GameObject>(path);
                    if (prefab == null) continue;
                    var smr = prefab.GetComponentInChildren<SkinnedMeshRenderer>();
                    if (smr != null && smr.sharedMesh != null)
                    {
                        list.Add(smr.sharedMesh);
                        matList.Add(smr.sharedMaterial);
                        continue;
                    }
                    var mf = prefab.GetComponentInChildren<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null)
                    {
                        list.Add(mf.sharedMesh);
                        matList.Add(mf.GetComponent<MeshRenderer>()?.sharedMaterial);
                    }
                }
            }
            anyLoaded = list.Count > 0;
            materials = matList.ToArray();
            return list.ToArray();
        }
    }
}
