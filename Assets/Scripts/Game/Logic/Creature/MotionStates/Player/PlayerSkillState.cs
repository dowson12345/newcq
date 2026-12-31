namespace NewCq
{
    internal sealed class PlayerSkillState : PlayerState
    {
        public override void OnEnter()
        {
            Actor?.FaceTarget();
            Behaviour.Play(2, Behaviour.Duration);
            Actor?.Cast(Behaviour.ActiveSkill);
        }

        public override void OnUpdate(float deltaTime) => UpdateSwing();
    }
}
