using UnityEngine;

namespace GateRush.Gameplay
{
    /// <summary>
    /// Poses a rigged character from code, without an Animator and without depending on the
    /// model's bone naming. Every crowd clone goes through <see cref="PoseStance"/> the moment it
    /// is created, so a unit can never be left standing in the bind T-pose even if its clip is
    /// missing or still loading.
    /// </summary>
    public static class PoseBaker
    {
        /// <summary>Lowers the arms from the bind T-pose into a standing stance.</summary>
        public static void PoseArms(Transform root, float down = 68f, float elbow = 18f)
        {
            Transform right = FindBone(root, "RightArm", "mixamorig:RightArm", "Right_Arm", "UpperArm.R", "Arm.R");
            Transform left = FindBone(root, "LeftArm", "mixamorig:LeftArm", "Left_Arm", "UpperArm.L", "Arm.L");
            Transform rightFore = FindBone(root, "RightForeArm", "mixamorig:RightForeArm", "Right_ForeArm", "LowerArm.R", "ForeArm.R");
            Transform leftFore = FindBone(root, "LeftForeArm", "mixamorig:LeftForeArm", "Left_ForeArm", "LowerArm.L", "ForeArm.L");

            Rotate(right, 0f, 0f, -down);
            Rotate(left, 0f, 0f, down);
            Rotate(rightFore, 0f, 0f, -elbow);
            Rotate(leftFore, 0f, 0f, elbow);
        }

        /// <summary>Arms down, a small elbow bend and a relaxed leg stance: the neutral pose the
        /// crowd holds whenever a walk clip is not driving it.</summary>
        public static void PoseStance(Transform root, float down = 64f, float elbow = 22f)
        {
            PoseArms(root, down, elbow);

            Transform right = FindBone(root, "RightUpLeg", "mixamorig:RightUpLeg", "Right_UpLeg", "UpperLeg.R", "Thigh.R", "UpLeg.R");
            Transform left = FindBone(root, "LeftUpLeg", "mixamorig:LeftUpLeg", "Left_UpLeg", "UpperLeg.L", "Thigh.L", "UpLeg.L");
            Transform spine = FindBone(root, "Spine", "mixamorig:Spine", "Spine1");

            Rotate(right, 0f, 0f, 4f);
            Rotate(left, 0f, 0f, -4f);
            Rotate(spine, 3f, 0f, 0f);
        }

        private static void Rotate(Transform bone, float x, float y, float z)
        {
            if (bone == null) return;
            bone.localRotation = bone.localRotation * Quaternion.Euler(x, y, z);
        }

        /// <summary>First bone whose name matches one of the candidates, tolerating the naming
        /// differences between Mixamo, Polyfork and Kenney rigs.</summary>
        public static Transform FindBone(Transform root, params string[] candidates)
        {
            if (root == null || candidates == null) return null;
            for (int i = 0; i < candidates.Length; i++)
            {
                Transform exact = FindDeep(root, candidates[i]);
                if (exact != null) return exact;
            }
            for (int i = 0; i < candidates.Length; i++)
            {
                string want = Normalize(candidates[i]);
                Transform loose = FindNormalized(root, want);
                if (loose != null) return loose;
            }
            return null;
        }

        private static string Normalize(string name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;
            var sb = new System.Text.StringBuilder(name.Length);
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if (c == ':' || c == '_' || c == '.' || c == ' ' || c == '-') continue;
                sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }

        private static Transform FindNormalized(Transform root, string want)
        {
            if (Normalize(root.name) == want) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindNormalized(root.GetChild(i), want);
                if (found != null) return found;
            }
            return null;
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
