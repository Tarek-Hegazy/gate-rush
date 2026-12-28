using UnityEngine;
using UnityEngine.Rendering;

namespace GateRush.Gameplay
{
    /// <summary>
    /// Draws a whole crowd with two instanced draw calls instead of one GameObject per unit.
    /// 500 units cost the same as 5 in the transform system.
    /// </summary>
    public sealed class CrowdRenderer : MonoBehaviour
    {
        private const int Batch = 1023;

        private Mesh _mesh;

        /// <summary>Model variants drawn for one army; a unit picks one by index, so a
        /// mummy level and a pharaoh level share this renderer with no code change.</summary>
        public Mesh[] Variants;
        public Mesh[] PlayerVariants;
        public Mesh[] EnemyVariants;
        public Material[] PlayerVariantMats;
        public Material[] EnemyVariantMats;

        /// <summary>How many walk phases were baked per model; the crowd steps through them
        /// over time so the army reads as running instead of a frozen pose.</summary>
        public int PhasesPerModel = 1;
        private Material _playerMat;
        private Material _enemyMat;
        private Camera _cam;

        /// <summary>Model meshes are authored at a different size than the placeholder capsule.</summary>
        public float UniformScale = 1f;

        private readonly Matrix4x4[] _buffer = new Matrix4x4[Batch];

        public void Init(Mesh mesh, Material playerMat, Material enemyMat, Camera cam)
        {
            _mesh = mesh;
            _playerMat = playerMat;
            _enemyMat = enemyMat;
            _cam = cam;
        }

        public void Draw(UnitData[] units, int count, bool player, float time)
        {
            Mesh[] chosen = player ? PlayerVariants : EnemyVariants;
            Mesh[] meshes = (chosen != null && chosen.Length > 0) ? chosen
                : (Variants != null && Variants.Length > 0) ? Variants
                : new[] { _mesh };
            if (meshes == null || meshes.Length == 0) return;
            Material mat = player ? _playerMat : _enemyMat;
            Material[] varMats = player ? PlayerVariantMats : EnemyVariantMats;
            if (mat == null && (varMats == null || varMats.Length == 0)) return;

            int n = meshes.Length;
            for (int v = 0; v < n; v++)
            {
                if (meshes[v] == null) continue;
                int filled = 0;
                for (int i = 0; i < count; i++)
                {
                    if (!units[i].alive) continue;
                    int models = PhasesPerModel > 0 ? Mathf.Max(1, n / PhasesPerModel) : n;
                    int step = PhasesPerModel > 1 ? ((int)(time * 9f)) % PhasesPerModel : 0;
                    int modelIndex = i % models;
                    int phase = PhasesPerModel > 1 ? (i / models + step) % PhasesPerModel : 0;
                    int pick = modelIndex * Mathf.Max(1, PhasesPerModel) + phase;
                    if (pick >= n) pick = i % n;
                    if (n > 1 && pick != v) continue;

                    float bob = Mathf.Sin(time * 9f + units[i].bobPhase) * 0.06f;
                    float squash = 1f + Mathf.Sin(time * 18f + units[i].bobPhase) * 0.04f;
                    Vector3 p = units[i].pos;
                    p.y += bob;

                    Quaternion rot = Quaternion.Euler(7f, 0f, Mathf.Sin(time * 6f + units[i].bobPhase) * 4f);
                    float s = units[i].scale * UniformScale;
                    Vector3 scale = new Vector3(s, s * squash, s);
                    _buffer[filled++] = Matrix4x4.TRS(p, rot, scale);

                    if (filled == Batch)
                    {
                        Flush(VariantMat(varMats, v, mat), filled, player, meshes[v]);
                        filled = 0;
                    }
                }
                if (filled > 0) Flush(VariantMat(varMats, v, mat), filled, player, meshes[v]);
            }
        }

        private static Material VariantMat(Material[] mats, int index, Material fallback)
        {
            if (mats != null && index < mats.Length && mats[index] != null) return mats[index];
            return fallback;
        }

        private static int _flushes;

        private void Flush(Material mat, int count, bool player, Mesh mesh)
        {
            if (++_flushes % 60 == 1)
            {
                Vector3 p0 = _buffer[0].GetColumn(3);
                Vector3 s0 = _buffer[0].lossyScale;
                Color c = mat.color;
                Debug.LogError("[GateRush] crowd draw count=" + count + " first=" + p0.ToString("F1") +
                    " scale=" + s0.ToString("F2") + " matAlpha=" + c.a.ToString("F2") +
                    " matColor=" + ColorUtility.ToHtmlStringRGB(c) + " shader=" + (mat.shader != null ? mat.shader.name : "null") +
                    " instancing=" + SystemInfo.supportsInstancing + " layer=" + gameObject.layer);
            }


            // One DrawMesh per unit: no GameObjects and no transform overhead, and unlike
            // DrawMeshInstanced it still draws when a build strips the instancing shader variant.
            for (int i = 0; i < count; i++)
            {
                Graphics.DrawMesh(mesh, _buffer[i], mat, gameObject.layer, _cam, 0, null,
                    ShadowCastingMode.On, true);
            }
        }
    }
}
