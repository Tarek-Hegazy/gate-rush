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
            var tex = new Texture2D(2, 256, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < 256; y++)
            {
                float t = y / 255f;
                Color c = t < 0.16f
                    ? Color.Lerp(_t.sand * 1.02f, _t.skyBottom, Mathf.Pow(t / 0.16f, 0.6f))
                    : Color.Lerp(_t.skyBottom, _t.skyTop, Mathf.Pow((t - 0.16f) / 0.84f, 0.9f));
                tex.SetPixel(0, y, c);
                tex.SetPixel(1, y, c);
            }
            tex.Apply();
            var mat = Mats.Flat(Color.white);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            mat.mainTexture = tex;

            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "sky";
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(transform, false);
            quad.transform.localPosition = new Vector3(0f, 18f, baseZ + 72f);
            quad.transform.localScale = new Vector3(190f, 110f, 1f);
            var qmr = quad.GetComponent<MeshRenderer>();
            qmr.sharedMaterial = mat;
            qmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            Texture2D glowTex = RadialGlow(256, 2.1f);
            Material glowMat = new Material(Shader.Find("Sprites/Default"));
            glowMat.mainTexture = glowTex;
            glowMat.color = new Color(_t.sunGlow.r, _t.sunGlow.g, _t.sunGlow.b, 0.85f);

            for (int i = 0; i < 2; i++)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Quad);
                g.name = i == 0 ? "sunHalo" : "sunCore";
                Destroy(g.GetComponent<Collider>());
                g.transform.SetParent(transform, false);
                g.transform.localPosition = new Vector3(-11f, 25f, baseZ + (i == 0 ? 66f : 65.5f));
                g.transform.localScale = Vector3.one * (i == 0 ? 46f : 20f);
                var mr = g.GetComponent<MeshRenderer>();
                mr.sharedMaterial = i == 0 ? glowMat : new Material(glowMat) { color = new Color(1f, 0.98f, 0.9f, 1f) };
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }

        /// <summary>Radial falloff texture for the sun glow.</summary>
        public static Texture2D RadialGlow(int size, float power)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                    float a = Mathf.Pow(Mathf.Clamp01(1f - d), power);
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            t.Apply();
            return t;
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
                PropLibrary.Spawn(i % 2 == 0 ? "column" : "column-damaged", transform, at, 1.5f, i * 35f);
            }

            // Palms sit in the background only: crowns that hang over the lane used to read as
            // green patches stuck on the gate panels.
            CreatePalm(new Vector3(-laneHalfWidth - 6.5f, 0f, baseZ + 4f));
            CreatePalm(new Vector3(laneHalfWidth + 7.5f, 0f, baseZ + 7f));
            CreatePalm(new Vector3(-laneHalfWidth - 10f, 0f, baseZ + 12f));
            CreatePalm(new Vector3(laneHalfWidth + 11f, 0f, baseZ + 15f));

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



            // Polyfork heroes: rigged humanoids with a spear parented to the right hand bone.
            // Polyfork mummies stand guard on the approach: proof the swap pipeline works.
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

        private void BuildTemple(float baseZ, float laneHalfWidth)
        {
            Material wall = Mats.Opaque(_t.sandDark, 0.06f);
            Material wallLight = Mats.Opaque(_t.sand, 0.08f);
            Material goldMat = Mats.Opaque(_t.gold, 0.55f);
            Material goldLight = Mats.Opaque(_t.goldLight, 0.6f);
            Material blue = Mats.Opaque(_t.deepBlue, 0.35f);
            Material blueLight = Mats.Opaque(_t.royalBlue, 0.3f);

            var root = new GameObject("temple").transform;
            root.SetParent(transform, false);
            root.localPosition = new Vector3(0f, 0f, baseZ + 1.2f);
            BaseAnchor = root;

            // --- two battered pylon towers ---
            for (int side = -1; side <= 1; side += 2)
            {
                float tx = side * 3.9f;
                float w = 4.2f;
                for (int s = 0; s < 4; s++)
                {
                    float y = 0.95f + s * 1.9f;
                    Prim(PrimitiveType.Cube, "pylon", new Vector3(tx, y, 0f), new Vector3(w, 1.9f, 4.2f), s % 2 == 0 ? wall : wallLight, root);
                    w -= 0.16f;
                }

                // cavetto cornice: a wider cap and a rolled edge
                Prim(PrimitiveType.Cube, "corniceCap", new Vector3(tx, 7.75f, 0f), new Vector3(3.9f, 0.45f, 4.5f), goldMat, root);
                GameObject roll = Prim(PrimitiveType.Cylinder, "corniceRoll", new Vector3(tx, 8.05f, 0f), new Vector3(0.7f, 2.2f, 0.7f), goldLight, root);
                roll.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

                // painted hieroglyph band on the tower face
                Prim(PrimitiveType.Cube, "glyphBand", new Vector3(tx, 3.4f, -2.16f), new Vector3(3.2f, 1.5f, 0.08f), blue, root);
                Prim(PrimitiveType.Cube, "glyphTop", new Vector3(tx, 4.22f, -2.2f), new Vector3(3.35f, 0.12f, 0.1f), goldLight, root);
                Prim(PrimitiveType.Cube, "glyphBot", new Vector3(tx, 2.58f, -2.2f), new Vector3(3.35f, 0.12f, 0.1f), goldLight, root);
                for (int g = 0; g < 5; g++)
                {
                    float gx = tx - 1.2f + g * 0.6f;
                    Prim(PrimitiveType.Cube, "glyph", new Vector3(gx, 3.4f, -2.21f), new Vector3(0.22f, 0.75f, 0.05f), goldMat, root);
                }

                // flagpole with a pennant
                Prim(PrimitiveType.Cylinder, "flagpole", new Vector3(tx - side * 1.5f, 5.6f, -2.5f), new Vector3(0.11f, 5.6f, 0.11f), goldMat, root);
                Prim(PrimitiveType.Cube, "pennant", new Vector3(tx - side * 1.5f + side * 0.42f, 10.5f, -2.5f), new Vector3(0.8f, 0.5f, 0.05f), blueLight, root);
            }

            // --- gateway between the towers ---
            Prim(PrimitiveType.Cube, "doorRecess", new Vector3(0f, 2.3f, -2.3f), new Vector3(3.4f, 4.8f, 0.4f), blue, root);
            // dark interior behind the leaves so the gateway reads as an opening, not a flat panel
            Prim(PrimitiveType.Cube, "doorInner", new Vector3(0f, 2.2f, -2.56f), new Vector3(2.9f, 4.5f, 0.1f), Mats.Opaque(new Color(0.04f, 0.05f, 0.12f), 0.15f), root);
            Prim(PrimitiveType.Cube, "doorStep1", new Vector3(0f, 0.12f, -2.9f), new Vector3(3.6f, 0.24f, 0.9f), wallLight, root);
            Prim(PrimitiveType.Cube, "doorStep2", new Vector3(0f, 0.36f, -2.62f), new Vector3(3.3f, 0.24f, 0.6f), wall, root);

            // --- two gold-studded door leaves, ajar so the dark interior shows between them ---
            for (int side = -1; side <= 1; side += 2)
            {
                float leafX = side * 0.8f;
                GameObject leaf = Prim(PrimitiveType.Cube, "doorLeaf", new Vector3(leafX, 2.25f, -2.62f), new Vector3(1.26f, 4.35f, 0.12f), blueLight, root);
                leaf.transform.localRotation = Quaternion.Euler(0f, side * -9f, 0f);
                GameObject leafTrim = Prim(PrimitiveType.Cube, "doorLeafTrim", new Vector3(leafX, 4.32f, -2.66f), new Vector3(1.3f, 0.16f, 0.08f), goldLight, root);
                leafTrim.transform.localRotation = Quaternion.Euler(0f, side * -9f, 0f);
                GameObject leafBase = Prim(PrimitiveType.Cube, "doorLeafBase", new Vector3(leafX, 0.28f, -2.66f), new Vector3(1.3f, 0.22f, 0.08f), goldLight, root);
                leafBase.transform.localRotation = Quaternion.Euler(0f, side * -9f, 0f);
                for (int row = 0; row < 4; row++)
                {
                    for (int col = -1; col <= 1; col += 2)
                    {
                        Prim(PrimitiveType.Cube, "doorStud", new Vector3(leafX + col * 0.32f, 0.9f + row * 0.9f, -2.69f), new Vector3(0.12f, 0.12f, 0.06f), goldMat, root);
                    }
                }
                GameObject ring = Prim(PrimitiveType.Cylinder, "doorRing", new Vector3(leafX - side * 0.42f, 2.15f, -2.7f), new Vector3(0.34f, 0.04f, 0.34f), goldLight, root);
                ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }

            Prim(PrimitiveType.Cube, "doorFrameL", new Vector3(-1.75f, 2.3f, -2.42f), new Vector3(0.3f, 4.8f, 0.3f), goldMat, root);
            Prim(PrimitiveType.Cube, "doorFrameR", new Vector3(1.75f, 2.3f, -2.42f), new Vector3(0.3f, 4.8f, 0.3f), goldMat, root);
            Prim(PrimitiveType.Cube, "lintel", new Vector3(0f, 4.85f, -2.42f), new Vector3(3.9f, 0.5f, 0.34f), goldLight, root);
            Prim(PrimitiveType.Cube, "lintelBand", new Vector3(0f, 5.25f, -2.4f), new Vector3(4.1f, 0.4f, 0.3f), blue, root);
            for (int d = 0; d < 5; d++)
            {
                Prim(PrimitiveType.Cube, "lintelGlyph", new Vector3(-1.6f + d * 0.8f, 5.25f, -2.56f), new Vector3(0.3f, 0.22f, 0.05f), goldMat, root);
            }

            // --- winged sun disc over the doorway ---
            Prim(PrimitiveType.Sphere, "sunDisc", new Vector3(0f, 6.35f, -2.5f), new Vector3(1.05f, 1.05f, 0.2f), goldLight, root);
            GameObject discRing = Prim(PrimitiveType.Cylinder, "sunDiscRing", new Vector3(0f, 6.35f, -2.58f), new Vector3(1.34f, 0.05f, 1.34f), goldMat, root);
            discRing.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int w = 0; w < 3; w++)
                {
                    GameObject feather = Prim(PrimitiveType.Cube, "wingFeather",
                        new Vector3(side * (1.15f + w * 0.5f), 6.32f - w * 0.1f, -2.54f),
                        new Vector3(0.5f, 0.34f - w * 0.06f, 0.1f), w == 1 ? blue : goldMat, root);
                    feather.transform.localRotation = Quaternion.Euler(0f, 0f, side * (-7f - w * 5f));
                }
            }
            Prim(PrimitiveType.Capsule, "uraeus", new Vector3(0f, 5.72f, -2.6f), new Vector3(0.24f, 0.22f, 0.16f), goldMat, root);

            // --- braziers flanking the door ---
            Texture2D glowTex = RadialGlow(128, 2.6f);
            Material glowMat = new Material(Shader.Find("Sprites/Default"));
            glowMat.mainTexture = glowTex;
            glowMat.color = new Color(1f, 0.72f, 0.34f, 0.9f);
            for (int side = -1; side <= 1; side += 2)
            {
                float bx = side * 2.6f;
                Prim(PrimitiveType.Cylinder, "brazierStem", new Vector3(bx, 1.25f, -2.95f), new Vector3(0.13f, 1.25f, 0.13f), goldMat, root);
                Prim(PrimitiveType.Cylinder, "brazierBowl", new Vector3(bx, 2.62f, -2.95f), new Vector3(0.62f, 0.18f, 0.62f), goldLight, root);
                Prim(PrimitiveType.Sphere, "brazierFlame", new Vector3(bx, 2.9f, -2.95f), new Vector3(0.3f, 0.5f, 0.3f), Mats.Flat(new Color(1f, 0.78f, 0.35f)), root);
                GameObject halo = GameObject.CreatePrimitive(PrimitiveType.Quad);
                halo.name = "brazierHalo";
                Destroy(halo.GetComponent<Collider>());
                halo.transform.SetParent(root, false);
                halo.transform.localPosition = new Vector3(bx, 2.95f, -3.02f);
                halo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                halo.transform.localScale = Vector3.one * 1.7f;
                var haloMr = halo.GetComponent<MeshRenderer>();
                haloMr.sharedMaterial = glowMat;
                haloMr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            // --- painted bands and pilasters on the tower faces ---
            for (int side = -1; side <= 1; side += 2)
            {
                float tx = side * 3.9f;
                Prim(PrimitiveType.Cube, "towerBandOuter", new Vector3(tx + side * 1.92f, 3.9f, -2.14f), new Vector3(0.22f, 7.0f, 0.1f), blue, root);
                Prim(PrimitiveType.Cube, "towerBandInner", new Vector3(tx - side * 1.92f, 3.9f, -2.14f), new Vector3(0.22f, 7.0f, 0.1f), blue, root);
                Prim(PrimitiveType.Cube, "towerPilaster", new Vector3(tx, 3.9f, -2.13f), new Vector3(0.16f, 7.0f, 0.08f), goldMat, root);
                for (int b = 0; b < 3; b++)
                {
                    Prim(PrimitiveType.Cube, "towerStripe", new Vector3(tx, 6.2f + b * 0.42f, -2.13f), new Vector3(3.5f, 0.16f, 0.08f), b % 2 == 0 ? blue : goldMat, root);
                }
            }

            // --- processional ramp up to the threshold ---
            for (int i = 0; i < 3; i++)
            {
                Prim(PrimitiveType.Cube, "rampStep", new Vector3(0f, 0.08f + i * 0.11f, -3.45f - i * 0.5f),
                    new Vector3(3.9f - i * 0.35f, 0.16f, 0.55f), i % 2 == 0 ? wallLight : wall, root);
            }

            // --- flanking obelisks ---
            for (int side = -1; side <= 1; side += 2)
            {
                float ox = side * 6.6f;
                Prim(PrimitiveType.Cube, "obeliskBase", new Vector3(ox, 0.35f, -2.4f), new Vector3(1.3f, 0.7f, 1.3f), wall, root);
                Prim(PrimitiveType.Cube, "obeliskShaft", new Vector3(ox, 3.1f, -2.4f), new Vector3(0.85f, 4.8f, 0.85f), wallLight, root);
                Prim(PrimitiveType.Cube, "obeliskShaft2", new Vector3(ox, 5.6f, -2.4f), new Vector3(0.62f, 0.6f, 0.62f), wallLight, root);
                Prim(PrimitiveType.Cube, "pyramidion", new Vector3(ox, 6.05f, -2.4f), new Vector3(0.55f, 0.55f, 0.55f), goldLight, root)
                    .transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
                Prim(PrimitiveType.Cube, "obeliskGlyph", new Vector3(ox, 3.1f, -2.84f), new Vector3(0.4f, 3.6f, 0.05f), blue, root);
            }

            // --- seated colossi guarding the gate ---
            for (int side = -1; side <= 1; side += 2)
            {
                float cx = side * 5.1f;
                Prim(PrimitiveType.Cube, "colossusSeat", new Vector3(cx, 0.6f, -2.8f), new Vector3(1.5f, 1.2f, 1.6f), wall, root);
                Prim(PrimitiveType.Capsule, "colossusTorso", new Vector3(cx, 2.1f, -2.8f), new Vector3(1.1f, 0.9f, 1.1f), goldMat, root);
                Prim(PrimitiveType.Sphere, "colossusHead", new Vector3(cx, 3.1f, -2.8f), new Vector3(0.66f, 0.7f, 0.66f), goldLight, root);
                Prim(PrimitiveType.Cube, "nemes", new Vector3(cx, 3.18f, -2.72f), new Vector3(0.95f, 0.62f, 0.75f), blue, root);
                Prim(PrimitiveType.Cube, "cobra", new Vector3(cx, 3.5f, -3.02f), new Vector3(0.16f, 0.2f, 0.16f), goldMat, root);
            }

            // --- the enemy base hit box is code-side; nothing flat covers the doorway ---
        }

        private void CreatePalm(Vector3 pos)
        {
            Material trunk = Mats.Opaque(new Color(0.42f, 0.29f, 0.16f), 0.05f);
            Material trunkDark = Mats.Opaque(new Color(0.32f, 0.22f, 0.12f), 0.05f);
            Material leaf = Mats.Opaque(new Color(0.20f, 0.45f, 0.22f), 0.08f);
            Material leafLight = Mats.Opaque(new Color(0.29f, 0.56f, 0.27f), 0.08f);
            Material nut = Mats.Opaque(new Color(0.35f, 0.24f, 0.10f), 0.1f);

            float h = 4.4f;
            for (int i = 0; i < 5; i++)
            {
                float t = i / 4f;
                float y = 0.5f + t * (h - 0.6f);
                float w = Mathf.Lerp(0.34f, 0.22f, t);
                GameObject seg = Prim(PrimitiveType.Cylinder, "trunk", pos + new Vector3(t * 0.35f, y, 0f), new Vector3(w, 0.55f, w), i % 2 == 0 ? trunk : trunkDark, transform);
                seg.transform.localRotation = Quaternion.Euler(0f, 0f, -t * 6f);
            }

            Vector3 crown = pos + new Vector3(0.35f, h, 0f);
            for (int i = 0; i < 9; i++)
            {
                float a = i * 40f;
                float droop = 26f + (i % 3) * 9f;
                Vector3 dir = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, Mathf.Sin(a * Mathf.Deg2Rad));
                for (int s = 0; s < 3; s++)
                {
                    float reach = 0.55f + s * 0.62f;
                    Vector3 p = crown + dir * reach + new Vector3(0f, 0.16f - s * s * 0.16f, 0f);
                    GameObject frond = Prim(PrimitiveType.Cube, "frond", p, new Vector3(0.95f, 0.06f, 0.34f), s == 1 ? leafLight : leaf, transform);
                    frond.transform.localRotation = Quaternion.Euler(0f, a, -droop + s * 8f);
                }
            }
            for (int i = 0; i < 3; i++)
            {
                float a = i * 120f;
                Prim(PrimitiveType.Sphere, "coconut", crown + new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * 0.28f, -0.22f, Mathf.Sin(a * Mathf.Deg2Rad) * 0.28f), Vector3.one * 0.26f, nut, transform);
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
            light.intensity = 1.05f;
            light.shadows = LightShadows.Soft;

            var fillGo = new GameObject("fillLight");
            fillGo.transform.SetParent(transform, false);
            fillGo.transform.localRotation = Quaternion.Euler(20f, 160f, 0f);
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.72f, 0.82f, 1f);
            fill.intensity = 0.3f;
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
