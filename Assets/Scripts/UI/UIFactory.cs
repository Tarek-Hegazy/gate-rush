using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;
using GateRush.Util;

namespace GateRush.UI
{
    /// <summary>Builds the whole interface from code with the theme's colours and rounded gold-framed panels.</summary>
    public static class UIFactory
    {
        public static ThemeConfig Theme;
        public static Font Font;
        public static Canvas Canvas;

        private static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>();

        public static string T(string arabic)
        {
            return ArabicText.Shape(arabic);
        }

        public static RectTransform Node(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static RectTransform At(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Sprite RoundedSprite(Color fill, Color border, int borderWidth, int radius, bool gradient)
        {
            string key = string.Format("{0}|{1}|{2}|{3}|{4}|{5}",
                ColorUtility.ToHtmlStringRGBA(fill), ColorUtility.ToHtmlStringRGBA(border), borderWidth, radius, gradient, fill.a < 0.99f);
            Sprite cached;
            if (SpriteCache.TryGetValue(key, out cached) && cached != null) return cached;

            int size = radius * 2 + 8;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color32[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(radius - x, x - (size - 1 - radius)));
                    float dy = Mathf.Max(0f, Mathf.Max(radius - y, y - (size - 1 - radius)));
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float inside = radius <= 0 ? 1f : Mathf.Clamp01(radius - d + 0.5f);
                    float depth = radius - d;

                    Color c = fill;
                    if (gradient)
                    {
                        float t = y / (float)(size - 1);
                        c = Color.Lerp(Color.Lerp(fill, Color.white, 0.22f), fill, t);
                    }
                    if (borderWidth > 0 && depth < borderWidth) c = border;
                    c.a = c.a * inside;
                    px[y * size + x] = c;
                }
            }

            tex.SetPixels32(px);
            tex.Apply();
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(radius + 2, radius + 2, radius + 2, radius + 2));
            SpriteCache[key] = sprite;
            return sprite;
        }

        public static Image Panel(Transform parent, string name, Color fill, Color border, int borderWidth, int radius, bool gradient)
        {
            RectTransform rt = Node(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = RoundedSprite(fill, border, borderWidth, radius, gradient);
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color color, TextAnchor anchor, bool bold)
        {
            RectTransform rt = Node("label", parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = text;
            return t;
        }

        public static Text LabelShadowed(Transform parent, string text, int size, Color color, TextAnchor anchor, bool bold)
        {
            Text t = Label(parent, text, size, color, anchor, bold);
            Text shadow = Label(t.transform, text, size, Theme.shadow, anchor, bold);
            RectTransform srt = (RectTransform)shadow.transform;
            srt.anchorMin = Vector2.zero;
            srt.anchorMax = Vector2.one;
            srt.offsetMin = new Vector2(3f, -3f);
            srt.offsetMax = new Vector2(3f, -3f);
            shadow.transform.SetAsFirstSibling();
            return t;
        }

        public static ButtonRef Button(Transform parent, string text, Color fill, Color dark, int fontSize)
        {
            var result = new ButtonRef();
            RectTransform rt = Node("button", parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = RoundedSprite(fill, Theme.goldLight, 7, 46, true);
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            img.raycastTarget = true;

            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.95f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            colors.fadeDuration = 0.06f;
            btn.colors = colors;

            RectTransform shade = Node("shade", rt);
            var shadeImg = shade.gameObject.AddComponent<Image>();
            shadeImg.sprite = RoundedSprite(new Color(dark.r, dark.g, dark.b, 0.9f), new Color(0f, 0f, 0f, 0f), 0, 40, false);
            shadeImg.type = Image.Type.Sliced;
            shadeImg.raycastTarget = false;
            shade.anchorMin = new Vector2(0f, 0f);
            shade.anchorMax = new Vector2(1f, 0.32f);
            shade.offsetMin = new Vector2(6f, 6f);
            shade.offsetMax = new Vector2(-6f, 0f);

            Text label = LabelShadowed(rt, T(text), fontSize, Theme.cream, TextAnchor.MiddleCenter, true);
            RectTransform lrt = (RectTransform)label.transform;
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = new Vector2(0f, 4f);

            var press = rt.gameObject.AddComponent<ButtonPress>();
            press.target = rt;

            result.go = rt.gameObject;
            result.rt = rt;
            result.button = btn;
            result.image = img;
            result.label = label;
            result.fill = fill;
            return result;
        }

        public static Image Icon(Transform parent, string name, Color color, Vector2 size)
        {
            RectTransform rt = Node(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = RoundedSprite(color, color, 0, (int)(size.x * 0.5f), true);
            img.type = Image.Type.Sliced;
            img.raycastTarget = false;
            rt.sizeDelta = size;
            return img;
        }

        public static void ErrorBanner(Transform parent, string message)
        {
            RectTransform rt = Node("error", parent);
            At(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000f, 300f));
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0.8f, 0.05f, 0.05f, 0.92f);
            Text label = Label(rt, message, 26, Color.white, TextAnchor.MiddleCenter, true);
            Stretch(label.rectTransform);
            rt.SetAsLastSibling();
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }

    public sealed class ButtonRef
    {
        public GameObject go;
        public RectTransform rt;
        public Button button;
        public Image image;
        public Text label;
        public Color fill;
    }

    public sealed class ButtonPress : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        public RectTransform target;
        private Vector3 _base = Vector3.one;

        private void Awake()
        {
            if (target == null) target = (RectTransform)transform;
            _base = target.localScale;
        }

        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
        {
            target.localScale = _base * 0.94f;
        }

        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData)
        {
            target.localScale = _base;
        }
    }
}
