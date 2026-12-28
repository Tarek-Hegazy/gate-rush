using UnityEngine;

namespace GateRush.Gameplay
{
    /// <summary>Small helpers for posing a rigged character without an Animator.</summary>
    public static class PoseBaker
    {
        /// <summary>Lowers the arms from the bind T-pose into a standing stance.</summary>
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
    }
}
