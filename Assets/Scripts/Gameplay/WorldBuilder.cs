using UnityEngine;
using GateRush.Data;

namespace GateRush.Gameplay
{
    /// <summary>Builds the Egyptian diorama: sky, sand, pyramids, palms, the enemy temple and the cannon rail.</summary>
    public sealed class WorldBuilder : MonoBehaviour
    {
        public Transform BaseAnchor;
        public Transform CannonRig;
        public Transform CannonMuzzle;

        private ThemeConfig _t;

        public void Build(ThemeConfig theme, float baseZ, float laneHalfWidth)
        {
            _t = theme;
            BuildSky(baseZ);
            BuildGround(baseZ, laneHalfWidth);
            BuildLane(baseZ, laneHalfWidth);
            BuildScenery(baseZ, laneHalfWidth);
            BuildTemple(baseZ, laneHalfWidth);
            BuildCannonRig(laneHalfWidth);
            BuildLight();
        }

        private GameObject Prim(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null) mr.sharedMaterial = mat;
            return go;
        }

        private void BuildSky(float baseZ)
        {
            var tex = new Texture2D(2, 128, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < 128; y++)
            {
                float t = y / 127f;
                Color c = Color.Lerp(_t.skyBottom, _t.skyTop, Mathf.Pow(t, 0.85f));
                tex.SetPixel(0, y, c);
                tex.SetPixel(1, y, c);
            }
            tex.Apply();

            Shader skyShader = Shader.Find("Unlit/Texture");
            if (skyShader == null) skyShader = Shader.Find("Sprites/Default");
            var mat = new Material(skyShader);
            mat.mainTexture = tex;
            if (mat.HasProperty("_Color")) mat.color = Color.white;

            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "sky";
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(transform, false);
            quad.transform.localPosition = new Vector3(0f, 18f, baseZ + 72f);
            quad.transform.localScale = new Vector3(170f, 100f, 1f);
            var qmr = quad.GetComponent<MeshRenderer>();
            qmr.sharedMaterial = mat;
            qmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var sun = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sun.name = "sun";
            Destroy(sun.GetComponent<Collider>());
            sun.transform.SetParent(transform, false);
            sun.transform.localPosition = new Vector3(-10f, 26f, baseZ + 64f);
            sun.transform.localScale = Vector3.one * 15f;
            var smr = sun.GetComponent<MeshRenderer>();
            smr.sharedMaterial = Mats.Flat(_t.sunGlow);
            smr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            glow.name = "sunGlow";
            Destroy(glow.GetComponent<Collider>());
            glow.transform.SetParent(transform, false);
            glow.transform.localPosition = new Vector3(-10f, 26f, baseZ + 66f);
            glow.transform.localScale = Vector3.one * 26f;
            var gmr = glow.GetComponent<MeshRenderer>();
            gmr.sharedMaterial = Mats.Clear(new Color(_t.sunGlow.r, _t.sunGlow.g, _t.sunGlow.b, 0.22f));
            gmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        private void BuildGround(float baseZ, float laneHalfWidth)
        {
            Prim(PrimitiveType.Cube, "sand", new Vector3(0f, -0.4f, baseZ * 0.5f + 10f), new Vector3(140f, 0.8f, 200f), Mats.Opaque(_t.sand, 0.05f), transform);
            Prim(PrimitiveType.Cube, "duneL", new Vector3(-laneHalfWidth - 10f, 0.9f, baseZ * 0.45f), new Vector3(16f, 3.2f, 50f), Mats.Opaque(_t.sandDark, 0.05f), transform);
            Prim(PrimitiveType.Cube, "duneR", new Vector3(laneHalfWidth + 10f, 0.9f, baseZ * 0.45f), new Vector3(16f, 3.2f, 50f), Mats.Opaque(_t.sandDark, 0.05f), transform);
        }

        private void BuildLane(float baseZ, float laneHalfWidth)
        {
            Prim(PrimitiveType.Cube, "lane", new Vector3(0f, 0f, baseZ * 0.5f + 1f), new Vector3(laneHalfWidth * 2f + 0.6f, 0.12f, baseZ + 6f), Mats.Opaque(_t.laneStone, 0.08f), transform);
            Prim(PrimitiveType.Cube, "edgeL", new Vector3(-laneHalfWidth - 0.45f, 0.14f, baseZ * 0.5f + 1f), new Vector3(0.4f, 0.34f, baseZ + 6f), Mats.Opaque(_t.laneStoneDark, 0.1f), transform);
            Prim(PrimitiveType.Cube, "edgeR", new Vector3(laneHalfWidth + 0.45f, 0.14f, baseZ * 0.5f + 1f), new Vector3(0.4f, 0.34f, baseZ + 6f), Mats.Opaque(_t.laneStoneDark, 0.1f), transform);

            Material goldMat = Mats.Opaque(_t.gold, 0.6f);
            for (int i = 0; i < 9; i++)
            {
                float z = 4f + i * (baseZ - 2f) / 9f;
                Prim(PrimitiveType.Cube, "tile", new Vector3(0f, 0.07f, z), new Vector3(laneHalfWidth * 2f + 0.2f, 0.03f, 0.1f), goldMat, transform);
            }
        }

        private void BuildScenery(float baseZ, float laneHalfWidth)
        {
            Material stone = Mats.Opaque(_t.sandDark, 0.04f);
            CreatePyramid(new Vector3(-laneHalfWidth - 12f, 0f, baseZ + 6f), 20f, 15f, stone);
            CreatePyramid(new Vector3(laneHalfWidth + 13f, 0f, baseZ + 10f), 16f, 13f, stone);
            CreatePyramid(new Vector3(laneHalfWidth + 4f, 0f, baseZ + 30f), 24f, 18f, stone);
            CreatePyramid(new Vector3(-laneHalfWidth - 30f, 0f, baseZ + 34f), 26f, 20f, stone);

            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                Vector3 at = new Vector3(side * (laneHalfWidth + 2.4f), 0f, 6f + i * 6.5f);
                if (!PlaceProp(i % 2 == 0 ? "DeadTree_1" : "DeadTree_2", at, 3.2f))
                {
                    CreatePalm(at);
                }
            }

            // CC0 props (Quaternius Stylized Nature) dress the dunes and the temple approach.
            PlaceProp("Rock_Big_1", new Vector3(-laneHalfWidth - 6.5f, 0f, 9f), 2.4f);
            PlaceProp("Rock_Medium_1", new Vector3(laneHalfWidth + 6.2f, 0f, 13f), 2.0f);
            PlaceProp("Bush_Large", new Vector3(-laneHalfWidth - 4.6f, 0f, 15.5f), 1.6f);
            PlaceProp("Bush_Large", new Vector3(laneHalfWidth + 4.4f, 0f, 7.5f), 1.5f);
            PlaceProp("Fern_1", new Vector3(-laneHalfWidth - 2.2f, 0f, 3.2f), 1.2f);
            PlaceProp("Grass_Common_Tall", new Vector3(laneHalfWidth + 2.2f, 0f, 4.4f), 1.1f);
            PlaceProp("Rock_Big_1", new Vector3(-laneHalfWidth - 11f, 0f, baseZ + 8f), 3.2f);
            PlaceProp("Rock_Medium_1", new Vector3(laneHalfWidth + 11f, 0f, baseZ + 6f), 2.6f);

            for (int i = 0; i < 3; i++)
            {
                float z = 4.5f + i * 3.2f;
                CreateSoldier(new Vector3(-laneHalfWidth - 1.05f, 0f, z), true);
                CreateSoldier(new Vector3(laneHalfWidth + 1.05f, 0f, z), true);
            }

            // Banner poles flanking the lane add the blue/gold colour the mockup leans on.
            Material pole = Mats.Opaque(_t.goldDark, 0.4f);
            Material clothBlue = Mats.Opaque(_t.royalBlue, 0.2f);
            Material clothGold = Mats.Opaque(_t.gold, 0.25f);
            for (int i = 0; i < 3; i++)
            {
                float z = 5.5f + i * 4.4f;
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 at = new Vector3(side * (laneHalfWidth + 2.1f), 0f, z);
                    Prim(PrimitiveType.Cylinder, "pole", at + new Vector3(0f, 2.1f, 0f), new Vector3(0.16f, 2.1f, 0.16f), pole, transform);
                    Prim(PrimitiveType.Cube, "flag", at + new Vector3(side * 0.55f, 3.5f, 0f), new Vector3(1.1f, 1.5f, 0.08f), (i % 2 == 0) ? clothBlue : clothGold, transform);
                }
            }

