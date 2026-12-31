using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NewCq
{
    internal sealed class WorldEffects
    {
        readonly RectTransform layer;
        readonly Texture2D burst = AssetMgr.Instance.LoadShared<Texture2D>(AssetMgr.WorldPath + "burstFx.png");
        readonly DamageHud damageHud;
        public SkillManager Skills { get; }
        const int MaxIdleFlashes = 16;
        readonly Stack<RawImage> idleFlashes = new Stack<RawImage>();
        readonly List<Flash> flashes = new List<Flash>();

        struct Flash { public RawImage image; public float start; }

        public WorldEffects(RectTransform layer)
        {
            this.layer = layer;
            damageHud = new DamageHud(layer);
            Skills = new SkillManager(layer, damageHud);
        }

        RawImage CreateFlash()
        {
            var image = new GameObject("Warp", typeof(RectTransform)).AddComponent<RawImage>();
            var rect = image.rectTransform;
            rect.SetParent(layer, false);
            rect.anchorMin = rect.anchorMax = Vector2.up;
            rect.sizeDelta = Vector2.one * 232;
            image.raycastTarget = false;
            return image;
        }

        public void Warp(Vector2 p)
        {
            var image = idleFlashes.Count > 0 ? idleFlashes.Pop() : CreateFlash();
            image.rectTransform.anchoredPosition = new Vector2(p.x, 32 - p.y);
            image.transform.SetAsLastSibling();
            image.gameObject.SetActive(true);
            image.canvasRenderer.SetAlpha(1);
            image.texture = burst;
            image.uvRect = new Rect(0, 0, .1f, .5f);
            image.color = new Color(.65f, .95f, 1);
            flashes.Add(new Flash { image = image, start = Time.unscaledTime });
        }

        public void Tick()
        {
            if (!layer) return;
            float now = Time.unscaledTime;
            for (int i = flashes.Count - 1; i >= 0; --i)
            {
                var f = flashes[i];
                float t = (now - f.start) / .55f;
                if (t >= 1)
                {
                    f.image.gameObject.SetActive(false);
                    if (idleFlashes.Count < MaxIdleFlashes) idleFlashes.Push(f.image);
                    else Object.Destroy(f.image.gameObject);
                    flashes.RemoveAt(i);
                    continue;
                }
                f.image.uvRect = new Rect(Mathf.Floor(t * 10) * .1f, 0, .1f, .5f);
                f.image.canvasRenderer.SetAlpha(1 - t * t);
            }
            Skills.OnUpdate(Time.time);
            damageHud.Tick(now);
        }
    }
}
