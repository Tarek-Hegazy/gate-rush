using UnityEngine;

namespace GateRush.Gameplay
{
    /// <summary>
    /// A rigged hero standing in the world: Polyfork/Mixamo skeleton, a weapon parented to
    /// the right hand bone, and the idle clip playing when the model ships one.
    /// </summary>
    public static class HeroGuard
    {
        public static GameObject Spawn(string modelPath, Transform parent, Vector3 pos, float yaw, float scale, Color weaponGold, Color weaponBlue)
        {
            var prefab = Resources.Load<GameObject>(modelPath);
            if (prefab == null)
            {
                Debug.LogError("[GateRush] hero model missing: " + modelPath);
                return null;
            }

            var go = Object.Instantiate(prefab, parent);
            go.name = "hero-" + modelPath;
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = Vector3.one * scale;

            Transform hand = FindDeep(go.transform, "RightHand");
            if (hand != null)
            {
                var weapon = BuildSpear(weaponGold, weaponBlue);
                weapon.transform.SetParent(hand, false);
                weapon.transform.localPosition = Vector3.zero;
                weapon.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                weapon.transform.localScale = Vector3.one * (0.9f / Mathf.Max(scale, 0.001f));
            }
            else
            {
                Debug.LogError("[GateRush] no RightHand bone on " + modelPath);
            }

            PoseBaker.PoseArms(go.transform, 68f, 18f);
            PlayIdle(go);
            return go;
        }

        private static void PlayIdle(GameObject go)
        {
            var clips = Resources.LoadAll<AnimationClip>("Models/Units");
            AnimationClip idle = null;
            foreach (var c in clips)
            {
                if (c != null && c.name.ToLower().Contains("idle")) { idle = c; break; }
            }
            if (idle == null) return;

            var anim = go.GetComponent<Animation>();
            if (anim == null) anim = go.AddComponent<Animation>();
            anim.AddClip(idle, "idle");
            anim.wrapMode = WrapMode.Loop;
            anim.Play("idle");
        }

        private static GameObject BuildSpear(Color gold, Color blue)
        {
            var root = new GameObject("spear");
            Material goldMat = Mats.Opaque(gold, 0.65f);
            Material blueMat = Mats.Opaque(blue, 0.4f);

            GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shaft.name = "shaft";
            Object.Destroy(shaft.GetComponent<Collider>());
            shaft.transform.SetParent(root.transform, false);
            shaft.transform.localScale = new Vector3(0.07f, 1.15f, 0.07f);
            shaft.GetComponent<MeshRenderer>().sharedMaterial = blueMat;

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.name = "head";
            Object.Destroy(head.GetComponent<Collider>());
            head.transform.SetParent(root.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.22f, 0f);
            head.transform.localScale = new Vector3(0.13f, 0.34f, 0.13f);
            head.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            head.GetComponent<MeshRenderer>().sharedMaterial = goldMat;

            GameObject collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            collar.name = "collar";
            Object.Destroy(collar.GetComponent<Collider>());
            collar.transform.SetParent(root.transform, false);
            collar.transform.localPosition = new Vector3(0f, 1.0f, 0f);
            collar.transform.localScale = new Vector3(0.12f, 0.06f, 0.12f);
            collar.GetComponent<MeshRenderer>().sharedMaterial = goldMat;
            return root;
        }

        private static Transform FindDeep(Transform root, string name)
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
