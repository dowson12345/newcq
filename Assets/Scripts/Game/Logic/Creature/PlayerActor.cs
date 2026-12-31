using System;
using UnityEngine;

namespace NewCq
{
    internal sealed partial class PlayerActor : IDisposable, IPlayerActions
    {
        readonly MapManager map;
        readonly ActorView view;
        readonly ActorView.Factory views;
        readonly NetworkPlayerManager others;
        readonly Entry.EntrySession online;
        readonly WorldEffects effects;
        readonly PlayerGridMoveCtrl move;
        readonly PlayerMotion motion;
        OfflineEncounter encounter;

        public event Action StatusChanged;
        public SkillBar Skills => skills;
        public int Hp => hp;
        public int Mp => mp;
        public int? Kills => encounter == null ? (int?)null : kills;
        public int TargetHp => encounter?.Life ?? others?.Nearest(Position)?.Hp ?? 0;
        public string Notice => Time.time < noticeUntil ? notice : null;
        public MapManager Map => map;
        public string MapName => map.Name;
        int hp = LocalHero.MaxHp, mp = LocalHero.MaxMp, kills;
        float nextHud, noticeUntil;
        string notice;
        readonly SkillBar skills;
        bool disposed;
        public Vector2 Position => move.Position;
        public ActorEquipment Equipment { get; }

        public PlayerActor(World world, Entry.EnterMapRsp entry, Entry.Role role, Entry.EntrySession session)
        {
            map = world.Map;
            views = world.Views;
            skills = session == null ? (SkillBar)new OfflineSkills(role.Job) : new OnlineSkills();
            effects = world.Effects;
            others = world.Others;
            online = session;
            move = new PlayerGridMoveCtrl(map, entry, session);
            view = views.Hero(role.Sex == 2);
            motion = new PlayerMotion(this);
            Equipment = new ActorEquipment(role, session, view, skills);
        }


        public void Start(LocalSave local)
        {
            if (online != null) StartOnline();
            else StartOffline(local);
            Draw();
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Application.quitting -= Checkpoint;
            Application.focusChanged -= Focus;
            if (online != null) online.Updated -= Refresh;
            StatusChanged = null;
            encounter?.Dispose();
            motion.Dispose();
            view.Dispose();
            Checkpoint();
        }

        public double SkillTime => online == null ? Time.time : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d;

        void Notify(string text) { notice = text; noticeUntil = Time.time + 2; nextHud = 0; }

        public void ChangeEquipment(Gameplay.ItemState item)
        {
            if (disposed || !motion.CanAct || Equipment == null || !Equipment.Toggle(item)) return;
            if (online == null) { dirty = true; Checkpoint(); }
        }

        public void Tick(Vector2 axis)
        {
            if (disposed) return;
            if (pendingSlot >= 0 && (!motion.CanAct || !move.Moving))
            {
                int slot = pendingSlot;
                var target = pendingTarget;
                pendingSlot = -1;
                pendingTarget = null;
                if (motion.CanAct) Use(slot, target);
            }
            else if (CanControl) Controls(axis);
            if (online != null) motion.Tick(move.Moving, Time.time, Time.deltaTime);
            else TickOffline();
            Draw();
            if (Time.time >= nextHud)
            {
                nextHud = Time.time + .1f;
                StatusChanged?.Invoke();
            }
        }

        void IPlayerActions.Play(int clip, float duration) => view.Play(clip, duration);
        void IPlayerActions.Stop() => move.Stop();
        bool IPlayerActions.Chase(int slot) => encounter != null && encounter.Chase(slot);
        bool IPlayerActions.Valid(int slot) => encounter != null && encounter.Valid(slot);
        bool IPlayerActions.InRange(int slot) => encounter != null && encounter.InRange(slot);
        bool IPlayerActions.Step(bool hold)
        {
            if (encounter != null) return encounter.Step(hold);
            move.Tick(false);
            return move.Moving;
        }
        void IPlayerActions.TryStrike(int slot) => encounter.TryStrike(slot);
        void IPlayerActions.FaceTarget() => encounter?.FaceTarget();
        void IPlayerActions.Cast(uint id)
        {
            if (encounter != null) encounter.Cast(id);
            else effects.Skills.OnSkill(id, view, Business.LastHit is Gameplay.Hit hit ? others.ViewOf(hit.TargetId) : null, direction: move.Direction);
        }

        void Draw()
        {
            if (online == null) view.SetHealth(hp, LocalHero.MaxHp);
            motion.SetAlive(hp > 0);
            view.Draw(Position, move.Direction);
        }
    }
}
