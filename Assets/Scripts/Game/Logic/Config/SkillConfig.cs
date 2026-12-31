using System.Collections.Generic;

namespace NewCq
{
    internal sealed class SkillConfig
    {
        public readonly int id;
        public readonly int level;
        public readonly string name;
        public readonly string resource;
        public readonly int required;
        public readonly int job;
        public readonly int minDamage;
        public readonly int maxDamage;
        public readonly int extraDamage;
        public readonly int monsterRate;
        public readonly int mana;
        public readonly int cdMs;
        public readonly int targets;
        public readonly int shape;
        public readonly int range;
        public readonly int damageType;
        public readonly int success;
        public readonly int mode;
        public readonly int intervalMs;
        public readonly int monsterExtra;
        public readonly int priority;
        public readonly int delayMs;
        public readonly int selfOnly;
        public readonly int buffType;
        public readonly int buffValue;
        public readonly int buffRate;
        public readonly int buffMs;
        public readonly int buffIntervalMs;
        public readonly int buffDurability;
        public readonly bool swordBonus;
        public readonly bool groundFire;
        public readonly bool push;
        public readonly bool drain;
        public readonly bool cure;
        public readonly bool focus;
        public readonly bool armor;
        public readonly uint summonId;
        public readonly int shieldHits;

        internal SkillConfig(Catalog.Row row)
        {
            id = row.id;
            level = row.level;
            name = row.name;
            resource = row.resource;
            required = row.required;
            job = row.job;
            minDamage = row.minDamage;
            maxDamage = row.maxDamage;
            extraDamage = row.extraDamage;
            monsterRate = row.monsterRate;
            mana = row.mana;
            cdMs = row.cdMs;
            targets = row.targets;
            shape = row.shape;
            range = row.range;
            damageType = row.damageType;
            success = row.success;
            mode = row.mode;
            intervalMs = row.intervalMs;
            monsterExtra = row.monsterExtra;
            priority = row.priority;
            delayMs = row.delayMs;
            selfOnly = row.selfOnly;
            buffType = row.buffType;
            buffValue = row.buffValue;
            buffRate = row.buffRate;
            buffMs = row.buffMs;
            buffIntervalMs = row.buffIntervalMs;
            buffDurability = row.buffDurability;
            SkillRules rules = SkillRules.Find(id);
            swordBonus = rules.swordBonus;
            groundFire = rules.groundFire;
            push = rules.push;
            drain = rules.drain;
            cure = rules.cure;
            focus = rules.focus;
            armor = rules.armor;
            summonId = rules.summonId;
            shieldHits = buffDurability > 0 ? buffDurability : rules.shieldHits;
        }

        public static SkillConfig PoisonSource
        {
            get
            {
                return Find(SkillRules.PoisonSource);
            }
        }

        static readonly Dictionary<Catalog.Row, SkillConfig> cache = new Dictionary<Catalog.Row, SkillConfig>();

        static SkillConfig Read(Catalog.Row row)
        {
            if (row == null)
            {
                return null;
            }
            SkillConfig config;
            if (!cache.TryGetValue(row, out config))
            {
                config = new SkillConfig(row);
                cache.Add(row, config);
            }
            return config;
        }

        public static SkillConfig Find(uint id, int level = 1)
        {
            Catalog.Row row = Catalog.Find("magic", id, level);
            return Read(row);
        }

        public static IEnumerable<SkillConfig> All()
        {
            IEnumerable<Catalog.Row> rows = Catalog.All("magic");
            foreach (Catalog.Row row in rows)
            {
                yield return Read(row);
            }
        }
    }
}
