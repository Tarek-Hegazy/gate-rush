using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;
using GateRush.Util;

namespace GateRush.UI
{
    public sealed class CardsScreen : ScreenBase
    {
        public System.Action OnClose;
        public System.Action OnOpenChest;

        private Text _chestLabel;
        private Text _toast;

        public void Show(int gold)
        {
            Show();
            _chestLabel.text = UIFactory.T("افتح صندوق") + "  " + ArabicText.Number(250);
        }

        public void Toast(string message)
        {
            _toast.text = UIFactory.T(message);
        }

        protected override void Build()
        {
            ThemeConfig t = UIFactory.Theme;

            Image dim = Decor.Dim(Root);
            UIFactory.Stretch(dim.rectTransform);
            var closeDim = dim.gameObject.AddComponent<Button>();
            closeDim.onClick.AddListener(() => { if (OnClose != null) OnClose(); });

            Image panel = Decor.Frame(Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(960f, 1320f), t.panel, 46);

            Text title = UIFactory.LabelShadowed(panel.transform, UIFactory.T("البطاقات"), 72, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.At(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(700f, 90f));

            string[] names = { "حارس المعبد", "رماح", "كاهن الشمس", "فارس النيل", "سيف الرمال", "قوس الفرعون" };
            Color[] rarities = { t.gold, t.royalBlue, t.uiGreen, t.royalBlue, t.gold, t.uiGreen };
            int[] power = { 120, 80, 60, 90, 150, 70 };

            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;
                float x = (col - 1) * 280f;
                float y = -230f - row * 380f;

                Image card = Decor.Frame(panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(x, y), new Vector2(250f, 340f), t.panelLight, 26);

                Image art = UIFactory.Panel(card.transform, "art", rarities[i], new Color(1f, 1f, 1f, 0.35f), 3, 22, true);
                UIFactory.At(art.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(206f, 190f));

                Text n = UIFactory.LabelShadowed(card.transform, UIFactory.T(names[i]), 26, t.cream, TextAnchor.MiddleCenter, true);
                UIFactory.At(n.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 74f), new Vector2(230f, 40f));

                Text p = UIFactory.LabelShadowed(card.transform, "+" + power[i], 30, t.goldLight, TextAnchor.MiddleCenter, true);
                UIFactory.At(p.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(230f, 40f));
            }

            ButtonRef chest = UIFactory.Button(panel.transform, "افتح صندوق", t.uiGreen, t.uiGreenDark, 40);
            UIFactory.At(chest.rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 190f), new Vector2(520f, 130f));
            chest.button.onClick.AddListener(() => { if (OnOpenChest != null) OnOpenChest(); });
            _chestLabel = chest.label;

            _toast = UIFactory.LabelShadowed(panel.transform, "", 30, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.At(_toast.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 130f), new Vector2(700f, 44f));

            ButtonRef close = UIFactory.Button(panel.transform, "الرئيسية", t.uiBlue, t.uiBlueDark, 40);
            UIFactory.At(close.rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(420f, 110f));
            close.button.onClick.AddListener(() => { if (OnClose != null) OnClose(); });
        }
    }
}
