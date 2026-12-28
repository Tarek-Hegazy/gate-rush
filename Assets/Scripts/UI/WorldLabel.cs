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
            Vector3 sp = cam.WorldToScreenPoint(worldPosition + worldOffset);
            if (sp.z < 0f)
            {
                _rt.localScale = Vector3.zero;
                return;
            }
            _rt.localScale = Vector3.one;
            _rt.position = new Vector3(sp.x, sp.y, 0f);
        }
    }
}
