using System;
using System.Collections.Generic;

namespace NewCq
{
    internal sealed class Grid
    {
        private readonly int width, height;
        private readonly byte[] walk;

        public int Width { get { return width; } }
        public int Height { get { return height; } }

        public static Grid FromBytes(byte[] bytes, string folder)
        {
            const int HeaderSize = 13;
            if (bytes.Length < HeaderSize)
                throw new InvalidOperationException("Missing grid header: " + folder);

            int height = BitConverter.ToInt32(bytes, 4);
            int width = BitConverter.ToInt32(bytes, 8);
            if (width <= 0 || height <= 0 || (long)width * height > bytes.Length - HeaderSize)
                throw new InvalidOperationException("Invalid grid dimensions: " + folder);

            byte[] mask = new byte[width * height];
            Buffer.BlockCopy(bytes, HeaderSize, mask, 0, mask.Length);
            return new Grid(width, height, mask);
        }

        public Grid(int width, int height, byte[] walk)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
            if (walk == null) throw new ArgumentNullException(nameof(walk));
            if ((long)width * height != walk.Length)
                throw new ArgumentException("Expected one byte per cell.", nameof(walk));
            this.width = width;
            this.height = height;
            this.walk = walk;
        }

        public bool Free(int x, int y)
        {
            return x >= 0 && x < width && y >= 0 && y < height && walk[y * width + x] != 0;
        }

        // Closest by Euclidean distance, or -1 if no cell is walkable.
        public int Nearest(int x, int y)
        {
            if (Free(x, y)) return y * width + x;
            int best = -1;
            double distance = double.PositiveInfinity;
            for (int i = 0; i < walk.Length; i++)
            {
                if (walk[i] == 0) continue;
                double dx = i % width - (double)x;
                double dy = i / width - (double)y;
                double d = dx * dx + dy * dy;
                if (d >= distance) continue;
                best = i;
                distance = d;
                if (d == 1) break;
            }
            return best;
        }

        // 手动移动和寻路共用通行规则。斜走时两侧都必须可走，避免穿过墙角。
        public bool CanStep(int x, int y, int dx, int dy)
        {
            if (dx < -1 || dx > 1 || dy < -1 || dy > 1) return false;
            if (dx == 0 && dy == 0) return false;
            if (!Free(x + dx, y + dy)) return false;
            if (dx == 0 || dy == 0) return true;
            return Free(x + dx, y) && Free(x, y + dy);
        }

        private long Estimate(int cell, int goal)
        {
            long dx = Math.Abs(cell % width - goal % width);
            long dy = Math.Abs(cell / width - goal / width);
            return 10 * Math.Max(dx, dy) + 4 * Math.Min(dx, dy);
        }

        public Queue<int> Path(int from, int to, System.Predicate<int> blocked = null)
        {
            if (from == to || from < 0 || to < 0 || from >= walk.Length || to >= walk.Length ||
                walk[from] == 0 || walk[to] == 0) return new Queue<int>();

            var open = new SortedSet<(long score, int cell)>();
            var cost = new Dictionary<int, long> { [from] = 0 };
            var parent = new Dictionary<int, int>();
            open.Add((Estimate(from, to), from));
            while (open.Count > 0)
            {
                var first = open.Min;
                open.Remove(first);
                int current = first.cell;
                if (current == to)
                {
                    var steps = new Stack<int>();
                    for (int i = to; i != from; i = parent[i]) steps.Push(i);
                    return new Queue<int>(steps);
                }

                int x = current % width, y = current / width;
                long g = cost[current];
                for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (!CanStep(x, y, dx, dy)) continue;
                    int nx = x + dx, ny = y + dy;
                    bool diagonal = dx != 0 && dy != 0;

                    int next = ny * width + nx;
                    if (next != to && blocked != null && blocked(next)) continue;
                    long candidate = g + (diagonal ? 14 : 10);
                    if (cost.TryGetValue(next, out long old))
                    {
                        if (candidate >= old) continue;
                        open.Remove((old + Estimate(next, to), next));
                    }
                    cost[next] = candidate;
                    parent[next] = current;
                    open.Add((candidate + Estimate(next, to), next));
                }
            }
            return new Queue<int>();
        }
    }
}
