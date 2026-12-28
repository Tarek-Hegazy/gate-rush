using UnityEngine;

namespace GateRush.Gameplay
{
    /// <summary>
    /// Turns a rigged character prefab into a posed static mesh, so the crowd can keep drawing
    /// hundreds of units with DrawMesh while the soldiers stand and march instead of a T-pose.
    /// </summary>
    public static class PoseBaker
    {
        /// <summary>Lowers the arms from the bind T-pose into a marching stance.</summary>
        public static void PoseArms(Transform root, float down = 68f, float elbow = 18f)
        {
            Rotate(root, "RightArm", 0f, 0f, -down);
            Rotate(root, "LeftArm", 0f, 0f, down);
            Rotate(root, "RightForeArm", 0f, 0f, -elbow);
            Rotate(root, "LeftForeArm", 0f, 0f, elbow);
        }

        private static void Rotate(Transform root, string bone, float x, float y, float z)
        {
            var t = FindDeep(root, bone);
            if (t == null) return;
            t.localRotation = t.localRotation * Quaternion.Euler(x, y, z);
        }

        public static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var found = FindDeep(root.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }

        public static Mesh[] BakeWalk(string modelPath, int phases)
        {
            var prefab = Resources.Load<GameObject>(modelPath);
            if (prefab == null || phases <= 0) return new Mesh[0];

            var go = Object.Instantiate(prefab);
            go.transform.position = new Vector3(0f, -500f, 0f);
            var smr = go.GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr == null || smr.sharedMesh == null)
            {
                Object.Destroy(go);
                return new Mesh[0];
            }

            AnimationClip walk = null;
            foreach (var c in Resources.LoadAll<AnimationClip>(modelPath))
            {
                if (c == null) continue;
                string lower = c.name.ToLower();
                if (lower.Contains("walk") || lower.Contains("run")) { walk = c; break; }
                if (walk == null) walk = c;
            }

            var result = new System.Collections.Generic.List<Mesh>();
            if (walk == null)
            {
                Debug.LogError("[GateRush] walk clip missing on " + modelPath);
                PoseArms(go.transform, 68f, 18f);
                var one = SkinCurrent(go, smr, modelPath + "#0");
                if (one != null) result.Add(one);
            }
            else
            {
                for (int i = 0; i < phases; i++)
                {
                    float t = walk.length * i / phases;
                    walk.SampleAnimation(go, t);
                    var m = SkinCurrent(go, smr, modelPath + "#" + i);
                    if (m != null) result.Add(m);
                }
                Debug.LogError("[GateRush] walk baked: " + modelPath + " clip=" + walk.name +
                    " len=" + walk.length.ToString("F2") + " phases=" + result.Count);
            }

            Object.Destroy(go);
            return result.ToArray();
        }

        private static Mesh SkinCurrent(GameObject go, SkinnedMeshRenderer smr, string name)
        {
            Mesh src = smr.sharedMesh;
            var baked = new Mesh();
            baked.name = "posed-" + name;

            bool ok = false;
            try
            {
                Vector3[] verts = src.vertices;
                BoneWeight[] weights = src.boneWeights;
                Transform[] bones = smr.bones;
                Matrix4x4[] bindposes = src.bindposes;
                Matrix4x4 toLocal = smr.transform.worldToLocalMatrix;

                int n = verts.Length;
                if (weights != null && weights.Length == n && bones != null && bones.Length > 0)
                {
                    var skin = new Matrix4x4[bones.Length];
                    for (int b = 0; b < bones.Length; b++)
                    {
                        skin[b] = toLocal * bones[b].localToWorldMatrix * bindposes[b];
                    }

                    var outVerts = new Vector3[n];
                    for (int i = 0; i < n; i++)
                    {
                        BoneWeight w = weights[i];
                        Vector3 v = verts[i];
                        Vector3 p = skin[w.boneIndex0].MultiplyPoint3x4(v) * w.weight0;
                        if (w.weight1 > 0f) p += skin[w.boneIndex1].MultiplyPoint3x4(v) * w.weight1;
                        if (w.weight2 > 0f) p += skin[w.boneIndex2].MultiplyPoint3x4(v) * w.weight2;
                        if (w.weight3 > 0f) p += skin[w.boneIndex3].MultiplyPoint3x4(v) * w.weight3;
                        outVerts[i] = p;
                    }

                    baked.SetVertices(outVerts);
                    baked.triangles = src.triangles;
                    if (src.colors32 != null && src.colors32.Length == n) baked.colors32 = src.colors32;
                    else if (src.colors != null && src.colors.Length == n) baked.colors = src.colors;
                    if (src.uv != null && src.uv.Length == n) baked.uv = src.uv;
                    ok = true;
                }
                else
                {
                    Debug.LogError("[GateRush] pose bake: no skin data on " + name);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("[GateRush] pose bake failed on " + name + ": " + e.Message);
            }

            if (!ok)
            {
                smr.updateWhenOffscreen = true;
                smr.BakeMesh(baked, true);
                if (src.colors32 != null && src.colors32.Length == baked.vertexCount) baked.colors32 = src.colors32;
                Debug.LogError("[GateRush] pose fallback BakeMesh: " + name + " verts=" + baked.vertexCount);
            }

            baked.RecalculateBounds();
            Bounds b = baked.bounds;
            float h = Mathf.Max(b.size.y, 0.0001f);
            Vector3[] vs = baked.vertices;
            for (int i = 0; i < vs.Length; i++)
            {
                vs[i] = new Vector3(vs[i].x / h, (vs[i].y - b.min.y) / h, vs[i].z / h);
            }
            baked.vertices = vs;
            baked.RecalculateBounds();
            baked.RecalculateNormals();
            return baked;
        }
    }
}
