using System;

namespace NewCq
{
    // Slot zero is the normal attack. Cooldowns are per actor.
    internal abstract class SkillBar
    {
        public const int Capacity = 16;
        protected readonly SkillSlot[] slots = new SkillSlot[Capacity];
        readonly Func<double> clock;

        protected double Now
        {
            get
            {
                return clock();
            }
        }

        protected SkillBar(Func<double> clock)
        {
            this.clock = clock;
        }

        protected SkillBar(Func<double> clock, Func<double> defaultClock)
        {
            if (clock == null)
            {
                clock = defaultClock;
            }
            this.clock = clock;
        }

        public SkillConfig Row(int slot)
        {
            return slots[slot].Row;
        }

        public virtual bool NeedsTarget(int slot)
        {
            SkillConfig row = Row(slot);
            if (row != null && (row.selfOnly == 1 || row.damageType == 3))
            {
                return false;
            }
            return !Passive(slot);
        }

        public virtual bool Passive(int slot)
        {
            SkillConfig row = Row(slot);
            return row != null && row.damageType == 0 && row.monsterRate == 0 && row.maxDamage == 0 &&
                row.extraDamage == 0 && row.monsterExtra == 0 &&
                row.mana == 0 && row.cdMs == 0 && row.buffType != (int)BuffKind.Push;
        }

        public uint Id(int slot)
        {
            return slots[slot].Id;
        }

        public double Remaining(int slot)
        {
            double remaining = slots[slot].ReadyAt - Now;
            return Math.Max(0, remaining);
        }

        public string Check(int slot)
        {
            if ((uint)slot >= Capacity || (slot != 0 && slots[slot].Id == 0))
            {
                return "尚未学习技能";
            }
            if (Passive(slot))
            {
                SkillConfig row = Row(slot);
                return row.name + "为被动技能";
            }
            if (Remaining(slot) > 0)
            {
                return "技能冷却中";
            }
            if (!CanAfford(slot))
            {
                return "法力不足";
            }
            return null;
        }

        // Online resource checks belong to the server.
        protected virtual bool CanAfford(int slot)
        {
            return true;
        }
    }
}
