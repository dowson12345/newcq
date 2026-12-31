using NewCq.Gameplay;

namespace NewCq
{
    internal static class SkillCommand
    {
        public static void Send(Entry.EntrySession session, uint id, NetworkPlayer target, int width)
        {
            if (id == 0)
                session.Command(seq => new AttackReq { Seq = seq, TargetId = target.Id });
            else
                session.Command(seq => new CastSkillReq {
                    Seq = seq, SkillId = id, TargetId = target.Id,
                    X = target.Cell % width, Y = target.Cell / width
                });
        }
    }
}
