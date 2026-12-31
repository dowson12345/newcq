using System;
using System.Collections.Generic;

namespace NewCq
{
    internal sealed class OfflineSkills : SkillBar
    {
        readonly PlayerStats stats;
        // Huolong GameConst.m_InitialAttackSpeed / m_InitialMagicSpeed，单位毫秒。
        readonly int defaultInterval;
        readonly int swordBonus;

        public float FocusUntil { get; set; }
        public int MaxTargets { get; private set; }
        public float NextAttack { get; private set; }

        public OfflineSkills(uint job, PlayerStats stats, Func<double> clock = null)
            : base(clock, GameTime)
        {
            defaultInterval = 850;
            if (job == 1)
            {
                defaultInterval = 600;
            }
            this.stats = stats;
            // 老表中职业为零的技能按职业编号段归类；各段首行为普攻。
            List<SkillConfig> learned = new List<SkillConfig>();
            IEnumerable<SkillConfig> skills = SkillConfig.All();
            foreach (SkillConfig row in skills)
            {
                int skillJob = row.job;
                if (skillJob == 0)
                {
                    skillJob = row.id / 1000;
                }
                if (row.level == 1 && skillJob == job)
                {
                    learned.Add(row);
                }
            }
            learned.Sort(CompareIds);
            if (learned.Count == 0)
            {
                throw new InvalidOperationException("Missing magic for job " + job);
            }
            int count = Math.Min(Capacity, learned.Count);
            for (int slot = 0; slot < count; slot++)
            {
                SkillConfig row = learned[slot];
                if (row.swordBonus)
                {
                    swordBonus = row.level;
                }
                slots[slot] = new SkillSlot((uint)row.id, row);
                MaxTargets = Math.Max(MaxTargets, row.targets);
            }
        }

        static double GameTime()
        {
            return UnityEngine.Time.time;
        }

        static int CompareIds(SkillConfig left, SkillConfig right)
        {
            return left.id.CompareTo(right.id);
        }

        // 普攻自带基础攻击；纯倍率技能也需要裸装基础值。
        int Power(float now)
        {
            SkillConfig basic = Row(0);
            int power = stats.Attack + basic.maxDamage + swordBonus;
            if (now < FocusUntil)
            {
                power *= 2;
            }
            return power;
        }

        public int Range(int slot)
        {
            SkillConfig row = Row(slot);
            return row.range;
        }

        public override bool NeedsTarget(int slot)
        {
            if (Row(slot) == null)
            {
                return false;
            }
            return base.NeedsTarget(slot);
        }

        protected override bool CanAfford(int slot)
        {
            SkillConfig row = Row(slot);
            return stats.Mp >= row.mana;
        }

        public bool Commit(int slot)
        {
            if (Check(slot) != null)
            {
                return false;
            }
            SkillConfig row = Row(slot);
            if (!stats.SpendMana(row.mana))
            {
                return false;
            }
            float now = (float)Now;
            int interval = row.intervalMs;
            if (interval <= 0)
            {
                interval = defaultInterval;
            }
            interval = Math.Max(interval, row.delayMs);
            NextAttack = now + interval * .001f;
            slots[slot].ReadyAt = now + row.cdMs * .001f;
            if (row.buffType == (int)BuffKind.HolyWord || row.success >= SkillDamage.RateUnit)
            {
                return true;
            }
            return RollSuccess(row.success);
        }

        static bool RollSuccess(int rate)
        {
            int roll = UnityEngine.Random.Range(0, SkillDamage.RateUnit);
            return roll < rate;
        }

        public SkillDamage Hit(int slot, int distance, MonsterConfig monster)
        {
            SkillConfig row = Row(slot);
            SkillConfig basic = Row(0);
            bool pierce = row.buffType == (int)BuffKind.Pierce;
            if (pierce && distance == 1)
            {
                row = basic;
            }
            int power = Power((float)Now);
            if (row == basic)
            {
                power -= basic.maxDamage;
            }
            int defense = 0;
            if (!pierce || distance <= 1)
            {
                defense = monster.defense;
            }
            return SkillDamage.Resolve(row, power, defense);
        }

        public SkillDamage Periodic(SkillConfig row)
        {
            int power = Power((float)Now);
            return SkillDamage.Periodic(row, power);
        }

        public SkillDamage Receive(MonsterConfig mob, SkillConfig shield, int armor)
        {
            return SkillDamage.MonsterAttack(mob, stats.Defense + armor, shield);
        }
    }
}
