using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;
using GateRush.Util;

namespace GateRush.UI
{
    public sealed class ResultScreen : ScreenBase
    {
        public System.Action OnNext;
        public System.Action OnHome;
        public System.Action OnRevive;

        private Text _title;
        private Image[] _stars;
        private Text _rewardLabel;
        private Image _rewardFrame;
        private Text _rewardValue;
        private ButtonRef _primary;
        private ButtonRef _secondary;
        private ButtonRef _revive;

        public void Show(bool won, int stars, int gold, bool canRevive, int reviveCost)
        {
            Show();
            ThemeConfig t = UIFactory.Theme;

            _title.text = UIFactory.T(won ? "فوز!" : "خسارة");
            _title.color = won ? t.goldLight : t.cream;

            for (int i = 0; i < _stars.Length; i++)
            {
                _stars[i].gameObject.SetActive(won);
                _stars[i].color = i < stars ? Color.white : new Color(1f, 1f, 1f, 0.18f);
            }

            _rewardFrame.gameObject.SetActive(won);
            _rewardLabel.gameObject.SetActive(won);
            _rewardValue.gameObject.SetActive(won);
            _rewardValue.text = "+" + ArabicText.Number(gold);

            _primary.label.text = UIFactory.T(won ? "التالي" : "حاول تاني");
            _revive.go.SetActive(!won && canRevive);
            _revive.label.text = UIFactory.T("إحياء") + "  " + reviveCost;
        }

        protected override void Build()
        {
            ThemeConfig t = UIFactory.Theme;

            Image dim = Decor.Dim(Root);
            UIFactory.Stretch(dim.rectTransform);

            Image banner = UIFactory.Panel(Root, "banner", t.royalBlue, t.gold, 8, 46, true);
            UIFactory.At(banner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(880f, 240f));

            _title = UIFactory.LabelShadowed(banner.transform, UIFactory.T("فوز!"), 128, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(_title.rectTransform);

            _stars = new Image[3];
            Sprite starSprite = Decor.StarSprite(t.star, t.goldDark);
            for (int i = 0; i < 3; i++)
            {
                var img = UIFactory.Node("star", Root).gameObject.AddComponent<Image>();
                img.sprite = starSprite;
                img.preserveAspect = true;
                img.raycastTarget = false;
                UIFactory.At(img.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2((i - 1) * 190f, -430f), new Vector2(170f, 170f));
                _stars[i] = img;
            }

            Image reward = Decor.Frame(Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -620f), new Vector2(620f, 118f), t.panel, 30);
            _rewardFrame = reward.transform.parent.GetComponent<Image>();
            Decor.AddCoin(reward.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-190f, 0f), 78f);
            _rewardLabel = UIFactory.LabelShadowed(reward.transform, UIFactory.T("العملات المكتسبة"), 32, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.At(_rewardLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(40f, 22f), new Vector2(420f, 40f));
            _rewardValue = UIFactory.LabelShadowed(reward.transform, "+0", 46, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.At(_rewardValue.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(40f, -26f), new Vector2(420f, 50f));

            _revive = UIFactory.Button(Root, "إحياء", t.uiBlue, t.uiBlueDark, 46);
            UIFactory.At(_revive.rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 560f), new Vector2(520f, 140f));
            _revive.button.onClick.AddListener(() => { if (OnRevive != null) OnRevive(); });

            _primary = UIFactory.Button(Root, "التالي", t.uiGreen, t.uiGreenDark, 58);
            UIFactory.At(_primary.rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 360f), new Vector2(620f, 170f));
            _primary.button.onClick.AddListener(() => { if (OnNext != null) OnNext(); });

            _secondary = UIFactory.Button(Root, "الرئيسية", t.uiBlue, t.uiBlueDark, 44);
            UIFactory.At(_secondary.rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 180f), new Vector2(520f, 130f));
            _secondary.button.onClick.AddListener(() => { if (OnHome != null) OnHome(); });
        }
    }
}
