using UnityEngine;

namespace GateRush.Data
{
    /// <summary>
    /// The one place every colour lives. Nothing in the game hardcodes a colour:
    /// screens, world and units all read from this asset.
    /// </summary>
    [CreateAssetMenu(fileName = "PharaohTheme", menuName = "Gate Rush/Theme Config")]
    public sealed class ThemeConfig : ScriptableObject
    {
        [Header("Sky")]
        public Color skyTop = C(0x1E5FA8);
        public Color skyBottom = C(0xE8D3A8);
        public Color sunGlow = C(0xFFD79A);

        [Header("Ground")]
        public Color sand = C(0xE3C089);
        public Color sandDark = C(0xC49A5E);
        public Color laneStone = C(0xD9BE8C);
        public Color laneStoneDark = C(0xBF9E6C);

        [Header("Brand")]
        public Color gold = C(0xF5C24A);
        public Color goldLight = C(0xFFE7A8);
        public Color goldDark = C(0xA9762A);
        public Color deepBlue = C(0x14305E);
        public Color royalBlue = C(0x2A5FA8);
        public Color cream = C(0xFFF6E2);
        public Color ink = C(0x2E2110);

        [Header("Armies")]
        public Color playerBody = C(0x2F6FE0);
        public Color playerDark = C(0x1B4AA0);
        public Color enemyBody = C(0xC8342B);
        public Color enemyDark = C(0x7A1712);

        [Header("Gates")]
        public Color gateGood = C(0x3FD07A);
        public Color gateGoodEdge = C(0x1E8C31);
        public Color gateGold = C(0xF5C542);
        public Color gateBad = C(0xE23B2E);
        public Color gateBadEdge = C(0x8B1A14);

        [Header("Interface")]
        public Color uiGreen = C(0x3AC94F);
        public Color uiGreenDark = C(0x1E8C31);
        public Color uiBlue = C(0x2A5FA8);
        public Color uiBlueDark = C(0x143A6B);
        public Color panel = C(0x14305E);
        public Color panelLight = C(0x2F63AE);
        public Color hpFill = C(0xE33B2E);
        public Color hpBack = C(0x3A0E0A);
        public Color star = C(0xFFD34D);
        public Color shadow = new Color(0f, 0f, 0f, 0.45f);

        [Header("Type sizes")]
        public int fontHuge = 96;
        public int fontBig = 64;
        public int fontMid = 42;
        public int fontSmall = 30;

        private static Color C(int rgb)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
        }

        private static ThemeConfig _instance;

        public static ThemeConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Resources.Load<ThemeConfig>("Theme/PharaohTheme");
                    if (_instance == null)
                    {
                        _instance = CreateInstance<ThemeConfig>();
                        _instance.name = "PharaohTheme (defaults)";
                        Debug.LogWarning("[GateRush] Theme asset missing, using in-code defaults. The editor build step creates Assets/Resources/Theme/PharaohTheme.asset.");
                    }
                }
                return _instance;
            }
        }

        public Color GateFill(float mult)
        {
            if (mult < 0f) return gateBad;
            return mult >= 4f ? gateGold : gateGood;
        }

        public Color GateEdge(float mult)
        {
            if (mult < 0f) return gateBadEdge;
            return mult >= 4f ? goldDark : gateGoodEdge;
        }
    }
}
