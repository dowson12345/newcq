using UnityEngine;

namespace NewCq
{
    internal sealed class Monster
    {
        readonly MonsterStats combat;

        public MonsterView View { get; }
        public MonsterConfig Stats { get; }
        public int Cell { get; set; }

        public int Life
        {
            get
            {
                return combat.Life;
            }
        }

        public float NextHit
        {
            get
            {
                return combat.NextHit;
            }
        }

        public float Stunned
        {
            get
            {
                return combat.Stunned;
            }
        }

        public float Flash
        {
            get
            {
                return combat.Flash;
            }
        }

        public Monster(MonsterConfig stats, bool summon = false)
        {
            Stats = stats;
            combat = new MonsterStats(stats);
            View = ActorViewFactory.Monster(summon);
            if (summon)
            {
                combat.Summon(Time.time);
                View.SetHealth(Life, stats.hp);
            }
        }

        public void Spawn(int cell)
        {
            Cell = cell;
            combat.Spawn();
        }

        public void Despawn()
        {
            combat.Despawn();
        }

        public void StartAttack()
        {
            combat.StartAttack(Time.time);
        }

        public void Stun(SkillConfig skill)
        {
            combat.Stun(skill, Time.time);
        }

        public void TakeDamage(SkillDamage damage)
        {
            combat.TakeDamage(damage.Amount, Time.time);
        }

        public void Poison(SkillConfig skill)
        {
            combat.Poison(skill, Time.time);
        }

        public SkillConfig TickPoison()
        {
            return combat.TickPoison(Time.time);
        }
    }
}
