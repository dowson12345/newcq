using System;

namespace NewCq
{
    internal sealed class SkillArea
    {
        readonly Grid grid;

        public SkillArea(Grid grid)
        {
            this.grid = grid;
        }

        public int X(int from, int to)
        {
            return to % grid.Width - from % grid.Width;
        }

        public int Y(int from, int to)
        {
            return to / grid.Width - from / grid.Width;
        }

        public int Distance(int from, int to)
        {
            int x = X(from, to);
            int y = Y(from, to);
            int width = Math.Abs(x);
            int height = Math.Abs(y);
            return Math.Max(width, height);
        }

        public bool Aligned(int from, int to)
        {
            int dx = X(from, to);
            int dy = Y(from, to);
            int width = Math.Abs(dx);
            int height = Math.Abs(dy);
            if (dx != 0 && dy != 0 && width != height)
            {
                return false;
            }
            int stepX = Math.Sign(dx);
            int stepY = Math.Sign(dy);
            while (from != to)
            {
                if (!grid.CanStep(from % grid.Width, from / grid.Width, stepX, stepY))
                {
                    return false;
                }
                from += stepX + stepY * grid.Width;
            }
            return true;
        }

        public bool Contains(int origin, int aim, int cell, SkillConfig row)
        {
            switch (row.shape)
            {
                case 1:
                case 2:
                case 3:
                case 23:
                    return InDirection(origin, aim, cell, row);
                case 4:
                case 5:
                case 13:
                    int radius = (int)Math.Sqrt(row.targets) / 2;
                    return Distance(aim, cell) <= radius;
                case 8:
                    int x = X(aim, cell);
                    int y = Y(aim, cell);
                    int horizontal = Math.Abs(x);
                    int vertical = Math.Abs(y);
                    return horizontal + vertical <= row.targets / 4;
                default:
                    return false;
            }
        }

        bool InDirection(int origin, int aim, int cell, SkillConfig row)
        {
            if (Distance(origin, cell) > row.range)
            {
                return false;
            }
            int x = X(origin, cell);
            int y = Y(origin, cell);
            int dx = X(origin, aim);
            int dy = Y(origin, aim);
            int dot = x * dx + y * dy;
            if (row.shape == 2)
            {
                return dot >= 0 && Aligned(origin, cell);
            }
            return dot > 0 && x * dy == y * dx && Aligned(origin, cell);
        }
    }
}
