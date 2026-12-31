using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NewCq
{
    // World-space numbers outlive their victims, but never the map layer.
    internal sealed class DamageHud
    {
        const int Capacity = 64;
        readonly RectTransform layer;
        readonly Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        readonly List<Popup> active = new List<Popup>();
        readonly Stack<Text> pool = new Stack<Text>();
        int lane;

        struct Popup
        {
            public Text Label;
            public Vector2 Origin;
            public float Start, Drift, Duration;
        }

        public DamageHud(RectTransform layer) => this.layer = layer;

        Text Acquire()
        {
            if (pool.Count > 0) return pool.Pop();
            if (active.Count == Capacity)
            {
                var oldest = active[0].Label;
                active.RemoveAt(0);
                return oldest;
            }
            var label = new GameObject("Damage", typeof(RectTransform)).AddComponent<Text>();
            label.rectTransform.SetParent(layer, false);
            label.rectTransform.anchorMin = label.rectTransform.anchorMax = Vector2.up;
            label.rectTransform.sizeDelta = new Vector2(480, 56);
            label.raycastTarget = false;
            label.font = font;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.gameObject.AddComponent<Outline>().effectColor = Color.black;
            return label;
        }

        public void Show(Vector2 point, long amount, bool critical, bool self)
        {
            bool heal = amount < 0;
            var label = Acquire();
            label.text = heal ? "+" + (-(decimal)amount) : amount.ToString() + (critical ? "!" : "");
            label.fontSize = critical ? 32 : 24;
            label.color = heal ? new Color(.4f, 1, .5f) : critical ? new Color(1, .72f, .16f)
                : self ? new Color(1, .32f, .25f) : Color.white;
            label.gameObject.SetActive(true);
            label.transform.SetAsLastSibling();
            var popup = new Popup
            {
                Label = label, Start = Time.unscaledTime,
                Origin = new Vector2(point.x, 88 - point.y),
                Drift = heal ? 0 : (++lane % 2 == 0 ? 38 : -38),
                Duration = critical ? 1f : .85f
            };
            Animate(popup, 0);
            active.Add(popup);
        }

        static void Animate(Popup popup, float t)
        {
            var rect = popup.Label.rectTransform;
            rect.anchoredPosition = popup.Origin + new Vector2(popup.Drift * t, t * (144 - 88 * t));
            rect.localScale = Vector3.one * (1 + .35f * Mathf.Max(0, 1 - 4 * t));
            popup.Label.canvasRenderer.SetAlpha(Mathf.Clamp01((1 - t) * 3));
        }

        public void Tick(float now)
        {
            for (int i = active.Count - 1; i >= 0; --i)
            {
                var popup = active[i];
                float t = (now - popup.Start) / popup.Duration;
                if (t < 1) Animate(popup, t);
                else
                {
                    popup.Label.gameObject.SetActive(false);
                    pool.Push(popup.Label);
                    active.RemoveAt(i);
                }
            }
        }
    }
}
