using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;

namespace GateRush.UI
{
    public sealed class SplashScreen : ScreenBase
    {
        private Image _barFill;
        private Text _status;
        private Text _version;

        public void SetProgress(float value)
        {
            if (_barFill == null) return;
            float k = Mathf.Clamp01(value);
            RectTransform rt = _barFill.rectTransform;
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(Mathf.Max(0.02f, k), 1f);
            rt.offsetMin = new Vector2(6f, 6f);
            rt.offsetMax = new Vector2(-6f, -6f);
        }

        public void SetStatus(string text)
        {
            if (_status != null) _status.text = UIFactory.T(text);
        }

        protected override void Build()
        {
            ThemeConfig t = UIFactory.Theme;

            // The diorama behind the canvas is the artwork: a warm sunset scrim keeps it readable
            // without hiding it the way the old opaque panels did.
            Color warmTop = new Color(t.sunGlow.r, t.sunGlow.g * 0.82f, t.sunGlow.b * 0.55f, 0.10f);
            Color bottom = new Color(t.deepBlue.r * 0.55f, t.deepBlue.g * 0.55f, t.deepBlue.b * 0.7f, 0.88f);
            Decor.VerticalFade(Root, "scrim", warmTop, bottom);

            Image halo = UIFactory.Panel(Root, "halo", new Color(t.sunGlow.r, t.sunGlow.g, t.sunGlow.b, 0.16f), new Color(0f, 0f, 0f, 0f), 0, 240, false);
            UIFactory.At(halo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 235f), new Vector2(900f, 620f));

            Image plate = Decor.Frame(Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 245f), new Vector2(830f, 400f), new Color(t.deepBlue.r, t.deepBlue.g, t.deepBlue.b, 0.42f), 44);

            Text title = UIFactory.LabelShadowed(Root, "PHARAOH", t.fontHuge, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.At(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 340f), new Vector2(820f, 130f));

            Text title2 = UIFactory.LabelShadowed(Root, "ARMY", 120, t.gold, TextAnchor.MiddleCenter, true);
            UIFactory.At(title2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 232f), new Vector2(820f, 140f));

            Image rule = UIFactory.Panel(Root, "rule", t.gold, t.goldLight, 2, 8, true);
            UIFactory.At(rule.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 158f), new Vector2(560f, 10f));

            Decor.Plaque(Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 96f), new Vector2(680f, 110f), "جيش الفراعنة", 54);

            Image barBack = UIFactory.Panel(Root, "barBack", new Color(0.06f, 0.12f, 0.24f, 0.9f), t.gold, 5, 24, false);
            UIFactory.At(barBack.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 190f), new Vector2(760f, 62f));

            _barFill = UIFactory.Panel(barBack.transform, "barFill", t.uiBlue, t.goldLight, 3, 20, true);
            _barFill.rectTransform.anchorMin = new Vector2(0f, 0f);
            _barFill.rectTransform.anchorMax = new Vector2(0.35f, 1f);
            _barFill.rectTransform.offsetMin = new Vector2(6f, 6f);
            _barFill.rectTransform.offsetMax = new Vector2(-6f, -6f);

            _status = UIFactory.LabelShadowed(Root, UIFactory.T("جاري التحميل..."), t.fontSmall + 6, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.At(_status.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 130f), new Vector2(760f, 50f));

            _version = UIFactory.Label(Root, "v0.1.0", t.fontSmall - 6, new Color(1f, 1f, 1f, 0.75f), TextAnchor.MiddleCenter, false);
            UIFactory.At(_version.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(400f, 40f));
        }
    }
}
