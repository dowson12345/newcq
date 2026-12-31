using GF;

namespace NewCq
{
    internal abstract class PlayerState : BaseState<PlayerMotion>
    {
        protected IPlayerActions Actor => Behaviour.Actor;
        public virtual bool CanAct => true;
        public override void OnExit() { }

        protected void Advance(int slot)
        {
            bool ready = Actor != null && Actor.InRange(slot);
            Behaviour.Step(ready);
            if (ready) Actor.TryStrike(slot);
        }

        protected void UpdateSwing()
        {
            // Freeze interpolation as well as input until recovery ends.
            if (Behaviour.Finished) Behaviour.ResumeMovement();
        }
    }
}
