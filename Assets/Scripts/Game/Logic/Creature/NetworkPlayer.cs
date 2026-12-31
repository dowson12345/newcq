using System;
using UnityEngine;

namespace NewCq
{
    internal sealed class NetworkPlayer : IDisposable
    {
        readonly ActorView view;
        GridMotion motion;
        Vector2 destination;
        int face;
        float attackUntil;

        public ulong Id { get; }
        public int Cell { get; private set; }
        public int Hp { get; private set; }
        internal ActorView View => view;
        internal Vector2 Position { get; private set; }

        internal NetworkPlayer(ulong id, ActorView view)
        {
            Id = id;
            this.view = view;
        }

        internal void Sync(int cell, Vector2 point, int direction, Gameplay.VitalState vitals)
        {
            Cell = cell;
            destination = point;
            face = direction & 7;
            if (Hp == 0)
            {
                motion = default(GridMotion);
                Position = point;
                attackUntil = 0;
            }
            Hp = (int)Math.Min(int.MaxValue, vitals?.Hp ?? 0);
            view.Visible = Hp > 0;
            view.SetHealth(vitals?.Hp ?? 0, vitals?.MaxHp ?? 0);
        }

        internal void Attack() => attackUntil = Time.time + .4f;

        internal void Tick()
        {
            if (Hp == 0) return;
            if (Time.time >= attackUntil) Position = motion.Advance(Position, destination, Time.deltaTime);
            int action = Time.time < attackUntil ? 2 : Position != destination ? 1 : 0;
            view.Draw(Position, face, action);
        }

        public void Dispose() => view.Dispose();
    }
}
