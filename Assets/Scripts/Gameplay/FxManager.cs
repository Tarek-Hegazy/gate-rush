using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GateRush.Data;
using GateRush.UI;
using GateRush.Util;

namespace GateRush.Gameplay
{
    /// <summary>Pooled sparks, rings, muzzle flashes, floating numbers and screen shake.</summary>
    public sealed class FxManager : MonoBehaviour
    {
        private sealed class Spark
        {
            public Transform t;
            public Vector3 vel;
            public float life;
            public float maxLife;
            public float size;
            public Material mat;
            public bool active;
        }

        private const int SparkPool = 220;

        public Camera Cam;
        public Canvas Canvas;
        public ThemeConfig Theme;
        public Font Font;
        public Transform WorldRoot;

        private readonly List<Spark> _sparks = new List<Spark>();
        private Mesh _cube;
        private int _cursor;

        private readonly Dictionary<int, Material> _matCache = new Dictionary<int, Material>();
        private readonly List<FloatingNumber> _numbers = new List<FloatingNumber>();

        private float _shakeAmount;
        private float _shakeTime;
        private float _shakeDuration;

        public void Init()
        {
            var probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _cube = probe.GetComponent<MeshFilter>().sharedMesh;
            Destroy(probe);

            for (int i = 0; i < SparkPool; i++)
            {
                var go = new GameObject("spark");
                go.transform.SetParent(WorldRoot, false);
                var mf = go.AddComponent<MeshFilter>();
                mf.sharedMesh = _cube;
                var mr = go.AddComponent<MeshRenderer>();
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
                go.SetActive(false);
                _sparks.Add(new Spark { t = go.transform, mat = null, active = false });
            }
        }

        private Material MatFor(Color c)
        {
            int key = ((int)(c.r * 255) << 16) | ((int)(c.g * 255) << 8) | (int)(c.b * 255);
            Material m;
            if (_matCache.TryGetValue(key, out m) && m != null) return m;
            m = Mats.Flat(c);
            _matCache[key] = m;
            return m;
        }

        public void Burst(Vector3 pos, Color color, int count, float power)
        {
            Material mat = MatFor(color);
            for (int i = 0; i < count; i++)
            {
                Spark s = _sparks[_cursor];
                _cursor = (_cursor + 1) % _sparks.Count;

                s.active = true;
                s.t.gameObject.SetActive(true);
                s.t.position = pos;
                float size = Random.Range(0.09f, 0.19f);
                s.size = size;
                s.t.localScale = Vector3.one * size;
                s.vel = new Vector3(Random.Range(-1f, 1f), Random.Range(0.4f, 1.6f), Random.Range(-0.7f, 0.9f)) * power;
                s.life = Random.Range(0.35f, 0.7f);
                s.maxLife = s.life;
                var mr = s.t.GetComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                s.mat = mat;
            }
        }

        public void MuzzleFlash(Vector3 pos)
        {
            Burst(pos, Theme.goldLight, 8, 2.2f);
            Burst(pos, Theme.cream, 4, 1.2f);
        }

        public void Shake(float amount, float duration)
        {
            _shakeAmount = Mathf.Max(_shakeAmount, amount);
            _shakeDuration = duration;
            _shakeTime = duration;
        }

        public void Float(Vector3 world, string text, Color color, int size, float rise)
        {
            var go = new GameObject("float", typeof(RectTransform));
            go.transform.SetParent(Canvas.transform, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(320f, 70f);
            var t = go.AddComponent<Text>();
            t.font = Font;
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.fontStyle = FontStyle.Bold;
            t.text = ArabicText.Shape(text);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;

            var shadowGo = new GameObject("shadow", typeof(RectTransform));
            shadowGo.transform.SetParent(go.transform, false);
            var srt = (RectTransform)shadowGo.transform;
            srt.sizeDelta = rt.sizeDelta;
            srt.anchoredPosition = new Vector2(2f, -2f);
            var st = shadowGo.AddComponent<Text>();
            st.font = Font;
            st.fontSize = size;
            st.alignment = TextAnchor.MiddleCenter;
            st.color = Theme.shadow;
            st.fontStyle = FontStyle.Bold;
            st.text = t.text;
            st.horizontalOverflow = HorizontalWrapMode.Overflow;
            st.verticalOverflow = VerticalWrapMode.Overflow;
            shadowGo.transform.SetAsFirstSibling();

            var lbl = go.AddComponent<WorldLabel>();
            lbl.cam = Cam;
            lbl.worldPosition = world;

            _numbers.Add(new FloatingNumber { go = go, rt = rt, label = lbl, life = 1.1f, maxLife = 1.1f, rise = rise });
        }

        private sealed class FloatingNumber
        {
            public GameObject go;
            public RectTransform rt;
            public WorldLabel label;
            public float life;
            public float maxLife;
            public float rise;
        }

        public Vector3 ShakeOffset()
        {
            if (_shakeTime <= 0f) return Vector3.zero;
            float k = _shakeTime / Mathf.Max(0.0001f, _shakeDuration);
            float amp = _shakeAmount * k * k;
            return new Vector3(Random.Range(-amp, amp), Random.Range(-amp, amp), 0f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (_shakeTime > 0f) _shakeTime -= dt;

            for (int i = 0; i < _sparks.Count; i++)
            {
                Spark s = _sparks[i];
                if (!s.active) continue;
                s.life -= dt;
                if (s.life <= 0f)
                {
                    s.active = false;
                    s.t.gameObject.SetActive(false);
                    continue;
                }
                s.vel += new Vector3(0f, -9f * dt, 0f);
                s.t.position += s.vel * dt;
                float k = s.life / s.maxLife;
                s.t.localScale = Vector3.one * (s.size * k);
                s.t.Rotate(0f, 240f * dt, 180f * dt);
            }

            for (int i = _numbers.Count - 1; i >= 0; i--)
            {
                FloatingNumber n = _numbers[i];
                n.life -= dt;
                if (n.go == null)
                {
                    _numbers.RemoveAt(i);
                    continue;
                }
                float k = 1f - Mathf.Clamp01(n.life / n.maxLife);
                n.label.worldOffset = new Vector3(0f, 0.9f + n.rise * k, 0f);
                var t = n.go.GetComponent<Text>();
                if (t != null)
                {
                    Color c = t.color;
                    c.a = n.life > 0.35f ? 1f : Mathf.Clamp01(n.life / 0.35f);
                    t.color = c;
                }
                float pop = k < 0.15f ? Mathf.Lerp(0.6f, 1.12f, k / 0.15f) : Mathf.Lerp(1.12f, 1f, (k - 0.15f) / 0.85f);
                n.go.transform.localScale = Vector3.one * pop;
                if (n.life <= 0f)
                {
                    Destroy(n.go);
                    _numbers.RemoveAt(i);
                }
            }
        }
    }
}
