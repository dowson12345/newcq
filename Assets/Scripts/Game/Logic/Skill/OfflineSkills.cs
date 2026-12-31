using System;
using System.Linq;

namespace NewCq
{
    // magicbuff 表的状态类型，不依赖具体技能编号。
    internal enum BuffKind { Stun = 6, Enhance = 7, MagicShield = 12, HolyWord = 13, Hide = 14, Pierce = 15, Push = 17, Poison = 18, Heal = 28, Shield = 36 }

    internal sealed class OfflineSkills : SkillBar
    {
        readonly Catalog.Row[] rows;
        // Huolong GameConst.m_InitialAttackSpeed / m_InitialMagicSpeed，单位毫秒。
        readonly int defaultInterval;
        readonly int swordBonus;
        int attack, defense;
        public float FocusUntil { get; set; }
        // 普攻自带基础攻击；纯倍率技能也需要裸装基础值。
        int Power(float now) => (attack + Row(0).maxDamage + swordBonus) * (now < FocusUntil ? 2 : 1);
        public int MaxTargets { get; private set; }
        public float NextAttack { get; private set; }
        public override Catalog.Row Row(int slot) => rows[slot];
        public int Range(int slot) => Row(slot).range;
        public override bool NeedsTarget(int slot) => Row(slot) != null && base.NeedsTarget(slot);
        public OfflineSkills(uint job)
        {
            defaultInterval = job == 1 ? 600 : 850;
            rows = new Catalog.Row[ids.Length];
            // 老表中职业为零的技能按职业编号段归类；各段首行为普攻。
            var learned = Catalog.All("magic").Where(r => r.level == 1 &&
                (r.job == 0 ? r.id / 1000 : r.job) == job).OrderBy(r => r.id);
            int slot = 0;
            foreach (var row in learned)
            {
                if (slot == ids.Length) break;
                if (row.id == 1006) swordBonus = row.level;
                ids[slot] = (uint)row.id;
                rows[slot++] = row;
                MaxTargets = Math.Max(MaxTargets, row.targets);
            }
            if (slot == 0) throw new InvalidOperationException("Missing magic for job " + job);
        }

        public void SetEquipment(int attack, int defense)
        {
            this.attack = Math.Max(0, attack);
            this.defense = Math.Max(0, defense);
        }

        protected override int Cost(int slot) => Row(slot).mana;

        public bool Commit(int slot, float now, ref int mp)
        {
            var row = Row(slot);
            mp -= Cost(slot);
            NextAttack = now + Math.Max(row.intervalMs > 0 ? row.intervalMs : defaultInterval, row.delayMs) * .001f;
            ready[slot] = now + row.cdMs * .001f;
            return row.buffType == (int)BuffKind.HolyWord || row.success >= SkillDamage.RateUnit ||
                RollSuccess(row.success);
        }

        static bool RollSuccess(int rate) => UnityEngine.Random.Range(0, SkillDamage.RateUnit) < rate;

        public SkillDamage Hit(int slot, int distance, Catalog.Row monster)
        {
            var row = Row(slot);
            bool pierce = row.buffType == (int)BuffKind.Pierce;
            if (pierce && distance == 1) row = Row(0);
            int power = Power(UnityEngine.Time.time);
            if (row == Row(0)) power -= Row(0).maxDamage;
            return SkillDamage.Resolve(row, power, pierce && distance > 1 ? 0 : monster.defense);
        }

        public SkillDamage Periodic(Catalog.Row row) => SkillDamage.Periodic(row, Power(UnityEngine.Time.time));
        public SkillDamage Receive(Catalog.Row mob, Catalog.Row shield, int armor) => SkillDamage.MonsterAttack(mob, defense + armor, shield);
    }
}
