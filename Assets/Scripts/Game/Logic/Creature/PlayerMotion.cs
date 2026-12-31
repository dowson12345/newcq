using System;
using GF;

namespace NewCq
{
    internal interface IPlayerActions
    {
        void Play(int clip, float duration);
        void Stop();
        bool Chase(int slot);
        bool Valid(int slot);
        bool InRange(int slot);
        bool Step(bool hold);
        void TryStrike(int slot);
        void FaceTarget();
        void Cast(uint id);
    }

    internal sealed class PlayerMotion : IDisposable
    {
        enum State { Idle, Move, Attack, PrepareSkill, Skill, Death }

        readonly FSM<PlayerMotion> fsm;
        internal bool Moving { get; private set; }
        internal readonly IPlayerActions Actor;
        internal float Duration { get; private set; }
        internal bool Finished => now >= started + Duration;
        float started;
        // 0 是默认普攻；退出准备态后不再持有待释放技能。
        int preparedSlot;
        public int PreparedSlot => fsm.curState is PlayerPrepareSkillState ? preparedSlot : 0;
        public uint ActiveSkill => fsm.curState is PlayerSkillState ? skillId : 0;
        uint skillId;
        float now;


        public bool CanAct => fsm.curState is PlayerState state && state.CanAct;
        public bool Swinging => fsm.curState is PlayerSkillState || fsm.curState is PlayerAttackState;
        public int Animation { get; private set; }

        internal void Play(int clip, float duration = 0)
        {
            Animation = clip;
            Actor?.Play(clip, duration);
        }

        internal void Step(bool hold)
        {
            if (Actor != null) Moving = Actor.Step(hold);
        }

        public PlayerMotion(IPlayerActions actor = null)
        {
            Actor = actor;
            fsm = new FSM<PlayerMotion>(this);
            fsm.AddState<PlayerIdleState>((int)State.Idle);
            fsm.AddState<PlayerMoveState>((int)State.Move);
            fsm.AddState<PlayerAttackState>((int)State.Attack);
            fsm.AddState<PlayerPrepareSkillState>((int)State.PrepareSkill);
            fsm.AddState<PlayerSkillState>((int)State.Skill);
            fsm.AddState<PlayerDeathState>((int)State.Death);
            fsm.Transition((int)State.Idle);
        }

        public void SetAlive(bool alive)
        {
            if (!alive) fsm.Transition((int)State.Death);
            else if (!CanAct) ResumeMovement();
        }

        public void PrepareSkill(int slot)
        {
            if (!CanAct) return;
            if (slot <= 0) { CancelPreparation(); return; }
            preparedSlot = slot;
            fsm.Play((int)State.PrepareSkill);
        }

        public void CancelPreparation()
        {
            if (PreparedSlot != 0) ResumeMovement();
        }

        public void ReleaseSkill(uint id, float time, float duration)
        {
            if (!CanAct) return;
            if (id == 0) { Attack(time, duration); return; }
            skillId = id;
            started = time;
            Duration = duration;
            fsm.Play((int)State.Skill);
        }

        public void Attack(float time, float duration)
        {
            if (!CanAct) return;
            started = time;
            Duration = duration;
            fsm.Play((int)State.Attack);
        }

        public void Tick(bool moving, float time, float deltaTime)
        {
            Moving = moving;
            now = time;
            fsm.OnUpdate(deltaTime);
        }

        internal bool IsCurrent(PlayerState state) => fsm.curState == state;
        internal void ResumeMovement() => fsm.Transition((int)(Moving ? State.Move : State.Idle));
        public void Dispose() => fsm.Dispose();
    }
}
