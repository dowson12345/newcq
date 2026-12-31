namespace NewCq
{
    internal sealed class PlayerIdleState : PlayerState
    {
        public override void OnEnter() => Behaviour.Play(0);
        public override void OnUpdate(float deltaTime)
        {
            Advance(0);
            if (Behaviour.IsCurrent(this) && Behaviour.Moving) Behaviour.ResumeMovement();
        }
    }
}
