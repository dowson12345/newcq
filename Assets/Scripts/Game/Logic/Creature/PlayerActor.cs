using System;
using UnityEngine;

namespace NewCq
{
    internal sealed partial class PlayerActor : IDisposable, IPlayerActions
    {
        readonly NetworkPlayerManager others;
        readonly Entry.EntrySession online;
        OfflineEncounter encounter;
        PlayerActorSave persistence;
        float nextHud;
        float noticeUntil;
        string notice;
        bool disposed;

        public event Action StatusChanged;
        public MapManager Map { get; }
        internal ActorView View { get; }
        internal PlayerGridMoveCtrl Move { get; }
        internal PlayerMotion Motion { get; }
        internal WorldEffects Effects { get; }
        public SkillBar Skills { get; }
        public PlayerStats Stats { get; } = new PlayerStats(LocalHero.MaxHp, LocalHero.MaxMp);
        public ActorEquipment Equipment { get; }
        public int Hp
        {
            get
            {
                return Stats.Hp;
            }
        }

        public int Mp
        {
            get
            {
                return Stats.Mp;
            }
        }

        public int? Kills
        {
            get
            {
                return encounter == null ? (int?)null : Stats.Kills;
            }
        }

        public string Notice
        {
            get
            {
                return Time.time < noticeUntil ? notice : null;
            }
        }

        public string MapName
        {
            get
            {
                return Map.Name;
            }
        }

        public Vector2 Position
        {
            get
            {
                return Move.Position;
            }
        }

        public int TargetHp
        {
            get
            {
                if (encounter != null)
                {
                    return encounter.Life;
                }
                NetworkPlayer target = NearestPlayer();
                return TargetLife(target);
            }
        }

        public PlayerActor(Entry.EnterMapRsp entry, Entry.Role role, Entry.EntrySession session)
        {
            Map = World.Current.Map;
            Effects = World.Current.Effects;
            others = World.Current.Others;
            online = session;
            if (session == null)
            {
                Skills = new OfflineSkills(role.Job, Stats);
            }
            else
            {
                Skills = new OnlineSkills();
            }
            Move = new PlayerGridMoveCtrl(entry, session);
            View = ActorViewFactory.Hero(role.Sex == 2);
            Motion = new PlayerMotion(this);
            Equipment = new ActorEquipment(role, session, View, Stats);
        }

        public void Start(LocalSave local)
        {
            if (online != null)
            {
                StartOnline();
            }
            else
            {
                encounter = new OfflineEncounter(this);
                if (local != null)
                {
                    persistence = new PlayerActorSave(local, Move, Stats);
                    persistence.Start(Equipment);
                }
            }
            Draw();
        }

        internal void MarkDirty()
        {
            if (persistence != null)
            {
                persistence.MarkDirty();
            }
        }

        internal void Checkpoint()
        {
            if (persistence != null)
            {
                persistence.Checkpoint();
            }
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }
            disposed = true;
            if (online != null)
            {
                online.Updated -= Refresh;
            }
            StatusChanged = null;
            if (encounter != null)
            {
                encounter.Dispose();
            }
            Motion.Dispose();
            View.Dispose();
            if (persistence != null)
            {
                persistence.Dispose();
            }
        }

        internal void Notify(string text)
        {
            notice = text;
            noticeUntil = Time.time + 2;
            nextHud = 0;
        }

        public void ChangeEquipment(Gameplay.ItemState item)
        {
            if (disposed || !Motion.CanAct || Equipment == null || !Equipment.Toggle(item))
            {
                return;
            }
            if (online == null)
            {
                MarkDirty();
                Checkpoint();
            }
        }

        public void Tick(Vector2 axis)
        {
            if (disposed)
            {
                return;
            }
            if (pendingSlot >= 0 && (!Motion.CanAct || !Move.Moving))
            {
                int slot = pendingSlot;
                NetworkPlayer target = pendingTarget;
                pendingSlot = -1;
                pendingTarget = null;
                if (Motion.CanAct)
                {
                    Use(slot, target);
                }
            }
            else if (CanControl)
            {
                Controls(axis);
            }
            if (online != null)
            {
                Motion.Tick(Move.Moving, Time.time, Time.deltaTime);
            }
            else
            {
                encounter.Tick();
                if (persistence != null)
                {
                    persistence.Tick();
                }
            }
            Draw();
            if (Time.time >= nextHud)
            {
                nextHud = Time.time + .1f;
                Action changed = StatusChanged;
                if (changed != null)
                {
                    changed.Invoke();
                }
            }
        }

        void IPlayerActions.Play(int clip, float duration)
        {
            View.Play(clip, duration);
        }

        void IPlayerActions.Stop()
        {
            Move.Stop();
        }

        bool IPlayerActions.Chase(int slot)
        {
            return encounter != null && encounter.Chase(slot);
        }

        bool IPlayerActions.Valid(int slot)
        {
            return encounter != null && encounter.Valid(slot);
        }

        bool IPlayerActions.InRange(int slot)
        {
            return encounter != null && encounter.InRange(slot);
        }

        bool IPlayerActions.Step(bool hold)
        {
            if (encounter != null)
            {
                return encounter.Step(hold);
            }
            Move.Tick(false);
            return Move.Moving;
        }
        void IPlayerActions.TryStrike(int slot)
        {
            encounter.TryStrike(slot);
        }

        void IPlayerActions.FaceTarget()
        {
            if (encounter != null)
            {
                encounter.FaceTarget();
            }
        }
        void IPlayerActions.Cast(uint id)
        {
            if (encounter != null)
            {
                encounter.Cast(id);
            }
            else
            {
                ActorView target = null;
                if (Business.LastHit is Gameplay.Hit hit)
                {
                    target = others.ViewOf(hit.TargetId);
                }
                Effects.Skills.OnSkill(id, View, target, direction: Move.Direction);
            }
        }

        void Draw()
        {
            if (online == null)
            {
                View.SetHealth(Hp, Stats.MaxHp);
            }
            Motion.SetAlive(Stats.Alive);
            View.Draw(Position, Move.Direction);
        }
    }
}
