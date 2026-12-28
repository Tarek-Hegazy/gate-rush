using System.Collections.Generic;
using UnityEngine;

namespace GateRush.Gameplay
{
    /// <summary>
    /// Draws the whole army from a pool of real skinned clones: one instantiated character per
    /// visible unit, each one posed by code and driven by its own walk clip. The old instanced
    /// path drew the bind-pose mesh, which is why a stray unit used to stand in the T-pose on the
    /// field; nothing is drawn from a bind-pose mesh any more.
    /// </summary>
    public sealed class CrowdRenderer : MonoBehaviour
    {
        private sealed class Clone
        {
            public GameObject root;
            public Transform[] bones;
        }

        private sealed class PoseDriver
        {
            public GameObject go;
            public AnimationClip clip;
            public Transform[] bones;
        }

        // Meshes and materials of the level's unit set. The clones carry their own renderers now,
        // so these are only kept as the fallback description of what the crowd is wearing.
        public Mesh[] Variants;
        public Mesh[] PlayerVariants;
        public Mesh[] EnemyVariants;
        public Material[] PlayerVariantMats;
        public Material[] EnemyVariantMats;

        public int PhasesPerModel = 1;

        /// <summary>Prefab paths for the skinned clones that draw the army.</summary>
        public string[] SkinnedModels;
        public string[] EnemySkinnedModels;
        public int SkinnedCount = 44;

        /// <summary>How many units the renderer draws at once.</summary>
        public int MaxVisible = 44;

        /// <summary>Model meshes are authored at a different size than the placeholder capsule.</summary>
        public float UniformScale = 1f;

        /// <summary>Base world scale of one clone; the unit's own scale varies it a little.</summary>
        public float CloneScale = 0.42f;

        private readonly List<Clone> _playerClones = new List<Clone>();
        private readonly List<Clone> _enemyClones = new List<Clone>();
        private bool _readyPlayer;
        private bool _readyEnemy;
        private PoseDriver _drvPlayer;
        private PoseDriver _drvEnemy;

        private Mesh _mesh;
        private Material _playerMat;
        private Material _enemyMat;
        private Camera _cam;

        public void Init(Mesh mesh, Material playerMat, Material enemyMat, Camera cam)
        {
            _mesh = mesh;
            _playerMat = playerMat;
            _enemyMat = enemyMat;
            _cam = cam;
        }

        private List<Clone> Clones(bool player)
        {
            return player ? _playerClones : _enemyClones;
        }

        private PoseDriver Driver(bool player)
        {
            return player ? _drvPlayer : _drvEnemy;
        }

        private void Ensure(bool player)
        {
            if (player ? _readyPlayer : _readyEnemy) return;
            if (player) _readyPlayer = true; else _readyEnemy = true;

            string[] paths = player ? SkinnedModels : EnemySkinnedModels;
            if (paths == null || paths.Length == 0 || SkinnedCount <= 0)
            {
                Debug.LogError("[GateRush] crowd " + (player ? "player" : "enemy") + ": no skinned model path");
                return;
            }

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
            drv.clip = FindClip(drv.go, firstPath);
            if (drv.clip != null) drv.clip.SampleAnimation(drv.go, 0f);
            else PoseBaker.PoseStance(drv.go.transform);
            drv.bones = drv.go.GetComponentsInChildren<Transform>(true);

            var list = Clones(player);
            for (int i = 0; i < SkinnedCount; i++)
            {
                var go = Object.Instantiate(prefab, transform);
                go.name = "unit-" + (player ? "p" : "e") + i;
                go.transform.localScale = Vector3.one * CloneScale;
                // The code pose is applied before anything else, so even a model with no clip
                // (or a clip that failed to import) stands like a soldier instead of a T-pose.
                PoseBaker.PoseStance(go.transform);

                var clone = new Clone { root = go, bones = go.GetComponentsInChildren<Transform>(true) };
                list.Add(clone);
                go.SetActive(false);
            }

            if (player) _drvPlayer = drv; else _drvEnemy = drv;
            Debug.LogError("[GateRush] crowd " + (player ? "player" : "enemy") + ": " + list.Count +
                " clones, clip=" + (drv.clip != null ? drv.clip.name : "none (code pose)") +
                ", bones=" + drv.bones.Length + ", prefab=" + firstPath);
        }

        /// <summary>The model's own walk clip, wherever the importer put it: first on the
        /// instantiated prefab's Animation component, then as sub-assets of the model path.</summary>
        private static AnimationClip FindClip(GameObject go, string resourcePath)
        {
            AnimationClip idle = null;
            AnimationClip any = null;

            var anim = go.GetComponentInChildren<Animation>();
            if (anim != null)
            {
                foreach (AnimationState state in anim)
                {
                    if (state == null || state.clip == null) continue;
                    string n = state.clip.name.ToLowerInvariant();
                    if (n.Contains("walk") || n.Contains("run")) return state.clip;
                    if (idle == null && n.Contains("idle")) idle = state.clip;
                    if (any == null) any = state.clip;
                }
            }

            foreach (var clip in Resources.LoadAll<AnimationClip>(resourcePath))
            {
                if (clip == null) continue;
                string n = clip.name.ToLowerInvariant();
                if (n.Contains("walk") || n.Contains("run")) return clip;
                if (idle == null && n.Contains("idle")) idle = clip;
                if (any == null) any = clip;
            }

            return idle != null ? idle : any;
        }

        private void DrivePose(bool player, float time)
        {
            var drv = Driver(player);
            if (drv == null || drv.clip == null || drv.bones == null || drv.bones.Length == 0) return;
            var clones = Clones(player);
            if (clones.Count == 0) return;

            float len = Mathf.Max(0.01f, drv.clip.length);
            const int phases = 4;
            for (int p = 0; p < phases; p++)
            {
                float t = Mathf.Repeat(time * 1.7f + p * len / phases, len);
                drv.clip.SampleAnimation(drv.go, t);
                for (int i = p; i < clones.Count; i += phases)
                {
                    var bones = clones[i].bones;
                    if (bones == null) continue;
                    int n = Mathf.Min(bones.Length, drv.bones.Length);
                    for (int b = 0; b < n; b++)
                    {
                        if (bones[b] == null || drv.bones[b] == null) continue;
                        bones[b].localRotation = drv.bones[b].localRotation;
                        bones[b].localPosition = drv.bones[b].localPosition;
                    }
                }
            }
        }

        public void Draw(UnitData[] units, int count, bool player, float time)
        {
            Ensure(player);
            DrivePose(player, time);

            var clones = Clones(player);
            if (clones.Count == 0) return;

            int used = 0;
            int limit = Mathf.Min(MaxVisible, clones.Count);
            for (int i = 0; i < count && used < limit; i++)
            {
                if (!units[i].alive) continue;
                var clone = clones[used];
                used++;
                if (clone.root == null) continue;
                if (!clone.root.activeSelf) clone.root.SetActive(true);
                Transform t = clone.root.transform;
                t.position = units[i].pos;
                t.rotation = Quaternion.Euler(0f, 180f, 0f);
                float s = Mathf.Clamp(units[i].scale * 0.8f, 0.3f, 0.5f);
                t.localScale = new Vector3(s, s, s);
            }

            for (int k = used; k < clones.Count; k++)
            {
                var clone = clones[k];
                if (clone.root != null && clone.root.activeSelf) clone.root.SetActive(false);
            }
        }
    }
}
