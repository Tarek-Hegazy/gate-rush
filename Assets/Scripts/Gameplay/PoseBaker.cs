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

        /// <summary>Bakes the current pose of the first SkinnedMeshRenderer into a static mesh.</summary>
        public static Mesh Bake(string modelPath, float down, float elbow, out Vector3 size)
        {
            size = Vector3.one;
            var prefab = Resources.Load<GameObject>(modelPath);
            if (prefab == null) return null;

            var go = Object.Instantiate(prefab);
            go.transform.position = new Vector3(0f, -500f, 0f);
            PoseArms(go.transform, down, elbow);

            var smr = go.GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr == null)
            {
                Object.Destroy(go);
                return null;
            }

            smr.updateWhenOffscreen = true;
            var baked = new Mesh();
            smr.BakeMesh(baked, true);
            baked.name = "posed-" + modelPath;

            // Normalise: 1 unit tall with the feet on y = 0, so every model of any source
            // size stands the same height in the lane and the crowd scale stays meaningful.
            // BakeMesh drops the vertex colour channel; Polyfork models carry their whole
            // palette in COLOR_0, so put it back or the crowd renders as bare skin.
            var src = smr.sharedMesh;
            if (src != null && src.colors32 != null && src.colors32.Length == baked.vertexCount)
            {
                baked.colors32 = src.colors32;
                Debug.LogError("[GateRush] pose baked with colors32: " + modelPath + " (" + baked.vertexCount + " verts)");
            }
            else if (src != null && src.colors != null && src.colors.Length == baked.vertexCount)
            {
                baked.colors = src.colors;
                Debug.LogError("[GateRush] pose baked with vertex colours: " + modelPath + " (" + baked.vertexCount + " verts)");
            }
            else
            {
                Debug.LogError("[GateRush] pose baked WITHOUT colours: " + modelPath +
                    " baked=" + baked.vertexCount + " srcColors=" + (src != null && src.colors != null ? src.colors.Length : 0));
            }

            baked.RecalculateBounds();
            Bounds b = baked.bounds;
            float h = Mathf.Max(b.size.y, 0.0001f);
            Vector3[] verts = baked.vertices;
            for (int i = 0; i < verts.Length; i++)
            {
                verts[i] = new Vector3(verts[i].x / h, (verts[i].y - b.min.y) / h, verts[i].z / h);
            }
            baked.vertices = verts;
            baked.RecalculateBounds();
            baked.RecalculateNormals();
            size = Vector3.one;

            Object.Destroy(go);
            return baked;
        }
    }
}
