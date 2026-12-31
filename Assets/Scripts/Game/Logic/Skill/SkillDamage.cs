using System;

namespace NewCq
{
    // 联机只显示服务端结果，离线使用技能、装备和怪物表的数值。
    internal readonly struct SkillDamage
    {
        public const int RateUnit = 10000;
        public readonly uint SkillId;
        public readonly long Amount;
        public readonly bool Critical;

        SkillDamage(uint skillId, long amount, bool critical = false)
        {
            SkillId = skillId;
            Amount = amount;
            Critical = critical;
        }

        public static SkillDamage FromServer(Gameplay.Hit hit)
        {
            return new SkillDamage(hit.SkillId, hit.Damage, hit.Critical);
        }

        public static SkillDamage MonsterAttack(MonsterConfig mob, int defense, SkillConfig shield)
        {
            long amount = Math.Max(0, mob.attack - defense);
            if (shield != null && shield.buffType == (int)BuffKind.Shield)
            {
                amount = 0;
            }
            else if (shield != null)
            {
                amount = Math.Max(0L, amount + amount * shield.buffRate / RateUnit - shield.buffValue);
            }
            return new SkillDamage(0, amount);
        }

        public static SkillDamage Resolve(SkillConfig row, int attack, int defense)
        {
            int roll = UnityEngine.Random.Range(row.minDamage, row.maxDamage + 1);
            long power = (long)attack * row.monsterRate / RateUnit + row.extraDamage + row.monsterExtra + roll;
            long amount = Math.Max(0L, power - defense);
            return new SkillDamage((uint)row.id, amount);
        }

        public static SkillDamage Execute(SkillConfig row, int life)
        {
            return new SkillDamage((uint)row.id, life);
        }

        public static SkillDamage Periodic(SkillConfig row, int attack)
        {
            int rate = row.buffRate;
            // 治疗说明按秒给出系数，表内每 500ms 跳一次。
            if (row.buffType == (int)BuffKind.Heal && rate == 0)
            {
                rate = (600 + 200 * row.level) * row.buffIntervalMs / 1000;
            }
            long amount = Math.Max(1L, (long)attack * rate / RateUnit + row.buffValue);
            return new SkillDamage((uint)row.id, amount);
        }
    }
}
