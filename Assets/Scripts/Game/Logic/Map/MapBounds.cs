using UnityEngine;

namespace NewCq
{
    // 地图坐标以左上角为原点，向右、向下为正，单位为未缩放的地图像素。
    internal sealed class MapBounds
    {
        public const int TileSize = 1024;
        const float ReferenceWidth = 1100f;
        const float ReferenceHeight = 720f;
        const float MinScale = 0.5f;

        int screenWidth = -1;
        int screenHeight = -1;
        Vector2 viewSize;

        // 视口左上角在地图中的位置。地图小于视口时，留白会使对应坐标为负。
        public Vector2 Origin { get; private set; }
        public float Scale { get; private set; }

        public RectInt Follow(Vector2 pos, Vector2 extent, int width, int height)
        {
            // 移动只改变视口位置，分辨率变化时才需要重新换算视口尺寸。
            if (width != screenWidth || height != screenHeight)
                UpdateViewport(width, height);

            float left = GetOffset(pos.x, extent.x, viewSize.x);
            float top = GetOffset(pos.y, extent.y, viewSize.y);
            Origin = new Vector2(left, top);
            return GetVisibleTiles(extent);
        }

        public Vector2 ScreenToMap(Vector2 screen)
        {
            // Unity 屏幕原点在左下角。先翻转 Y 轴，再还原缩放并加上视口偏移。
            float x = screen.x / Scale;
            float y = (screenHeight - screen.y) / Scale;
            return Origin + new Vector2(x, y);
        }

        void UpdateViewport(int width, int height)
        {
            screenWidth = width;
            screenHeight = height;

            // 取较大的缩放比，保证视口宽高都不超过设计尺寸。
            float widthScale = width / ReferenceWidth;
            float heightScale = height / ReferenceHeight;
            Scale = Mathf.Max(MinScale, Mathf.Max(widthScale, heightScale));
            viewSize = new Vector2(width, height) / Scale;
        }

        internal static float GetOffset(float focus, float mapLength, float viewLength)
        {
            // 两个轴独立处理：地图较短的一轴居中，另一轴仍可正常跟随。
            float maxOffset = mapLength - viewLength;
            if (maxOffset <= 0f)
                return maxOffset * 0.5f;

            // 尽量让目标位于视口中心，抵达地图边缘后停止滚动。
            return Mathf.Clamp(focus - viewLength * 0.5f, 0f, maxOffset);
        }

        RectInt GetVisibleTiles(Vector2 extent)
        {
            // 先与地图求交，避免把小地图周围的留白换算成瓦片索引。
            Vector2 start = Vector2.Max(Origin, Vector2.zero);
            Vector2 end = Vector2.Min(Origin + viewSize, extent);

            // RectInt 包含起点、不包含终点。右边缘恰好在 1024 时只需第 0 列，
            // 超过 1024 后才需要第 1 列，因此起点向下取整，终点向上取整。
            Vector2Int min = Vector2Int.FloorToInt(start / TileSize);
            Vector2Int max = Vector2Int.CeilToInt(end / TileSize);
            return new RectInt(min, max - min);
        }
    }
}
