using UnityEngine;
using UnityEngine.UI;

namespace GateRush.UI
{
    /// <summary>Keeps a UI label glued to a point in the 3D world.</summary>
    public sealed class WorldLabel : MonoBehaviour
    {
        public Vector3 worldPosition;
        public Vector3 worldOffset = new Vector3(0f, 0.8f, 0f);
        public bool billboard = true;
        public Camera cam;

        /// <summary>When above zero the label is scaled so its text is this many world units
        /// tall: it shrinks with distance exactly like the panel it sits on, instead of
        /// floating over the field at a fixed pixel size.</summary>
        public float worldHeight;
        /// <summary>Pixel height of the text block at its own font size (usually the font size).</summary>
        public float referenceHeight = 78f;

        private RectTransform _rt;
        private Text _text;

        public Text Text { get { return _text; } }

        private void Awake()
        {
            _rt = (RectTransform)transform;
            _text = GetComponent<Text>();
        }

        private void LateUpdate()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) return;
            Vector3 anchor = worldPosition + worldOffset;
            Vector3 sp = cam.WorldToScreenPoint(anchor);
            if (sp.z <= 0.01f)
            {
                _rt.localScale = Vector3.zero;
                return;
            }
            _rt.position = new Vector3(sp.x, sp.y, 0f);

            if (worldHeight > 0f)
            {
                Vector3 above = cam.WorldToScreenPoint(anchor + Vector3.up * worldHeight);
                float pixels = Mathf.Abs(above.y - sp.y);
                float s = pixels / Mathf.Max(1f, referenceHeight);
                _rt.localScale = new Vector3(s, s, 1f);
            }
            else
            {
                _rt.localScale = Vector3.one;
            }
        }
    }
}
