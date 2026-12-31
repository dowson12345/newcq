using System.Collections.Generic;
using UnityEngine;

namespace NewCq
{
    internal sealed class PlayerGridMoveCtrl
    {
        GridMotion motion;
        const int DirectionCount = 8;

        readonly MapManager map;
        readonly Entry.EntrySession online;
        Queue<int> route = new Queue<int>();
        float nextSendTime;

        // Cell 是已确认的逻辑格，Position 是逐帧移动的显示位置。
        public int Cell { get; private set; }
        public Vector2 Position { get; private set; }
        public int Direction { get; private set; } = 4;
        public bool Chasing { get; private set; }
        public bool Moving
        {
            get { return route.Count > 0 || Position != map.Point(Cell); }
        }

        public PlayerGridMoveCtrl(Entry.EnterMapRsp entry, Entry.EntrySession online)
        {
            map = World.Current.Map;
            this.online = online;
            int spawn = map.Grid.Nearest(entry.X, entry.Y);
            Warp(spawn);
        }

        public void Sync(Gameplay.PositionState own)
        {
            if (online == null || own.MapId != online.Map.MapId) return;
            if (!map.Grid.Free(own.X, own.Y)) return;

            // 联机时以服务端下发的格子和朝向为准，显示位置由 Tick 追上。
            Cell = own.X + own.Y * map.Width;
            Direction = (int)(own.Direction % DirectionCount);
        }

        public void Stop()
        {
            route.Clear();
            Chasing = false;
        }

        public void Warp(int cell)
        {
            Stop();
            motion = default(GridMotion);
            nextSendTime = 0f;
            Cell = cell;
            Position = map.Point(cell);
        }

        public void ControlMove(Vector2 axis)
        {
            float now = Time.time;
            if (now < nextSendTime || axis == Vector2.zero) return;

            if (Chasing || route.Count > 1)
                CancelAutoMove();
            if (Moving) return;

            // 输入向上为正，地图向下为正，转换时反转 Y 轴。
            Vector2 input = axis.normalized;
            int dx = Mathf.RoundToInt(input.x);
            int dy = -Mathf.RoundToInt(input.y);
            int x = Cell % map.Width;
            int y = Cell / map.Width;
            if (!map.Grid.CanStep(x, y, dx, dy)) return;

            // 相邻格已通过通行检查，离线时直接复用队列，不再执行 A*。
            int goal = Cell + dx + dy * map.Width;
            if (online == null)
                route.Enqueue(goal);
            else
            {
                SendMove(goal);
                nextSendTime = now + GridMotion.StepTime;
            }
        }

        public void CancelAutoMove()
        {
            // 手动接管时保留已经迈出的这一步，避免角色退回上一个格子。
            if (route.Count == 0 || Position == map.Point(Cell))
            {
                Stop();
                return;
            }

            int currentStep = route.Peek();
            Stop();
            route.Enqueue(currentStep);
        }

        public void Move(int goal)
        {
            Stop();
            if (goal < 0 || goal == Cell) return;

            if (online == null)
                route = map.Grid.Path(Cell, goal);
            else
                SendMove(goal);
        }

        void SendMove(int goal)
        {
            online.Command(seq => new Gameplay.MoveReq
            {
                Seq = seq,
                MapId = online.Map.MapId,
                X = goal % map.Width,
                Y = goal / map.Width,
                Direction = (uint)Facing(map.Point(goal) - Position)
            });
        }

        public void FinishCharge(int destination, int goal)
        {
            if (online != null) return;
            bool resume = Chasing;
            Warp(destination);
            Face(goal);
            if (resume) Chase(goal);
        }

        public void Chase(int goal)
        {
            Move(goal);
            Chasing = Cell == goal || route.Count > 0;
        }

        public bool InRange(int range)
        {
            return Chasing && route.Count <= range;
        }

        public bool Tick(bool hold)
        {
            // 攻击暂停时停在已确认的格子中心，不消耗剩余追击路径。
            bool followRoute = !hold && route.Count > 0;
            int targetCell = Cell;
            if (followRoute) targetCell = route.Peek();

            Vector2 target = map.Point(targetCell);
            if (online == null && Position != target)
                Direction = Facing(target - Position);
            Position = motion.Advance(Position, target, Time.deltaTime);

            // 只有离线路径到达下一格才通知调用方处理传送、存档等逻辑。
            if (!followRoute || Position != target) return false;
            Cell = route.Dequeue();
            return true;
        }

        public void Face(int goal)
        {
            Direction = Facing(map.Point(goal) - Position);
        }

        public static int Facing(Vector2 delta)
        {
            // 格子宽高不同，先换算成格距，再按正上方为 0、顺时针划分八方向。
            float x = delta.x / MapManager.CellWidth;
            float y = -delta.y / MapManager.CellHeight;
            float angle = Mathf.Atan2(x, y);
            int direction = Mathf.RoundToInt(angle * 4f / Mathf.PI);
            return (direction + DirectionCount) % DirectionCount;
        }
    }
}
