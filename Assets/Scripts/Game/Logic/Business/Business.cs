using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using NewCq.Gameplay;
using ProtoBuf;

namespace NewCq
{
    // Single-threaded live view. Treat the protobuf rows as read-only.
    public sealed class BusinessTable<TKey, TRow> where TRow : class
    {
        readonly Dictionary<TKey, TRow> rows = new Dictionary<TKey, TRow>();
        readonly Func<TRow, TKey> key;
        readonly Func<TRow, bool> valid;
        public IReadOnlyDictionary<TKey, TRow> Rows { get; private set; }
        public ulong Revision { get; private set; }

        internal BusinessTable(Func<TRow, TKey> key, Func<TRow, bool> valid)
        {
            this.key = key;
            this.valid = valid;
            Rows = new ReadOnlyDictionary<TKey, TRow>(rows);
        }

        internal void Clear() { rows.Clear(); Revision = 0; }

        // Validate the entire batch before touching live data. Only inventory needs
        // a prospective copy (slot uniqueness); movement is O(changes), not O(scene).
        internal bool Apply(ulong revision, bool full, List<TRow> changes, List<TKey> removed,
            Func<Dictionary<TKey, TRow>, bool> validateFinal = null)
        {
            if (revision <= Revision || (full && removed.Count != 0)) return false;
            if (!full && (Revision == 0 || revision != Revision + 1)) return false;
            var seen = new HashSet<TKey>();
            foreach (var id in removed)
                if (id.Equals(default(TKey)) || !seen.Add(id)) return false;
            foreach (var row in changes)
            {
                if (row == null || !valid(row)) return false;
                var id = key(row);
                if (id.Equals(default(TKey)) || !seen.Add(id)) return false;
            }
            if (validateFinal != null)
            {
                var next = full ? new Dictionary<TKey, TRow>() : new Dictionary<TKey, TRow>(rows);
                foreach (var id in removed) next.Remove(id);
                foreach (var row in changes) next[key(row)] = row;
                if (!validateFinal(next)) return false;
            }
            if (full) rows.Clear();
            foreach (var id in removed) rows.Remove(id);
            foreach (var row in changes) rows[key(row)] = row;
            Revision = revision;
            return true;
        }
    }

    // Dispatch and query on the same thread. Reset between roles/connections.
    public static class Business
    {
        public static readonly BusinessTable<ulong, ItemState> Inventory =
            new BusinessTable<ulong, ItemState>(x => x.Id, x => x.TemplateId != 0 && x.Count != 0 && (x.EquipSlot == 0 || x.Count == 1));
        public static readonly BusinessTable<uint, TaskState> Tasks =
            new BusinessTable<uint, TaskState>(x => x.Id, x => x.Status >= 1 && x.Status <= 4);
        public static readonly BusinessTable<ulong, DropState> Drops =
            new BusinessTable<ulong, DropState>(x => x.Id, x => x.MapId != 0 && x.TemplateId != 0 && x.Count != 0);
        public static readonly BusinessTable<uint, SkillState> Skills =
            new BusinessTable<uint, SkillState>(x => x.Id, x => x.Level != 0);
        public static readonly BusinessTable<ulong, PositionState> Positions =
            new BusinessTable<ulong, PositionState>(x => x.Id, x => x.MapId != 0 && x.Direction < 8);
        public static readonly BusinessTable<ulong, VitalState> Vitals =
            new BusinessTable<ulong, VitalState>(x => x.Id, x => x.MaxHp != 0 && x.Hp <= x.MaxHp && x.Mp <= x.MaxMp);

        static readonly Dictionary<ulong, ItemState> bag = new Dictionary<ulong, ItemState>();
        static readonly Dictionary<uint, ItemState> equipment = new Dictionary<uint, ItemState>();
        public static readonly IReadOnlyDictionary<ulong, ItemState> Bag = new ReadOnlyDictionary<ulong, ItemState>(bag);
        public static readonly IReadOnlyDictionary<uint, ItemState> Equipment = new ReadOnlyDictionary<uint, ItemState>(equipment);
        public static Hit LastHit { get; private set; }
        public static ActionRsp LastResponse { get; private set; }

        public static void Reset()
        {
            Inventory.Clear(); bag.Clear(); equipment.Clear(); Tasks.Clear(); Drops.Clear();
            Skills.Clear(); Positions.Clear(); Vitals.Clear(); LastHit = null; LastResponse = null;
        }

        static bool UniqueSlots(Dictionary<ulong, ItemState> items)
        {
            var slots = new HashSet<uint>();
            foreach (var item in items.Values)
                if (item.EquipSlot != 0 && !slots.Add(item.EquipSlot)) return false;
            return true;
        }

        static bool Apply(InventoryPush p)
        {
            if (!Inventory.Apply(p.Revision, p.Full, p.Items, p.Removed, UniqueSlots)) return false;
            bag.Clear(); equipment.Clear();
            foreach (var item in Inventory.Rows.Values)
                if (item.EquipSlot == 0) bag.Add(item.Id, item);
                else equipment.Add(item.EquipSlot, item);
            return true;
        }

        static bool Apply(CombatPush p)
        {
            if (p.Hit != null && !p.Actors.Exists(a => a.Id == p.Hit.TargetId)) return false;
            if (!Vitals.Apply(p.Revision, p.Full, p.Actors, p.Removed)) return false;
            LastHit = p.Hit;
            return true;
        }

        static T Read<T>(MemoryStream pb) where T : class
        {
            var value = Serializer.Deserialize<T>(pb);
            if (value == null || pb.Position != pb.Length) throw new InvalidDataException();
            return value;
        }

        // The caller owns the stream. A valid ActionRsp is handled even on rejection.
        public static bool Receive(string name, MemoryStream pb)
        {
            if (pb == null || !pb.CanRead || pb.Position >= pb.Length || pb.Length - pb.Position > 131072) return false;
            try
            {
                switch (name)
                {
                    case nameof(ActionRsp):
                        var reply = Read<ActionRsp>(pb);
                        if (reply.Seq == 0) return false;
                        LastResponse = reply;
                        return true;
                    case nameof(InventoryPush): return Apply(Read<InventoryPush>(pb));
                    case nameof(CombatPush): return Apply(Read<CombatPush>(pb));
                    case nameof(TaskPush):
                        var t = Read<TaskPush>(pb);
                        return Tasks.Apply(t.Revision, t.Full, t.Tasks, t.Removed);
                    case nameof(DropPush):
                        var d = Read<DropPush>(pb);
                        return Drops.Apply(d.Revision, d.Full, d.Drops, d.Removed);
                    case nameof(SkillPush):
                        var s = Read<SkillPush>(pb);
                        return Skills.Apply(s.Revision, s.Full, s.Skills, s.Removed);
                    case nameof(MovePush):
                        var m = Read<MovePush>(pb);
                        return Positions.Apply(m.Revision, m.Full, m.Actors, m.Removed);
                    default: return false;
                }
            }
            catch (Exception e) when (e is ProtoException || e is IOException || e is InvalidDataException ||
                e is OverflowException || e is ArgumentException || e is InvalidOperationException || e is FormatException)
            {
                return false;
            }
        }
    }
}
