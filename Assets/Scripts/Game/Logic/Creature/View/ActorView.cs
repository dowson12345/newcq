using System;
using UnityEngine;

namespace NewCq
{
    internal abstract class ActorView : IDisposable
    {
        readonly RectTransform anchor;
        readonly ActorAppearance appearance;

        readonly ActorAppearancePool appearances;
        readonly HudManager huds;
        bool disposed;
        HealthHud hud;
        int previousAction = -1;
        float actionStart;
        float stride;
        bool drawn;
        readonly bool distanceDriven;
        // Huolong attack socket height relative to the foot anchor.
        public Vector2 AttackPoint
        {
            get
            {
                return Position - Vector2.up * attackHeight;
            }
        }

        readonly float attackHeight;
        public Vector2 Position { get; private set; }
        public bool Showing
        {
            get
            {
                return !disposed && anchor && anchor.gameObject.activeSelf;
            }
        }

        public bool Visible
        {
            set
            {
                anchor.gameObject.SetActive(value);
            }
        }

        public void SetHealth(double hp, double max)
        {
            hud.Refresh(hp, max);
        }

        public Color Tint
        {
            set
            {
                appearance.Tint(value);
            }
        }

        public void SetEquipment(EquipPart slot, int appearanceId)
        {
            appearance.SetEquipment(slot, appearanceId);
        }

        public void RemoveEquipment(EquipPart slot)
        {
            SetEquipment(slot, 0);
        }

        protected ActorView(string name, float attackHeight, bool distanceDriven)
        {
            this.distanceDriven = distanceDriven;
            // Keep the original pools: World.Close clears Current before disposing actors.
            appearances = World.Current.Appearances;
            huds = World.Current.Huds;
            appearance = appearances.Rent();
            anchor = appearance.Root;
            this.attackHeight = attackHeight;
            anchor.name = name;
            anchor.SetAsLastSibling();
            anchor.anchoredPosition = Vector2.zero;
        }

        protected void Bind(bool mob, bool female = false, bool self = false)
        {
            try
            {
                appearance.Init(mob, female);
                if (mob)
                {
                    hud = huds.Monster(anchor);
                }
                else
                {
                    hud = huds.Player(anchor, self);
                }
                anchor.gameObject.SetActive(true);
            }
            catch
            {
                Dispose();
                throw;
            }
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
            if (distanceDriven && action == 1)
            {
                return (int)(stride * count);
            }
            float elapsed = Time.time - actionStart;
            if (playDuration < 0)
            {
                return 0;
            }
            if (playDuration > 0)
            {
                return Mathf.Min(count - 1, (int)(elapsed * count / playDuration));
            }
            return (int)(elapsed * fps) % count;
        }

        public void Draw(Vector2 pos, int face, int action)
        {
            if (previousAction != action)
            {
                Play(action);
            }
            Draw(pos, face);
        }

        public void Draw(Vector2 pos, int face)
        {
            int action = previousAction;
            // A full left/right cycle spans two cells, including diagonal steps.
            if (drawn && distanceDriven && action != 2 && playDuration >= 0)
            {
                Vector2 delta = pos - Position;
                float x = Mathf.Abs(delta.x) / MapManager.CellWidth;
                float y = Mathf.Abs(delta.y) / MapManager.CellHeight;
                float cells = Mathf.Max(x, y);
                if (cells > 0 && cells <= 1.001f)
                {
                    action = 1;
                    stride = Mathf.Repeat(stride + cells * .5f, 1f);
                }
                else if (action == 1)
                {
                    action = 0;
                }
            }
            Position = pos;
            drawn = true;
            anchor.anchoredPosition = new Vector2(pos.x - 64, 66 - pos.y);
            ActorAppearance.Clip clip = appearance.ActionClip(action);
            int count = 6;
            float fps = action == 0 ? 6 : 10;
            if (clip != null)
            {
                count = clip.count;
                fps = clip.fps;
            }
            int frame = Frame(count, fps, action);
            appearance.Draw(action, face, frame);
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }
            disposed = true;
            huds.Free(anchor);
            appearances.Return(appearance);
        }
    }
}
