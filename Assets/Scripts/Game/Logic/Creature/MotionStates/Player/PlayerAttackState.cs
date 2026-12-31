namespace NewCq
{
    internal sealed class PlayerAttackState : PlayerState
    {
        public override void OnEnter()
        {
            Actor?.FaceTarget();
            Behaviour.Play(2, Behaviour.Duration);
        }

        public override void OnUpdate(float deltaTime) => UpdateSwing();
    }
}
