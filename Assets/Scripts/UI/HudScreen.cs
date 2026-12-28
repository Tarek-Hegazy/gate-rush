using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;
using GateRush.Util;

namespace GateRush.UI
{
    public sealed class HudScreen : ScreenBase
    {
        public Text LevelLabel;
        public Text HpLabel;
        public Image HpFill;
        public Text ArmyLabel;
        public Text GoldLabel;
        public Text GemLabel;
        public ButtonRef PauseButton;
        public System.Action OnPause;

        public void SetHp(int hp, int max)
        {
            if (HpLabel != null) HpLabel.text = ArabicText.Number(hp) + " / " + ArabicText.Number(max);
            if (HpFill != null)
            {
                float k = max <= 0 ? 0f : Mathf.Clamp01(hp / (float)max);
                RectTransform rt = HpFill.rectTransform;
                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(Mathf.Max(0.001f, k), 1f);
                rt.offsetMin = new Vector2(5f, 5f);
                rt.offsetMax = new Vector2(-5f, -5f);
            }
        }

        public void SetArmy(int count)
        {
            if (ArmyLabel != null) ArmyLabel.text = ArabicText.Number(count);
        }

        public void SetCurrencies(int gold, int gems)
        {
            if (GoldLabel != null) GoldLabel.text = ArabicText.Number(gold);
            if (GemLabel != null) GemLabel.text = ArabicText.Number(gems);
        }

        public void SetLevel(int level)
        {
            if (LevelLabel != null) LevelLabel.text = ArabicText.Number(level);
        }

        protected override void Build()
        {
            ThemeConfig t = UIFactory.Theme;

            Image chip = Decor.Frame(Root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -30f), new Vector2(190f, 120f), t.panel, 30);
            LevelLabel = UIFactory.LabelShadowed(chip.transform, "1", 62, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.At(LevelLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 14f), new Vector2(180f, 66f));
            Text lvCap = UIFactory.Label(chip.transform, UIFactory.T("المستوى"), 26, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.At(lvCap.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(180f, 34f));

            Image wallet = Decor.Frame(Root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30f, -30f), new Vector2(330f, 92f), t.panel, 26);
            Decor.AddCoin(wallet.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-100f, 0f), 54f);
            GoldLabel = UIFactory.LabelShadowed(wallet.transform, "0", 34, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.At(GoldLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-30f, 0f), new Vector2(120f, 44f));
            Decor.AddGem(wallet.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(60f, 0f), 44f);
            GemLabel = UIFactory.LabelShadowed(wallet.transform, "0", 34, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.At(GemLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(120f, 0f), new Vector2(110f, 44f));

            Image hpFrame = Decor.Frame(Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -158f), new Vector2(560f, 84f), t.hpBack, 26);
            HpFill = UIFactory.Panel(hpFrame.transform, "fill", t.hpFill, new Color(1f, 0.62f, 0.4f, 0.9f), 3, 20, true);
            HpFill.rectTransform.anchorMin = Vector2.zero;
            HpFill.rectTransform.anchorMax = Vector2.one;
            HpFill.rectTransform.offsetMin = new Vector2(5f, 5f);
            HpFill.rectTransform.offsetMax = new Vector2(-5f, -5f);

            Image heart = UIFactory.Panel(hpFrame.transform, "heart", t.hpFill, t.cream, 3, 22, true);
            UIFactory.At(heart.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-4f, 0f), new Vector2(64f, 64f));

            HpLabel = UIFactory.LabelShadowed(hpFrame.transform, "0 / 0", 40, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(HpLabel.rectTransform);

            Image army = Decor.Circle(Root, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(52f, 430f), 150f, t.royalBlue, t.goldLight);
            ArmyLabel = UIFactory.LabelShadowed(army.transform, "0", 56, Color.white, TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(ArmyLabel.rectTransform);

            PauseButton = UIFactory.Button(Root, "II", t.uiBlue, t.uiBlueDark, 44);
            UIFactory.At(PauseButton.rt, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 50f), new Vector2(110f, 110f));
            PauseButton.button.onClick.AddListener(() => { if (OnPause != null) OnPause(); });
        }
    }
}
