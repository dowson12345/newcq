namespace NewCq
{
    internal sealed class MonsterView : ActorView
    {
        public MonsterView(bool summon = false)
            : base(summon ? "Summon" : "Monster", attackHeight: 16, distanceDriven: summon)
        {
            Bind(mob: true);
        }
    }
}
