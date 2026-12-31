namespace NewCq
{
    internal sealed class PlayerMoveState : PlayerState
    {
        public override void OnEnter() => Behaviour.Play(1);
        public override void OnUpdate(float deltaTime)
        {
            Advance(0);
            if (Behaviour.IsCurrent(this) && !Behaviour.Moving) Behaviour.ResumeMovement();
        }
    }
}
