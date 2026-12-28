using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;
using GateRush.Util;

namespace GateRush.UI
{
    public sealed class UpgradeScreen : ScreenBase
    {
        public System.Action OnClose;
        public System.Action<int> OnBuy;

        private static readonly string[] Names = { "معدل الضرب", "قوة الجندي", "درع المدفع", "دخل الذهب" };
        private readonly Text[] _levelTexts = new Text[4];
        private readonly Text[] _costTexts = new Text[4];
        private readonly Text[] _descTexts = new Text[4];

        public void Show(SaveData save)
        {
            Show();
            int[] levels = { save.fireRateLevel, save.powerLevel, save.baseHpLevel, save.incomeLevel };
            for (int i = 0; i < 4; i++)
            {
                _levelTexts[i].text = UIFactory.T("المستوى ") + (levels[i] + 1);
                _costTexts[i].text = ArabicText.Number(Cost(levels[i]));
                _descTexts[i].text = Description(i, levels[i]);
            }
        }

        public static int Cost(int level)
        {
            return Mathf.RoundToInt(100f * Mathf.Pow(1.6f, level));
        }

        private static string Description(int track, int level)
        {
            switch (track)
            {
                case 0: return UIFactory.T("طلقات أسرع: ") + (2f + level * 0.5f).ToString("0.0");
                case 1: return UIFactory.T("ضرر الجندي: ") + (10 + level * 2);
                case 2: return UIFactory.T("درع المدفع: ") + (1 + level);
                default: return UIFactory.T("مضاعف الذهب: ") + (100 + level * 15) + "%";
            }
        }

        protected override void Build()
        {
            ThemeConfig t = UIFactory.Theme;

            Image dim = Decor.Dim(Root);
            UIFactory.Stretch(dim.rectTransform);
            var closeDim = dim.gameObject.AddComponent<Button>();
            closeDim.onClick.AddListener(() => { if (OnClose != null) OnClose(); });

            Image panel = Decor.Frame(Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(940f, 1320f), t.panel, 46);

            Text title = UIFactory.LabelShadowed(panel.transform, UIFactory.T("التطوير"), 72, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.At(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(700f, 90f));

            for (int i = 0; i < 4; i++)
            {
                float y = -190f - i * 240f;
                Image row = Decor.Frame(panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(820f, 210f), t.panelLight, 30);

                Image icon = UIFactory.Panel(row.transform, "icon", t.royalBlue, t.goldLight, 4, 40, true);
                UIFactory.At(icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(30f, 0f), new Vector2(120f, 120f));

                Text name = UIFactory.LabelShadowed(row.transform, UIFactory.T(Names[i]), 38, t.cream, TextAnchor.MiddleRight, true);
                UIFactory.At(name.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-230f, -40f), new Vector2(420f, 50f));

                _descTexts[i] = UIFactory.Label(row.transform, "", 28, new Color(1f, 1f, 1f, 0.8f), TextAnchor.MiddleRight, false);
                UIFactory.At(_descTexts[i].rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-230f, -92f), new Vector2(460f, 40f));

                _levelTexts[i] = UIFactory.LabelShadowed(row.transform, "", 30, t.goldLight, TextAnchor.MiddleRight, true);
                UIFactory.At(_levelTexts[i].rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-230f, 20f), new Vector2(300f, 40f));

                int index = i;
                ButtonRef buy = UIFactory.Button(row.transform, "", t.uiGreen, t.uiGreenDark, 34);
                UIFactory.At(buy.rt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(180f, 0f), new Vector2(220f, 120f));
                buy.button.onClick.AddListener(() => { if (OnBuy != null) OnBuy(index); });
                _costTexts[i] = buy.label;
            }

            ButtonRef close = UIFactory.Button(panel.transform, "الرئيسية", t.uiBlue, t.uiBlueDark, 40);
            UIFactory.At(close.rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(420f, 120f));
            close.button.onClick.AddListener(() => { if (OnClose != null) OnClose(); });
        }
    }
}
