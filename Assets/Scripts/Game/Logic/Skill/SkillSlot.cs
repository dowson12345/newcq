namespace NewCq
{
    internal struct SkillSlot
    {
        public readonly uint Id;
        public readonly SkillConfig Row;
        public double ReadyAt;

        public SkillSlot(uint id, SkillConfig row, double readyAt = 0)
        {
            Id = id;
            Row = row;
            ReadyAt = readyAt;
        }
    }
}
