using System;
using UnityEngine;

namespace NewCq
{
    internal sealed class WorldLayer : IDisposable
    {
        readonly Canvas canvas;
        public RectTransform Content { get; }
        public bool Alive => canvas != null;

        public WorldLayer(string name, string contentName, Vector2 extent, int order, bool persistent)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Canvas));
            if (persistent) UnityEngine.Object.DontDestroyOnLoad(root);
            canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = Game.Instance.CameraMgr.GameCamera;
            canvas.sortingOrder = order;
            Content = new GameObject(contentName, typeof(RectTransform)).GetComponent<RectTransform>();
            Content.SetParent(root.transform, false);
            Content.anchorMin = Content.anchorMax = Content.pivot = Vector2.up;
            Content.sizeDelta = extent;
        }

        public void ApplyViewport(Vector2 origin, float scale)
        {
            if (canvas.scaleFactor != scale) canvas.scaleFactor = scale;
            Content.anchoredPosition = new Vector2(-origin.x, origin.y);
        }

        public void Dispose()
        {
            if (canvas != null) UnityEngine.Object.Destroy(canvas.gameObject);
        }
    }
}
