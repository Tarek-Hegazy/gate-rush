using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;
using GateRush.Util;

namespace GateRush.UI
{
    public sealed class HomeScreen : ScreenBase
    {
        public Text GoldText;
        public Text GemText;
        public Text LevelText;
        public ButtonRef PlayButton;
        public System.Action OnPlay;
        public System.Action OnUpgrade;
        public System.Action OnCards;
        public System.Action OnShop;
        public System.Action OnSettings;

        public void Refresh(SaveData save)
        {
            if (GoldText != null) GoldText.text = ArabicText.Number(save.gold);
            if (GemText != null) GemText.text = ArabicText.Number(save.gems);
            if (LevelText != null) LevelText.text = UIFactory.T("المستوى ") + save.level;
        }

        protected override void Build()
        {
            ThemeConfig t = UIFactory.Theme;

            Image bar = Decor.Frame(Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f), new Vector2(1020f, 168f), t.panel, 40);

            Decor.Circle(bar.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-410f, 4f), 118f, t.royalBlue, t.gold);
            Text lv = UIFactory.LabelShadowed(bar.transform, "12", 52, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.At(lv.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-410f, 4f), new Vector2(118f, 60f));

            Decor.AddCoin(bar.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-262f, 6f), 74f);
            GoldText = UIFactory.LabelShadowed(bar.transform, "0", 44, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.At(GoldText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-130f, 6f), new Vector2(190f, 60f));
            Decor.PlusBadge(bar.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-24f, 6f), 56f);

            Decor.AddGem(bar.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(86f, 6f), 62f);
            GemText = UIFactory.LabelShadowed(bar.transform, "0", 44, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.At(GemText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(200f, 6f), new Vector2(160f, 60f));
            Decor.PlusBadge(bar.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(300f, 6f), 56f);

            Image gear = UIFactory.Panel(bar.transform, "gear", t.royalBlue, t.goldLight, 4, 40, true);
            UIFactory.At(gear.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(420f, 4f), new Vector2(104f, 104f));
            var gearBtn = gear.gameObject.AddComponent<Button>();
            gearBtn.onClick.AddListener(() => { if (OnSettings != null) OnSettings(); });
            for (int i = 0; i < 4; i++)
            {
                Image spoke = UIFactory.Panel(gear.transform, "spoke", t.goldLight, t.goldLight, 0, 4, false);
                UIFactory.At(spoke.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(76f, 12f));
                spoke.rectTransform.localRotation = Quaternion.Euler(0f, 0f, i * 45f);
            }
            Image hub = UIFactory.Panel(gear.transform, "hub", t.royalBlue, t.goldLight, 3, 22, false);
            UIFactory.At(hub.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46f, 46f));

            PlayButton = UIFactory.Button(Root, "العب", t.uiGreen, t.uiGreenDark, 82);
            UIFactory.At(PlayButton.rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(30f, -150f), new Vector2(620f, 196f));
            PlayButton.button.onClick.AddListener(() => { if (OnPlay != null) OnPlay(); });

            var triNode = UIFactory.Node("playIcon", PlayButton.rt);
            var tri = triNode.gameObject.AddComponent<Image>();
            tri.sprite = Decor.TriangleSprite(t.cream);
            tri.preserveAspect = true;
            tri.raycastTarget = false;
            UIFactory.At(tri.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-250f, 0f), new Vector2(74f, 74f));

            Image plaque = Decor.Frame(Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -310f), new Vector2(430f, 96f), t.deepBlue, 30);
            Image shield = UIFactory.Panel(plaque.transform, "shield", t.gold, t.goldDark, 3, 22, true);
            UIFactory.At(shield.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-150f, 0f), new Vector2(58f, 58f));
            LevelText = UIFactory.LabelShadowed(plaque.transform, UIFactory.T("المستوى ") + "12", 40, t.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.At(LevelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(36f, 0f), new Vector2(300f, 60f));

            BottomButton(Root, "المتجر", -330f, t.uiBlue, t.uiBlueDark, 0, () => { if (OnShop != null) OnShop(); });
            BottomButton(Root, "البطاقات", 0f, t.uiBlue, t.uiBlueDark, 1, () => { if (OnCards != null) OnCards(); });
            BottomButton(Root, "التطوير", 330f, t.uiBlue, t.uiBlueDark, 2, () => { if (OnUpgrade != null) OnUpgrade(); });
        }

        private void BottomButton(Transform parent, string label, float x, Color fill, Color dark, int iconIndex, System.Action onClick)
        {
            ThemeConfig t = UIFactory.Theme;
            Image frame = Decor.Frame(parent, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(x, 150f), new Vector2(268f, 268f), fill, 60);
            var btn = frame.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick());
            var press = frame.gameObject.AddComponent<ButtonPress>();
            press.target = frame.rectTransform;

            Image disc = UIFactory.Panel(frame.transform, "disc", t.royalBlue, t.goldLight, 4, 56, true);
            UIFactory.At(disc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 36f), new Vector2(156f, 156f));

            if (iconIndex == 0)
            {
                Image coin = UIFactory.Panel(disc.transform, "icon", t.gold, t.goldDark, 3, 30, true);
                UIFactory.At(coin.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(84f, 84f));
            }
            else if (iconIndex == 1)
            {
                Image card = UIFactory.Panel(disc.transform, "icon", t.cream, t.goldDark, 3, 10, false);
                UIFactory.At(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-16f, 0f), new Vector2(58f, 80f));
                card.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -10f);
                Image card2 = UIFactory.Panel(disc.transform, "icon2", t.royalBlue, t.goldLight, 3, 10, false);
                UIFactory.At(card2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(20f, 0f), new Vector2(58f, 80f));
                card2.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 10f);
            }
            else
            {
                for (int i = 0; i < 2; i++)
                {
                    Image arrow = UIFactory.Panel(disc.transform, "arrow", t.goldLight, t.goldDark, 2, 6, true);
                    UIFactory.At(arrow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, i * 34f - 16f), new Vector2(86f, 22f));
                    arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                }
            }

            Text caption = UIFactory.LabelShadowed(frame.transform, UIFactory.T(label), 34, t.cream, TextAnchor.MiddleCenter, true);
            UIFactory.At(caption.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 6f), new Vector2(260f, 56f));
        }
    }
}
