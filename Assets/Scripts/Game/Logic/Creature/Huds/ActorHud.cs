using UnityEngine;
using UnityEngine.UI;

namespace NewCq
{
    internal abstract class ActorHud
    {
        internal GameObject Root { get; }
        protected ActorHud(GameObject root) => Root = root;
    }

    internal abstract class HealthHud : ActorHud
    {
        protected readonly Image Bar;
        readonly RectTransform fill;
        readonly float width;
        float ratio = -1;

        protected HealthHud(GameObject root) : base(root)
        {
            fill = (RectTransform)root.transform.Find("Fill");
            Bar = fill.GetComponent<Image>();
            width = fill.sizeDelta.x;
            fill.pivot = new Vector2(0, .5f);
            fill.anchoredPosition -= Vector2.right * (width / 2);
        }

        public void Refresh(double hp, double max)
        {
            float next = hp > 0 && max > 0 ? Mathf.Clamp01((float)(hp / max)) : 0;
            if (ratio == next) return;
            ratio = next;
            Root.SetActive(next > 0);
            fill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width * next);
        }
    }
}
