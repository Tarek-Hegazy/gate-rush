using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;

namespace GateRush.UI
{
    /// <summary>Reusable Egyptian-styled widgets: gold frames, plaques, coin and gem badges, stars.</summary>
    public static class Decor
    {
        private static ThemeConfig T { get { return UIFactory.Theme; } }

        public static Image Frame(Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color inner, int radius)
        {
            Image outer = UIFactory.Panel(parent, "frame", T.gold, T.goldLight, 5, radius + 10, true);
            UIFactory.At(outer.rectTransform, anchor, pivot, pos, size);
            Image innerPanel = UIFactory.Panel(outer.transform, "inner", inner, T.goldDark, 4, radius, true);
            UIFactory.Stretch(innerPanel.rectTransform);
            innerPanel.rectTransform.offsetMin = new Vector2(7f, 7f);
            innerPanel.rectTransform.offsetMax = new Vector2(-7f, -7f);
            return innerPanel;
        }

        public static Text Plaque(Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, string text, int fontSize)
        {
            Image inner = Frame(parent, anchor, pivot, pos, size, T.deepBlue, 26);
            Text label = UIFactory.LabelShadowed(inner.transform, UIFactory.T(text), fontSize, T.goldLight, TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(label.rectTransform);
            return label;
        }

        public static Image Circle(Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, float diameter, Color fill, Color edge)
        {
            Image img = UIFactory.Panel(parent, "circle", fill, edge, 4, Mathf.RoundToInt(diameter * 0.5f), true);
            UIFactory.At(img.rectTransform, anchor, pivot, pos, new Vector2(diameter, diameter));
            return img;
        }

        /// <summary>Filled play triangle, so the home button reads as play instead of a rotated square.</summary>
        public static Sprite TriangleSprite(Color fill)
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color32[size * size];
            float h = size * 0.9f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float ny = Mathf.Abs(y - size * 0.5f) / (size * 0.5f);
                    float edge = size * 0.12f + (1f - ny) * h * 0.5f;
                    bool inside = x >= size * 0.5f - h * 0.28f && x <= size * 0.5f - h * 0.28f + edge;
                    Color c = fill;
                    c.a = inside ? 1f : 0f;
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        public static Sprite StarSprite(Color fill, Color edge)
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color32[size * size];
            Vector2[] poly = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float a = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
                float r = (i % 2 == 0) ? 62f : 26f;
                poly[i] = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x - size * 0.5f, y - size * 0.5f);
                    bool inside = PointInPoly(p, poly);
                    bool inner = PointInPoly(p, Shrink(poly, 0.76f));
                    Color c = inner ? fill : edge;
                    c.a = inside ? 1f : 0f;
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Vector2[] Shrink(Vector2[] poly, float k)
        {
            var outPoly = new Vector2[poly.Length];
            for (int i = 0; i < poly.Length; i++) outPoly[i] = poly[i] * k;
            return outPoly;
        }

        private static bool PointInPoly(Vector2 p, Vector2[] poly)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                    (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x))
                {
                    inside = !inside;
                }
            }
            return inside;
        }

        public static Image AddCoin(Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, float size)
        {
            Image coin = UIFactory.Panel(parent, "coin", T.gold, T.goldDark, 4, Mathf.RoundToInt(size * 0.5f), true);
            UIFactory.At(coin.rectTransform, anchor, pivot, pos, new Vector2(size, size));
            Image shine = UIFactory.Panel(coin.transform, "shine", new Color(1f, 1f, 1f, 0.55f), new Color(1f, 1f, 1f, 0f), 0, Mathf.RoundToInt(size * 0.22f), false);
            UIFactory.At(shine.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-size * 0.16f, size * 0.18f), new Vector2(size * 0.34f, size * 0.34f));
            return coin;
        }

        public static Image AddGem(Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, float size)
        {
            Image gem = UIFactory.Panel(parent, "gem", T.uiBlue, T.goldLight, 4, Mathf.RoundToInt(size * 0.28f), true);
            UIFactory.At(gem.rectTransform, anchor, pivot, pos, new Vector2(size, size));
            gem.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            return gem;
        }

        public static Image PlusBadge(Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, float size)
        {
            Image badge = UIFactory.Panel(parent, "plus", T.uiGreen, T.cream, 3, Mathf.RoundToInt(size * 0.32f), true);
            UIFactory.At(badge.rectTransform, anchor, pivot, pos, new Vector2(size, size));
            Text plus = UIFactory.Label(badge.transform, "+", 44, Color.white, TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(plus.rectTransform);
            return badge;
        }

        /// <summary>Full-screen vertical fade, so the real 3D scene stays visible under the UI.</summary>
        public static Image VerticalFade(Transform parent, string name, Color top, Color bottom)
        {
            RectTransform rt = UIFactory.Node(name, parent);
            UIFactory.Stretch(rt);
            var img = rt.gameObject.AddComponent<Image>();
            img.raycastTarget = false;

            const int height = 256;
            var tex = new Texture2D(2, height, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < height; y++)
            {
                Color c = Color.Lerp(bottom, top, y / (float)(height - 1));
                tex.SetPixel(0, y, c);
                tex.SetPixel(1, y, c);
            }
            tex.Apply();
            img.sprite = Sprite.Create(tex, new Rect(0, 0, 2, height), new Vector2(0.5f, 0.5f), 100f);
            img.type = Image.Type.Simple;
            img.color = Color.white;
            return img;
        }

        public static Image Dim(Transform parent)
        {
            RectTransform rt = UIFactory.Node("dim", parent);
            UIFactory.Stretch(rt);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0.02f, 0.05f, 0.12f, 0.84f);
            img.raycastTarget = true;
            return img;
        }
    }
}
