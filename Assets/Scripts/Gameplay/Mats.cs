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

        public static Material Opaque(Color color, float smoothness)
        {
            var m = new Material(Standard) { color = color };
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

        public static Material Instanced(Color color)
        {
            Material m = Opaque(color, 0.18f);
            m.enableInstancing = true;
            return m;
        }
    }
}
