using UnityEngine;

namespace NewCq
{
    // 每格耗时固定，显示位置始终从本步起点插值，避免逐帧累加像素误差。
    internal struct GridMotion
    {
        public const float StepTime = 0.25f;
        Vector2 start;
        Vector2 target;
        float duration;
        float elapsed;

        public Vector2 Advance(Vector2 position, Vector2 destination, float deltaTime)
        {
            if (position == destination)
            {
                this = default(GridMotion);
                return destination;
            }

            if (duration == 0f || target != destination)
            {
                // 中途改道时从当前显示位置重新计算，联机跨格同步也按格距推进。
                if (duration > 0f) elapsed = 0f;
                start = position;
                target = destination;
                float columns = Mathf.Abs(target.x - start.x) / MapManager.CellWidth;
                float rows = Mathf.Abs(target.y - start.y) / MapManager.CellHeight;
                duration = Mathf.Max(columns, rows) * StepTime;
            }

            elapsed += deltaTime;
            if (elapsed < duration)
                return Vector2.Lerp(start, target, elapsed / duration);

            // 每帧最多提交一格，余下时间留给连续移动，避免低帧率下逐格丢时间。
            elapsed = Mathf.Min(elapsed - duration, StepTime);
            duration = 0f;
            return target;
        }
    }
}
