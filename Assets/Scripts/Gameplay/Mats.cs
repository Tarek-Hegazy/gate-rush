using UnityEngine;

namespace GateRush.Gameplay
{
    /// <summary>Small shader/material helper with fallbacks, so a missing shader never turns the scene pink.</summary>
    public static class Mats
    {
        private static Shader _standard;
        private static Shader _unlit;
        private static Shader _transparent;

        private static Shader Find(params string[] names)
        {
            for (int i = 0; i < names.Length; i++)
            {
                Shader s = Shader.Find(names[i]);
                if (s != null) return s;
            }
            return Shader.Find("Sprites/Default");
        }

        public static Shader Standard
        {
            get
            {
                if (_standard == null) _standard = Find("Standard", "Universal Render Pipeline/Lit", "Legacy Shaders/Diffuse");
                return _standard;
            }
        }

        public static Shader Unlit
        {
            get
            {
                if (_unlit == null) _unlit = Find("Unlit/Color", "Unlit/Texture", "Sprites/Default");
                return _unlit;
            }
        }

        public static Shader Transparent
        {
            get
            {
                if (_transparent == null) _transparent = Find("Legacy Shaders/Transparent/Diffuse", "Particles/Standard Unlit", "Sprites/Default");
                return _transparent;
            }
        }

        private static Material _template;

        /// <summary>
        /// A material asset kept in Resources so its shader is always packed into the build.
        /// Without it a WebGL build strips Standard and falls back to a shader that cannot instance.
        /// </summary>
        private static Material Template
        {
            get
            {
                if (_template == null) _template = Resources.Load<Material>("Mats/Solid");
                return _template;
            }
        }

        public static Material Opaque(Color color, float smoothness)
        {
            var m = Template != null ? new Material(Template) : new Material(Standard);
            m.color = color;
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            return m;
        }

        public static Material Opaque(Color color)
        {
            return Opaque(color, 0.12f);
        }

        public static Material Flat(Color color)
        {
            return new Material(Unlit) { color = color };
        }

        public static Material Clear(Color color)
        {
            return new Material(Transparent) { color = color };
        }


        /// <summary>Crowd material that samples the character skin atlas, tinted per army.</summary>
        public static Material InstancedTextured(Color tint, Texture2D tex, float smoothness = 0.18f)
        {
            Material m = Opaque(tint, smoothness);
            if (tex != null)
            {
                if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
                m.mainTexture = tex;
            }
            m.enableInstancing = true;
            return m;
        }

        /// <summary>Lit material that multiplies albedo by the mesh's vertex colours.
        /// Polyfork characters carry their whole palette in COLOR_0, with no texture.</summary>
        public static Material VertexColor(float smoothness = 0.08f)
        {
            var shader = Shader.Find("GateRush/VertexLitColor");
            Material m = shader != null ? new Material(shader) : Opaque(Color.white, smoothness);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
            m.enableInstancing = true;
            return m;
        }

        public static Material Instanced(Color color)
        {
            Material m = Opaque(color, 0.18f);
            m.enableInstancing = true;
            // A shader without instancing support (the Legacy fallback) silently draws nothing with
            // DrawMeshInstanced, so ask for the capability and let the crowd renderer fall back.
            m.enableInstancing = true;
            if (!m.enableInstancing)
            {
                Debug.LogWarning("[GateRush] shader '" + (m.shader != null ? m.shader.name : "null") +
                    "' has no GPU instancing; crowd will use per-unit DrawMesh.");
            }
            return m;
        }
    }
}
