using System;
using System.Collections.Generic;
using NewCq.Gameplay;

namespace NewCq
{
    internal sealed class OnlineSkills : SkillBar
    {
        public OnlineSkills(Func<double> clock = null)
            : base(clock, ServerTime)
        {
        }

        static double ServerTime()
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            return now.ToUnixTimeMilliseconds() / 1000d;
        }

        public void Bind(IReadOnlyDictionary<uint, SkillState> learned)
        {
            Array.Clear(slots, 0, Capacity);
            List<uint> sorted = new List<uint>(learned.Keys);
            sorted.Sort();
            int slot = 1;
            foreach (uint id in sorted)
            {
                if (id % 1000 == 0)
                {
                    continue;
                }
                SkillState state = learned[id];
                SkillConfig row = SkillConfig.Find(id, (int)state.Level);
                if (row == null)
                {
                    row = SkillConfig.Find(id);
                }
                slots[slot] = new SkillSlot(id, row, state.ReadyMs / 1000d);
                slot++;
                if (slot == Capacity)
                {
                    break;
                }
            }
        }
    }
}
