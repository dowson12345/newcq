using System;
using System.Collections.Generic;
using UnityEngine;

namespace NewCq
{
    internal sealed class ActorView : IDisposable
    {
        readonly RectTransform anchor;
        readonly ActorAppearance appearance;

        readonly Factory factory;
        bool disposed;
        readonly HealthHud hud;
        int previousAction = -1;
        float actionStart;
        float stride;
        bool drawn;
        readonly bool distanceDriven;
        // Huolong attack socket height relative to the foot anchor.
        public Vector2 AttackPoint => Position - Vector2.up * attackHeight;
        readonly float attackHeight;
        public Vector2 Position { get; private set; }
        public bool Showing => !disposed && anchor && anchor.gameObject.activeSelf;

        public bool Visible { set => anchor.gameObject.SetActive(value); }
        public void SetHealth(double hp, double max) => hud.Refresh(hp, max);
        public Color Tint { set => appearance.Tint(value); }
        public void SetEquipment(EquipPart slot, int appearanceId) => appearance.SetEquipment(slot, appearanceId);
        public void RemoveEquipment(EquipPart slot) => SetEquipment(slot, 0);

        internal sealed class Factory : IDisposable
        {
            internal readonly Transform Root;
            internal readonly HudManager Huds;

            public Factory(Transform root)
            {
                Root = root;
                Huds = new HudManager(root);
            }

            public ActorView Hero(bool female) => new ActorView(this, "Hero", Kind.Hero, female);
            public ActorView Remote(ulong id) => new ActorView(this, "NetworkPlayer_" + id, Kind.Remote);
            public ActorView Summon() => new ActorView(this, "Summon", Kind.Summon);
            public ActorView Monster() => new ActorView(this, "Monster", Kind.Monster);
            // Effects retain the original view and its last position. Only reuse Unity nodes.
            const int MaxIdle = 32;
            readonly Stack<ActorAppearance> idle = new();
            bool closed;

            internal ActorAppearance Rent()
            {
                if (closed) throw new ObjectDisposedException(nameof(Factory));
                return idle.Count > 0 ? idle.Pop() : new ActorAppearance(Root);
            }

            internal void Return(ActorAppearance appearance)
            {
                appearance.Reset();
                var anchor = appearance.Root;
                if (!anchor) return;
                anchor.gameObject.SetActive(false);
                if (closed || idle.Count >= MaxIdle) UnityEngine.Object.Destroy(anchor.gameObject);
                else idle.Push(appearance);
            }

            public void Dispose()
            {
                closed = true;
                Huds.Dispose();
                // The actors canvas owns the inactive nodes.
                idle.Clear();
            }
        }

        enum Kind { Hero, Remote, Monster, Summon }

        ActorView(Factory factory, string name, Kind kind, bool female = false)
        {
            distanceDriven = kind != Kind.Monster;
            this.factory = factory;
            appearance = factory.Rent();
            anchor = appearance.Root;
            anchor.name = name;
            anchor.SetAsLastSibling();
            anchor.anchoredPosition = Vector2.zero;
            bool mob = kind == Kind.Monster || kind == Kind.Summon;
            appearance.Init(mob, female);
            var manager = factory.Huds;
            attackHeight = mob ? 16 : 35;
            hud = mob ? manager.Monster(anchor) : manager.Player(anchor, kind == Kind.Hero);
            anchor.gameObject.SetActive(true);
        }

        float playDuration;
        public void Play(int action, float duration = 0)
        {
            previousAction = action;
            actionStart = Time.time;
            playDuration = duration;
        }

        int Frame(int count, float fps, int action)
        {
            if (distanceDriven && action == 1) return (int)(stride * count);
            float elapsed = Time.time - actionStart;
            if (playDuration < 0) return 0;
            if (playDuration > 0) return Mathf.Min(count - 1, (int)(elapsed * count / playDuration));
            return (int)(elapsed * fps) % count;
        }

        public void Draw(Vector2 pos, int face, int action)
        {
            if (previousAction != action) Play(action);
            Draw(pos, face);
        }

        public void Draw(Vector2 pos, int face)
        {
            int action = previousAction;
            // A full left/right cycle spans two cells, including diagonal steps.
            if (drawn && distanceDriven && action != 2 && playDuration >= 0)
            {
                Vector2 delta = pos - Position;
                float cells = Mathf.Max(Mathf.Abs(delta.x) / MapManager.CellWidth, Mathf.Abs(delta.y) / MapManager.CellHeight);
                if (cells > 0 && cells <= 1.001f)
                {
                    action = 1;
                    stride = Mathf.Repeat(stride + cells * .5f, 1f);
                }
                else if (action == 1) action = 0;
            }
            Position = pos;
            drawn = true;
            anchor.anchoredPosition = new Vector2(pos.x - 64, 66 - pos.y);
            var clip = appearance.ActionClip(action);
            int frame = Frame(clip?.count ?? 6, clip?.fps ?? (action == 0 ? 6 : 10), action);
            appearance.Draw(action, face, frame);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            factory.Huds.Free(anchor);
            factory.Return(appearance);
        }
    }
}
