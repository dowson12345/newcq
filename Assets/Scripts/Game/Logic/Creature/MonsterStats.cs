using System;

namespace NewCq
{
    internal sealed class MonsterStats
    {
        readonly MonsterConfig config;
        SkillConfig poison;
        float poisonTick;
        float poisonEnd;

        public int Life { get; private set; }
        public float NextHit { get; private set; }
        public float Stunned { get; private set; }
        public float Flash { get; private set; }

        public MonsterStats(MonsterConfig config)
        {
            this.config = config;
        }

        public void Spawn()
        {
            Life = config.hp;
            poison = null;
            NextHit = 0;
            Stunned = 0;
            Flash = 0;
        }

        public void Summon(float now)
        {
            Spawn();
            NextHit = now + .2f;
        }

        public void Despawn()
        {
            Life = 0;
        }

        public void StartAttack(float now)
        {
            NextHit = now + config.intervalMs * .001f;
        }

        public void Stun(SkillConfig skill, float now)
        {
            Stunned = now + skill.buffMs * .001f;
        }

        public void TakeDamage(long amount, float now)
        {
            Flash = now + .12f;
            Life = (int)Math.Max(0L, Life - amount);
        }

        public void Poison(SkillConfig skill, float now)
        {
            if (skill.buffIntervalMs <= 0)
            {
                return;
            }
            poison = skill;
            poisonTick = now + skill.buffIntervalMs * .001f;
            poisonEnd = now + skill.buffMs * .001f;
        }

        public SkillConfig TickPoison(float now)
        {
            if (poison == null || now < poisonTick)
            {
                return null;
            }
            if (poisonTick > poisonEnd)
            {
                poison = null;
                return null;
            }
            poisonTick += poison.buffIntervalMs * .001f;
            return poison;
        }
    }
}
