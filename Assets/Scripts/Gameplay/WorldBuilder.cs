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
                if (PropLibrary.Spawn(i % 2 == 0 ? "column" : "column-damaged", transform, at, 1.5f, i * 35f) == null)
                {
                    CreatePalm(at);
                }
            }

            // CC0 Kenney models dress the approach: columns, a statue, banners and the enemy city.
            PropLibrary.Spawn("column", transform, new Vector3(-laneHalfWidth - 3.2f, 0f, 12f), 1.6f, 0f);
            PropLibrary.Spawn("column", transform, new Vector3(laneHalfWidth + 3.2f, 0f, 12f), 1.6f, 0f);
            PropLibrary.Spawn("column-damaged", transform, new Vector3(-laneHalfWidth - 4.4f, 0f, 6.5f), 1.4f, 25f);
            PropLibrary.Spawn("statue", transform, new Vector3(laneHalfWidth + 4.6f, 0f, 7.5f), 1.5f, -20f);
            PropLibrary.Spawn("banner", transform, new Vector3(-laneHalfWidth - 2.4f, 0f, 4.6f), 1.5f, 0f);
            PropLibrary.Spawn("banner", transform, new Vector3(laneHalfWidth + 2.4f, 0f, 4.6f), 1.5f, 0f);
            PropLibrary.Spawn("bricks", transform, new Vector3(-laneHalfWidth - 6.2f, 0f, 16f), 1.2f, 40f);

            // The enemy city sits behind the temple: the thing the army is marching to break.
            PropLibrary.Spawn("building-small-a", transform, new Vector3(-7.5f, 0f, baseZ + 12f), 2.2f, 18f);
            PropLibrary.Spawn("building-small-b", transform, new Vector3(7.8f, 0f, baseZ + 14f), 2.4f, -22f);
            PropLibrary.Spawn("building-small-a", transform, new Vector3(-1.5f, 0f, baseZ + 22f), 2.8f, 8f);
            PropLibrary.Spawn("grass-trees", transform, new Vector3(laneHalfWidth + 9.5f, 0f, baseZ + 6f), 1.6f, 0f);
            PropLibrary.Spawn("grass-trees", transform, new Vector3(-laneHalfWidth - 10f, 0f, baseZ + 4f), 1.5f, 0f);

            // A few characters from the retro pack stand guard at the cannon, facing up the lane.
            PropLibrary.Spawn("Characters/character-large", transform, new Vector3(-laneHalfWidth - 1.9f, 0f, 3.4f), 0.9f, 20f);
            PropLibrary.Spawn("Characters/character-feminine", transform, new Vector3(laneHalfWidth + 1.9f, 0f, 3.6f), 0.9f, -20f);
            PropLibrary.Spawn("Characters/character-medium", transform, new Vector3(laneHalfWidth + 2.6f, 0f, 5.4f), 0.9f, -35f);

            Material obelisk = Mats.Opaque(_t.sandDark, 0.3f);
            Prim(PrimitiveType.Cube, "obeliskL", new Vector3(-laneHalfWidth - 1.6f, 2.2f, 2.4f), new Vector3(0.7f, 4.4f, 0.7f), obelisk, transform);
            Prim(PrimitiveType.Cube, "obeliskR", new Vector3(laneHalfWidth + 1.6f, 2.2f, 2.4f), new Vector3(0.7f, 4.4f, 0.7f), obelisk, transform);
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
            Material goldMat = Mats.Opaque(_t.gold, 0.62f);
            Material goldLight = Mats.Opaque(_t.goldLight, 0.7f);
            Material lapis = Mats.Opaque(_t.deepBlue, 0.4f);
            Material lapisLight = Mats.Opaque(_t.royalBlue, 0.35f);
            Material sandstone = Mats.Opaque(_t.sandDark, 0.1f);

            Prim(PrimitiveType.Cube, "rail", new Vector3(0f, 0.1f, 1.9f), new Vector3(laneHalfWidth * 2f + 1.4f, 0.2f, 0.9f), lapis, transform);
            Prim(PrimitiveType.Cube, "railTop", new Vector3(0f, 0.22f, 1.9f), new Vector3(laneHalfWidth * 2f + 0.2f, 0.06f, 0.5f), goldMat, transform);
            for (int i = -3; i <= 3; i++)
            {
                float sx = i * (laneHalfWidth / 3.2f);
                Prim(PrimitiveType.Cube, "sleeper", new Vector3(sx, 0.16f, 1.9f), new Vector3(0.22f, 0.09f, 0.86f), sandstone, transform);
            }
            Prim(PrimitiveType.Cube, "railCapL", new Vector3(-laneHalfWidth - 0.7f, 0.42f, 1.9f), new Vector3(0.5f, 0.9f, 0.9f), goldMat, transform);
            Prim(PrimitiveType.Cube, "railCapR", new Vector3(laneHalfWidth + 0.7f, 0.42f, 1.9f), new Vector3(0.5f, 0.9f, 0.9f), goldMat, transform);
            Prim(PrimitiveType.Cube, "railCapTipL", new Vector3(-laneHalfWidth - 0.7f, 0.95f, 1.9f), new Vector3(0.26f, 0.26f, 0.26f), lapisLight, transform).transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
            Prim(PrimitiveType.Cube, "railCapTipR", new Vector3(laneHalfWidth + 0.7f, 0.95f, 1.9f), new Vector3(0.26f, 0.26f, 0.26f), lapisLight, transform).transform.localRotation = Quaternion.Euler(45f, 0f, 45f);

            var rig = new GameObject("cannon").transform;
            rig.SetParent(transform, false);
            rig.localPosition = new Vector3(0f, 0f, 1.9f);
            CannonRig = rig;

            Prim(PrimitiveType.Cube, "plinth", new Vector3(0f, 0.28f, 0f), new Vector3(2.1f, 0.16f, 1.55f), sandstone, rig);
            Prim(PrimitiveType.Cube, "chassis", new Vector3(0f, 0.52f, 0f), new Vector3(1.95f, 0.36f, 1.4f), lapis, rig);
            Prim(PrimitiveType.Cube, "trimL", new Vector3(-0.99f, 0.52f, 0f), new Vector3(0.05f, 0.4f, 1.44f), goldMat, rig);
            Prim(PrimitiveType.Cube, "trimR", new Vector3(0.99f, 0.52f, 0f), new Vector3(0.05f, 0.4f, 1.44f), goldMat, rig);
            Prim(PrimitiveType.Cube, "trimF", new Vector3(0f, 0.52f, -0.71f), new Vector3(1.98f, 0.4f, 0.05f), goldMat, rig);
            Prim(PrimitiveType.Cube, "trimB", new Vector3(0f, 0.52f, 0.71f), new Vector3(1.98f, 0.4f, 0.05f), goldMat, rig);

            Prim(PrimitiveType.Cube, "ankhStem", new Vector3(0f, 0.5f, -0.75f), new Vector3(0.07f, 0.3f, 0.03f), goldLight, rig);
            Prim(PrimitiveType.Cube, "ankhBar", new Vector3(0f, 0.58f, -0.75f), new Vector3(0.26f, 0.06f, 0.03f), goldLight, rig);
            Prim(PrimitiveType.Sphere, "ankhLoop", new Vector3(0f, 0.7f, -0.75f), new Vector3(0.13f, 0.13f, 0.03f), goldLight, rig);

            Prim(PrimitiveType.Cylinder, "drum", new Vector3(0f, 0.82f, 0f), new Vector3(0.92f, 0.16f, 0.92f), goldMat, rig);
            Prim(PrimitiveType.Cylinder, "drumBand", new Vector3(0f, 0.98f, 0f), new Vector3(0.78f, 0.08f, 0.78f), lapisLight, rig);
            Prim(PrimitiveType.Cylinder, "drumTop", new Vector3(0f, 1.06f, 0f), new Vector3(0.7f, 0.06f, 0.7f), goldLight, rig);

            float[] segR = { 0.40f, 0.34f, 0.29f };
            float[] segZ = { -0.55f, -1.08f, -1.55f };
            float[] segLen = { 0.34f, 0.32f, 0.3f };
            for (int i = 0; i < 3; i++)
            {
                GameObject seg = Prim(PrimitiveType.Cylinder, "barrel" + i, new Vector3(0f, 1.16f, segZ[i]), new Vector3(segR[i] * 2f, segLen[i], segR[i] * 2f), i == 1 ? lapisLight : goldMat, rig);
                seg.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                GameObject ring = Prim(PrimitiveType.Cylinder, "barrelRing" + i, new Vector3(0f, 1.16f, segZ[i] + segLen[i] + 0.03f), new Vector3((segR[i] + 0.06f) * 2f, 0.05f, (segR[i] + 0.06f) * 2f), goldLight, rig);
                ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }

            GameObject mz = Prim(PrimitiveType.Cylinder, "muzzle", new Vector3(0f, 1.16f, -1.86f), new Vector3(0.84f, 0.09f, 0.84f), goldLight, rig);
            mz.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            GameObject bore = Prim(PrimitiveType.Cylinder, "muzzleBore", new Vector3(0f, 1.16f, -1.9f), new Vector3(0.52f, 0.06f, 0.52f), lapis, rig);
            bore.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(Mathf.Cos(a) * 0.44f, 1.16f + Mathf.Sin(a) * 0.44f, -1.9f);
                GameObject petal = Prim(PrimitiveType.Cube, "petal", pos, new Vector3(0.13f, 0.24f, 0.09f), goldMat, rig);
                petal.transform.localRotation = Quaternion.Euler(0f, 0f, -i * 45f);
            }

            Prim(PrimitiveType.Cube, "obelisk", new Vector3(0f, 1.55f, 0.52f), new Vector3(0.18f, 1.0f, 0.18f), sandstone, rig);
            Prim(PrimitiveType.Cube, "obeliskTip", new Vector3(0f, 2.11f, 0.52f), new Vector3(0.16f, 0.16f, 0.16f), goldLight, rig).transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
            Prim(PrimitiveType.Cube, "obeliskBand", new Vector3(0f, 1.72f, 0.52f), new Vector3(0.21f, 0.05f, 0.21f), lapisLight, rig);

            var muzzle = new GameObject("muzzle").transform;
            muzzle.SetParent(rig, false);
            muzzle.localPosition = new Vector3(0f, 1.16f, -2.0f);
            CannonMuzzle = muzzle;

            for (int i = 0; i < 2; i++)
            {
                float x = (i == 0 ? -1f : 1f) * 1.02f;
                GameObject w = Prim(PrimitiveType.Cylinder, "wheel", new Vector3(x, 0.5f, 0f), new Vector3(1.0f, 0.14f, 1.0f), goldMat, rig);
                w.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                GameObject hub = Prim(PrimitiveType.Cylinder, "hub", new Vector3(x, 0.5f, 0f), new Vector3(0.34f, 0.18f, 0.34f), lapisLight, rig);
                hub.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                for (int k = 0; k < 6; k++)
                {
                    GameObject spoke = Prim(PrimitiveType.Cube, "spoke", new Vector3(x, 0.5f, 0f), new Vector3(0.1f, 0.86f, 0.1f), goldLight, rig);
                    spoke.transform.localRotation = Quaternion.Euler(0f, 0f, k * 30f);
                }
            }
        }

        private void BuildLight()
        {
            var lightGo = new GameObject("sunLight");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localRotation = Quaternion.Euler(48f, -32f, 0f);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.93f, 0.78f);
            light.intensity = 1.4f;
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
            RenderSettings.ambientLight = new Color(0.66f, 0.62f, 0.62f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.011f;
            RenderSettings.fogColor = new Color(_t.sand.r, _t.sand.g, _t.sand.b, 1f);
        }
    }
}
