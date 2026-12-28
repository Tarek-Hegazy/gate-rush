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

        /// <summary>Prefab paths for real skinned clones: the nearest units get a live
        /// SkinnedMeshRenderer with its walk clip playing, the rest stay instanced.</summary>
        public string[] SkinnedModels;
        public string[] EnemySkinnedModels;
        public int SkinnedCount;

        /// <summary>How many units the renderer draws at once.</summary>
        public int MaxVisible = 44;

        private readonly System.Collections.Generic.List<SkinnedMeshRenderer> _skinnedPlayer =
            new System.Collections.Generic.List<SkinnedMeshRenderer>();
        private readonly System.Collections.Generic.List<SkinnedMeshRenderer> _skinnedEnemy =
            new System.Collections.Generic.List<SkinnedMeshRenderer>();
        private bool _skinnedReadyPlayer;
        private bool _skinnedReadyEnemy;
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

        private System.Collections.Generic.List<SkinnedMeshRenderer> SkinnedList(bool player)
        {
            return player ? _skinnedPlayer : _skinnedEnemy;
        }

        private sealed class PoseDriver
        {
            public GameObject go;
            public AnimationClip clip;
            public Transform[] bones;
            public readonly System.Collections.Generic.List<Transform[]> clones =
                new System.Collections.Generic.List<Transform[]>();
        }

        private PoseDriver _drvPlayer;
        private PoseDriver _drvEnemy;

        private PoseDriver Driver(bool player)
        {
            return player ? _drvPlayer : _drvEnemy;
        }

        private void EnsureSkinned(bool player)
        {
            if (player ? _skinnedReadyPlayer : _skinnedReadyEnemy) return;
            if (player) _skinnedReadyPlayer = true; else _skinnedReadyEnemy = true;

            string[] paths = player ? SkinnedModels : EnemySkinnedModels;
            if (paths == null || paths.Length == 0 || SkinnedCount <= 0) return;

            string firstPath = paths[0];
            var prefab = Resources.Load<GameObject>(firstPath);
            if (prefab == null)
            {
                Debug.LogError("[GateRush] skinned crowd prefab missing: " + firstPath);
                return;
            }

            var drv = new PoseDriver();
            drv.go = Object.Instantiate(prefab);
            drv.go.name = "pose-driver";
            drv.go.transform.position = new Vector3(0f, -800f, 0f);
            drv.go.SetActive(true);

            foreach (var c in Resources.LoadAll<AnimationClip>(firstPath))
            {
                if (c == null) continue;
                string lower = c.name.ToLower();
                if (lower.Contains("walk") || lower.Contains("run")) { drv.clip = c; break; }
            }
            if (drv.clip != null) drv.clip.SampleAnimation(drv.go, 0f);

            var all = drv.go.GetComponentsInChildren<Transform>(true);
            var named = new System.Collections.Generic.List<Transform>();
            var names = new System.Collections.Generic.List<string>();
            foreach (var t in all)
            {
                named.Add(t);
                names.Add(t.name);
            }
            drv.bones = named.ToArray();

            var list = SkinnedList(player);
            for (int i = 0; i < SkinnedCount; i++)
            {
                var go = Object.Instantiate(prefab, transform);
                go.name = "unit-skinned-" + (player ? "p" : "e") + i;
                go.transform.localScale = Vector3.one * 0.42f;
                var smr = go.GetComponentInChildren<SkinnedMeshRenderer>();
                if (smr == null) continue;
                list.Add(smr);

                var cloneBones = new Transform[names.Count];
                var lookup = new System.Collections.Generic.Dictionary<string, Transform>();
                foreach (var t in go.GetComponentsInChildren<Transform>(true)) lookup[t.name] = t;
                for (int b = 0; b < names.Count; b++)
                {
                    Transform found;
                    cloneBones[b] = lookup.TryGetValue(names[b], out found) ? found : null;
                }
                drv.clones.Add(cloneBones);
            }

            if (player) _drvPlayer = drv; else _drvEnemy = drv;
            Debug.LogError("[GateRush] skinned crowd " + (player ? "player" : "enemy") + ": " + list.Count +
                " clones, clip=" + (drv.clip != null ? drv.clip.name : "none") + ", bones=" + drv.bones.Length);
        }

        private void DrivePose(bool player, float time)
        {
            var drv = Driver(player);
            if (drv == null || drv.clip == null || drv.bones == null || drv.bones.Length == 0) return;
            float len = Mathf.Max(0.01f, drv.clip.length);
            const int phases = 4;
            for (int p = 0; p < phases; p++)
            {
                float t = Mathf.Repeat(time * 1.7f + p * len / phases, len);
                drv.clip.SampleAnimation(drv.go, t);
                for (int i = p; i < drv.clones.Count; i += phases)
                {
                    var bones = drv.clones[i];
                    for (int b = 0; b < bones.Length && b < drv.bones.Length; b++)
                    {
                        if (bones[b] == null) continue;
                        bones[b].localRotation = drv.bones[b].localRotation;
                        bones[b].localPosition = drv.bones[b].localPosition;
                    }
                }
            }
        }

        public void Draw(UnitData[] units, int count, bool player, float time)
        {
            EnsureSkinned(player);
            DrivePose(player, time);
            var skinned = SkinnedList(player);
            int skinnedUsed = 0;
            if (skinned.Count > 0)
            {
                for (int i = 0; i < count && skinnedUsed < skinned.Count; i++)
                {
                    if (!units[i].alive) continue;
                    var smr = skinned[skinnedUsed];
                    if (smr != null)
                    {
                        smr.transform.position = units[i].pos;
                        smr.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                        smr.enabled = true;
                    }
                    skinnedUsed++;
                }
                for (int k = skinnedUsed; k < skinned.Count; k++)
                {
                    if (skinned[k] != null) skinned[k].enabled = false;
                }
            }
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
                    if (i >= MaxVisible) continue;
                    if (i < skinnedUsed) continue;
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
