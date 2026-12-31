namespace NewCq
{
    internal sealed class MonsterAI
    {
        readonly SkillArea area;
        readonly PlayerBuffs buffs;

        public MonsterAI(SkillArea area, PlayerBuffs buffs)
        {
            this.area = area;
            this.buffs = buffs;
        }

        public bool TryAttack(Monster mob, int playerCell, float now)
        {
            if (mob.Life <= 0 || now < mob.NextHit || now < mob.Stunned)
            {
                return false;
            }
            if (buffs.Hidden(now))
            {
                return false;
            }
            if (area.Distance(playerCell, mob.Cell) > mob.Stats.range)
            {
                return false;
            }
            if (!area.Aligned(playerCell, mob.Cell))
            {
                return false;
            }
            mob.StartAttack();
            buffs.Receive(mob.Stats, now);
            return true;
        }
    }
}