            Material obelisk = Mats.Opaque(_t.sandDark, 0.3f);
            Prim(PrimitiveType.Cube, "obeliskL", new Vector3(-laneHalfWidth - 1.6f, 2.2f, 2.4f), new Vector3(0.7f, 4.4f, 0.7f), obelisk, transform);
            Prim(PrimitiveType.Cube, "obeliskR", new Vector3(laneHalfWidth + 1.6f, 2.2f, 2.4f), new Vector3(0.7f, 4.4f, 0.7f), obelisk, transform);
        }

        /// <summary>Instantiates a CC0 model from Resources; returns false when the model is missing.</summary>
        private bool PlaceProp(string resourceName, Vector3 pos, float scale)
        {
            GameObject prefab = Resources.Load<GameObject>("Nature/" + resourceName);
            if (prefab == null) return false;

            GameObject go = Instantiate(prefab, transform);
            go.name = "prop_" + resourceName;
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one * scale;
            go.transform.localRotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);

            // Keep the palette ours: every renderer takes a theme colour instead of the pack's textures.
            Material bark = Mats.Opaque(_t.sandDark, 0.1f);
            Material leaf = Mats.Opaque(_t.gateGood, 0.12f);
            Material stone = Mats.Opaque(_t.laneStoneDark, 0.08f);
            Material chosen = resourceName.StartsWith("Rock") ? stone
                : (resourceName.StartsWith("Bush") || resourceName.StartsWith("Fern") || resourceName.StartsWith("Grass")) ? leaf
                : bark;
            foreach (var mr in go.GetComponentsInChildren<MeshRenderer>())
            {
                mr.sharedMaterial = chosen;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            return true;
        }

        private void CreateSoldier(Vector3 pos, bool player)
        {
            Color body = player ? _t.playerBody : _t.enemyBody;
            Color dark = player ? _t.playerDark : _t.enemyDark;
            Material cloth = Mats.Opaque(body, 0.22f);
            Material trim = Mats.Opaque(_t.gold, 0.35f);

            Prim(PrimitiveType.Capsule, "soldier", pos + new Vector3(0f, 0.95f, 0f), new Vector3(0.78f, 0.62f, 0.78f), cloth, transform);
            Prim(PrimitiveType.Sphere, "head", pos + new Vector3(0f, 1.62f, 0f), Vector3.one * 0.5f, trim, transform);
            Prim(PrimitiveType.Cylinder, "shield", pos + new Vector3(player ? -0.42f : 0.42f, 0.85f, 0.3f), new Vector3(0.42f, 0.06f, 0.42f), Mats.Opaque(_t.royalBlue, 0.3f), transform)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Prim(PrimitiveType.Cube, "belt", pos + new Vector3(0f, 0.72f, 0f), new Vector3(0.84f, 0.1f, 0.84f), Mats.Opaque(dark, 0.3f), transform);
        }

        private void CreatePyramid(Vector3 pos, float width, float height, Material mat)
        {
            var mesh = new Mesh();
            float h = width * 0.5f;
            Vector3[] v =
            {
                new Vector3(-h, 0f, -h), new Vector3(h, 0f, -h), new Vector3(h, 0f, h), new Vector3(-h, 0f, h),
                new Vector3(0f, height, 0f)
            };
            int[] tris = { 0, 4, 1, 1, 4, 2, 2, 4, 3, 3, 4, 0, 0, 1, 2, 0, 2, 3 };
            mesh.vertices = v;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            var go = new GameObject("pyramid");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = pos;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private void CreatePalm(Vector3 pos)
        {
            Material trunk = Mats.Opaque(new Color(0.45f, 0.31f, 0.18f), 0.05f);
            Material leaf = Mats.Opaque(new Color(0.24f, 0.52f, 0.24f), 0.05f);
            Prim(PrimitiveType.Cylinder, "trunk", pos + new Vector3(0f, 2.2f, 0f), new Vector3(0.28f, 2.2f, 0.28f), trunk, transform);
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f;
                GameObject l = Prim(PrimitiveType.Cube, "leaf", pos + new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * 1.1f, 4.4f, Mathf.Sin(a * Mathf.Deg2Rad) * 1.1f), new Vector3(2.6f, 0.1f, 0.7f), leaf, transform);
                l.transform.localRotation = Quaternion.Euler(0f, a, -12f);
            }
        }

        private void BuildTemple(float baseZ, float laneHalfWidth)
        {
            Material wall = Mats.Opaque(_t.sandDark, 0.05f);
            Material goldMat = Mats.Opaque(_t.gold, 0.55f);
            Material blue = Mats.Opaque(_t.deepBlue, 0.35f);

            var root = new GameObject("temple").transform;
            root.SetParent(transform, false);
            root.localPosition = new Vector3(0f, 0f, baseZ + 1.2f);
            BaseAnchor = root;

            Prim(PrimitiveType.Cube, "body", new Vector3(0f, 3.2f, 0f), new Vector3(11f, 6.4f, 5f), wall, root);
            Prim(PrimitiveType.Cube, "cornice", new Vector3(0f, 6.7f, 0f), new Vector3(11.8f, 0.7f, 5.4f), goldMat, root);
            Prim(PrimitiveType.Cube, "door", new Vector3(0f, 1.9f, -2.55f), new Vector3(3f, 3.8f, 0.3f), blue, root);
            Prim(PrimitiveType.Cube, "doorGold", new Vector3(0f, 3.95f, -2.7f), new Vector3(3.4f, 0.35f, 0.35f), goldMat, root);

            for (int i = 0; i < 4; i++)
            {
                float x = (i % 2 == 0 ? -1f : 1f) * (i < 2 ? 3.1f : 4.6f);
                Prim(PrimitiveType.Cylinder, "col", new Vector3(x, 2.4f, -2.4f), new Vector3(0.45f, 2.4f, 0.45f), goldMat, root);
            }

            for (int i = 0; i < 2; i++)
            {
                float x = (i == 0 ? -1f : 1f) * (laneHalfWidth + 1.2f);
                Prim(PrimitiveType.Capsule, "statue", new Vector3(x, 1.6f, -2.2f), new Vector3(1.1f, 1.6f, 1.1f), goldMat, root);
            }
        }

        private void BuildCannonRig(float laneHalfWidth)
        {
            Material goldMat = Mats.Opaque(_t.gold, 0.6f);
            Material blue = Mats.Opaque(_t.deepBlue, 0.35f);
            Material steel = Mats.Opaque(new Color(0.35f, 0.38f, 0.42f), 0.5f);

            Prim(PrimitiveType.Cube, "rail", new Vector3(0f, 0.1f, 1.9f), new Vector3(laneHalfWidth * 2f + 1.4f, 0.2f, 0.9f), blue, transform);
            Prim(PrimitiveType.Cube, "railTop", new Vector3(0f, 0.22f, 1.9f), new Vector3(laneHalfWidth * 2f + 0.2f, 0.06f, 0.5f), goldMat, transform);
            Prim(PrimitiveType.Cube, "railCapL", new Vector3(-laneHalfWidth - 0.7f, 0.32f, 1.9f), new Vector3(0.5f, 0.7f, 0.9f), goldMat, transform);
            Prim(PrimitiveType.Cube, "railCapR", new Vector3(laneHalfWidth + 0.7f, 0.32f, 1.9f), new Vector3(0.5f, 0.7f, 0.9f), goldMat, transform);

            var rig = new GameObject("cannon").transform;
            rig.SetParent(transform, false);
            rig.localPosition = new Vector3(0f, 0f, 1.9f);
            CannonRig = rig;

            Prim(PrimitiveType.Cube, "base", new Vector3(0f, 0.42f, 0f), new Vector3(1.9f, 0.55f, 1.5f), blue, rig);
            Prim(PrimitiveType.Cylinder, "turret", new Vector3(0f, 0.95f, 0f), new Vector3(1.0f, 0.35f, 1.0f), goldMat, rig);

            GameObject barrel = Prim(PrimitiveType.Cylinder, "barrel", new Vector3(0f, 1.0f, 0.55f), new Vector3(0.62f, 0.75f, 0.62f), steel, rig);
            barrel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            GameObject muzzleRing = Prim(PrimitiveType.Cylinder, "muzzleRing", new Vector3(0f, 1.0f, 1.3f), new Vector3(0.74f, 0.12f, 0.74f), goldMat, rig);
            muzzleRing.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            var muzzle = new GameObject("muzzle").transform;
            muzzle.SetParent(rig, false);
            muzzle.localPosition = new Vector3(0f, 1.0f, 1.5f);
            CannonMuzzle = muzzle;

            for (int i = 0; i < 2; i++)
            {
                float x = (i == 0 ? -1f : 1f) * 0.95f;
                GameObject w = Prim(PrimitiveType.Cylinder, "wheel", new Vector3(x, 0.45f, 0f), new Vector3(0.85f, 0.16f, 0.85f), goldMat, rig);
                w.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
        }

        private void BuildLight()
        {
            var lightGo = new GameObject("sunLight");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localRotation = Quaternion.Euler(48f, -32f, 0f);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.86f);
            light.intensity = 1.15f;
            light.shadows = LightShadows.Soft;

            var fillGo = new GameObject("fillLight");
            fillGo.transform.SetParent(transform, false);
            fillGo.transform.localRotation = Quaternion.Euler(20f, 160f, 0f);
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.72f, 0.82f, 1f);
            fill.intensity = 0.45f;
            fill.shadows = LightShadows.None;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.72f, 0.75f, 0.8f);
            RenderSettings.fog = false;
        }
    }
}
