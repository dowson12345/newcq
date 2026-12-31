namespace NewCq
{
    internal sealed class PlayerDeathState : PlayerState
    {
        public override bool CanAct => false;
        public override void OnEnter()
        {
            Actor?.Stop();
            Behaviour.Play(0, -1); // Freeze the idle pose until a death clip is available.
        }
        public override void OnUpdate(float deltaTime) { }
    }
}
