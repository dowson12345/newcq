using System;
using System.Collections.Generic;
using NewCq.Gameplay;

namespace NewCq
{
    // Slot zero is the normal attack. Cooldowns are per actor.
    internal abstract class SkillBar
    {
        public const int Capacity = 16;
        protected readonly uint[] ids = new uint[Capacity];
        protected readonly double[] ready = new double[Capacity];
        public virtual Catalog.Row Row(int slot) => Catalog.Find("magic", ids[slot], 1);
        public virtual bool NeedsTarget(int slot) => Row(slot)?.selfOnly != 1 && Row(slot)?.damageType != 3 && !Passive(slot);
        public virtual bool Passive(int slot)
        {
            var row = Row(slot);
            return row != null && row.damageType == 0 && row.monsterRate == 0 && row.maxDamage == 0 &&
                row.extraDamage == 0 && row.monsterExtra == 0 &&
                row.mana == 0 && row.cdMs == 0 && row.buffType != (int)BuffKind.Push;
        }
        public uint Id(int slot) => ids[slot];
        public double Remaining(int slot, double now) => Math.Max(0, ready[slot] - now);

        public string Check(int slot, double now, int mp)
        {
            if ((uint)slot >= ids.Length || (slot != 0 && ids[slot] == 0)) return "尚未学习技能";
            if (Passive(slot)) return Row(slot).name + "为被动技能";
            if (Remaining(slot, now) > 0) return "技能冷却中";
            return mp < Cost(slot) ? "法力不足" : null;
        }

        // Online resource checks belong to the server.
        protected virtual int Cost(int slot) => 0;
    }

    internal sealed class OnlineSkills : SkillBar
    {
        readonly Catalog.Row[] rows = new Catalog.Row[Capacity];
        public override Catalog.Row Row(int slot) => rows[slot];
        public void Bind(IReadOnlyDictionary<uint, SkillState> learned)
        {
            Array.Clear(rows, 0, rows.Length);
            Array.Clear(ids, 0, ids.Length);
            Array.Clear(ready, 0, ready.Length);
            var sorted = new List<uint>(learned.Keys);
            sorted.Sort();
            int slot = 1;
            foreach (uint id in sorted)
            {
                if (id % 1000 == 0) continue;
                rows[slot] = Catalog.Find("magic", id, (int)learned[id].Level) ?? Catalog.Find("magic", id, 1);
                ids[slot] = id;
                ready[slot] = learned[id].ReadyMs / 1000d;
                if (++slot == ids.Length) break;
            }
        }
    }
}
