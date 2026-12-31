namespace NewCq
{
    internal sealed class PlayerPrepareSkillState : PlayerState
    {
        public override void OnEnter()
        {
            if (Actor != null && !Actor.Chase(Behaviour.PreparedSlot))
            {
                Behaviour.CancelPreparation();
                return;
            }
            Behaviour.Play(Behaviour.Moving ? 1 : 0);
        }

        public override void OnUpdate(float deltaTime)
        {
            int slot = Behaviour.PreparedSlot;
            if (Actor != null && !Actor.Valid(slot))
            {
                Behaviour.CancelPreparation();
                return;
            }
            Advance(slot);
            if (Behaviour.PreparedSlot == 0) return;
            int clip = Behaviour.Moving ? 1 : 0;
            if (Behaviour.Animation != clip) Behaviour.Play(clip);
        }
    }
}
