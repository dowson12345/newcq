using System.Collections.Generic;

namespace NewCq
{
    // Supplemental rules for effects not represented by the legacy magic/buff tables.
    internal sealed class SkillRules
    {
        public bool swordBonus;
        public bool groundFire;
        public bool push;
        public bool drain;
        public bool cure;
        public bool focus;
        public bool armor;
        public uint summonId;
        public int shieldHits;
        public const uint PoisonSource = 3007;

        static readonly Dictionary<int, SkillRules> rules = new Dictionary<int, SkillRules>
        {
            { 1006, new SkillRules { swordBonus = true } },
            { 1010, new SkillRules { shieldHits = 3 } },
            { 2007, new SkillRules { groundFire = true } },
            { 3004, new SkillRules { push = true } },
            { 3006, new SkillRules { armor = true } },
            { 3009, new SkillRules { focus = true } },
            { 3012, new SkillRules { summonId = 9960010 } },
            { 3013, new SkillRules { summonId = 9960005 } },
            { 3015, new SkillRules { drain = true } },
            { 3016, new SkillRules { cure = true } }
        };

        static readonly SkillRules defaults = new SkillRules();

        public static SkillRules Find(int id)
        {
            SkillRules result;
            if (rules.TryGetValue(id, out result))
            {
                return result;
            }
            return defaults;
        }
    }
}
