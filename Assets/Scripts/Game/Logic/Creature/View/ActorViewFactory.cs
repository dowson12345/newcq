namespace NewCq
{
    internal static class ActorViewFactory
    {
        public static PlayerView Hero(bool female)
        {
            return new PlayerView(female);
        }

        public static PlayerView Remote(ulong id)
        {
            return new PlayerView(id);
        }

        public static MonsterView Monster(bool summon)
        {
            return new MonsterView(summon);
        }
    }
}
