namespace NewCq
{
    internal sealed class PlayerView : ActorView
    {
        public PlayerView(bool female)
            : base("Hero", attackHeight: 35, distanceDriven: true)
        {
            Bind(mob: false, female: female, self: true);
        }

        public PlayerView(ulong id)
            : base("NetworkPlayer_" + id, attackHeight: 35, distanceDriven: true)
        {
            Bind(mob: false);
        }
    }
}
