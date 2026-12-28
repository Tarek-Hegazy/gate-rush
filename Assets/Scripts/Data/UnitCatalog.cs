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
            var list = new List<Mesh>();
            anyLoaded = false;
            if (set != null && set.models != null)
            {
                foreach (var path in set.models)
                {
                    var m = Gameplay.PropLibrary.FirstMesh(path);
                    if (m != null) list.Add(m);
                }
            }
            anyLoaded = list.Count > 0;
            return list.ToArray();
        }
    }
}
