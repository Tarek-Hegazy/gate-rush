using UnityEngine;

namespace GateRush.UI
{
    public abstract class ScreenBase
    {
        public RectTransform Root { get; private set; }
        public bool Visible { get; private set; }

        public void Create(Transform parent, string name)
        {
            Root = UIFactory.Node(name, parent);
            UIFactory.Stretch(Root);
            try
            {
                Build();
            }
            catch (System.Exception e)
            {
                Debug.LogError("[GateRush] screen " + name + " failed: " + e);
                UIFactory.ErrorBanner(Root, name + ": " + e.Message);
            }
            Hide();
        }

        protected abstract void Build();

        public virtual void Show()
        {
            if (Root == null) return;
            Root.SetAsLastSibling();
            Root.gameObject.SetActive(true);
            Visible = true;
        }

        public virtual void Hide()
        {
            if (Root == null) return;
            Root.gameObject.SetActive(false);
            Visible = false;
        }
    }
}
