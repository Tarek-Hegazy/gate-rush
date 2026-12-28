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

            Image sky = UIFactory.Panel(Root, "sky", t.skyTop, t.skyTop, 0, 0, true);
            UIFactory.Stretch(sky.rectTransform);

            Image warm = UIFactory.Panel(Root, "warm", new Color(0.98f, 0.72f, 0.35f, 0.55f), new Color(0f, 0f, 0f, 0f), 0, 0, true);
            UIFactory.At(warm.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(1200f, 900f));

            Image sand = UIFactory.Panel(Root, "sand", t.sand, t.sandDark, 0, 0, true);
            UIFactory.At(sand.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(1300f, 620f));

            Text title = UIFactory.LabelShadowed(Root, "PHARAOH", t.fontHuge, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.At(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(900f, 130f));

            Text title2 = UIFactory.LabelShadowed(Root, "ARMY", 120, t.gold, TextAnchor.MiddleCenter, true);
            UIFactory.At(title2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 190f), new Vector2(900f, 140f));

            Decor.Plaque(Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 70f), new Vector2(680f, 110f), "جيش الفراعنة", 54);

            Image barBack = UIFactory.Panel(Root, "barBack", new Color(0.06f, 0.12f, 0.24f, 0.9f), t.gold, 5, 24, false);
            UIFactory.At(barBack.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 190f), new Vector2(760f, 62f));

            _barFill = UIFactory.Panel(barBack.transform, "barFill", t.uiBlue, t.goldLight, 3, 20, true);
            _barFill.rectTransform.anchorMin = new Vector2(0f, 0f);
            _barFill.rectTransform.anchorMax = new Vector2(0.35f, 1f);
            _barFill.rectTransform.offsetMin = new Vector2(6f, 6f);
            _barFill.rectTransform.offsetMax = new Vector2(-6f, -6f);

            _status = UIFactory.LabelShadowed(Root, UIFactory.T("جاري التحميل..."), t.fontSmall, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.At(_status.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 130f), new Vector2(760f, 50f));

            _version = UIFactory.Label(Root, "v0.1.0", t.fontSmall - 6, new Color(1f, 1f, 1f, 0.75f), TextAnchor.MiddleCenter, false);
            UIFactory.At(_version.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(400f, 40f));
        }
    }
}
