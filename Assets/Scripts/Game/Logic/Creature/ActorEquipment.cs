using System.Collections.Generic;
using NewCq.Gameplay;

namespace NewCq
{
    // Huolong emEquipPosition. The current wire protocol reserves zero for bag items.
    internal enum EquipPart : uint { Clothes = 2, Weapon = 3 }

    internal sealed class ActorEquipment
    {
        readonly Entry.Role role;
        readonly Entry.EntrySession session;
        readonly ActorView view;
        readonly OfflineSkills skills;
        readonly Dictionary<uint, ItemState> equipped = new Dictionary<uint, ItemState>();
        readonly List<ItemState> items = new List<ItemState>();
        public IReadOnlyList<ItemState> Items => items;
        public uint Level => role.Level;
        public bool Online => session != null;

        public ActorEquipment(Entry.Role role, Entry.EntrySession session, ActorView view, SkillBar skills)
        {
            this.role = role;
            this.session = session;
            this.view = view;
            this.skills = skills as OfflineSkills;
        }

        public bool CanWear(Catalog.Row row) => row.slot > 0 && row.required <= Level &&
            (row.sex == 0 || row.sex == role.Sex) && (row.job == 0 || row.job == role.Job);

        public void Load(LocalHero hero)
        {
            if (!hero.InventoryInitialized)
            {
                // Single-player has no inventory snapshot. Seed only level-one clothing and weapons once.
                if (hero.Items.Count == 0)
                {
                    foreach (var row in Catalog.All("item_base"))
                    {
                        var part = (EquipPart)row.slot;
                        if ((part != EquipPart.Clothes && part != EquipPart.Weapon) || row.required != 1 || !CanWear(row)) continue;
                        hero.Items.Add(new ItemState { Id = (ulong)hero.Items.Count + 1, TemplateId = (uint)row.id,
                            Count = 1, Durability = (uint)row.durability });
                    }
                }
                hero.InventoryInitialized = true;
            }
            Bind(hero.Items);
        }

        public void Sync() => Bind(Business.Inventory.Rows.Values);

        void Bind(IEnumerable<ItemState> inventory)
        {
            items.Clear();
            var previousSlots = new List<uint>(equipped.Keys);
            equipped.Clear();
            foreach (var item in inventory)
            {
                var row = Catalog.Find("item_base", item.TemplateId);
                if (row == null || row.slot <= 0) continue;
                items.Add(item);
                if (item.EquipSlot != 0) equipped[item.EquipSlot] = item;
            }
            items.Sort((a,b) => a.Id.CompareTo(b.Id));
            foreach (var slot in previousSlots)
                if (!equipped.ContainsKey(slot)) view.RemoveEquipment((EquipPart)slot);
            ApplySlot((uint)EquipPart.Clothes);
            foreach (var slot in equipped.Keys)
                if (slot != (uint)EquipPart.Clothes) ApplySlot(slot);
            UpdateStats();
        }

        public bool Toggle(ItemState item)
        {
            if (!items.Contains(item)) return false;
            var row = Catalog.Find("item_base", item.TemplateId);
            bool remove = item.EquipSlot != 0;
            if (!remove && !CanWear(row)) return false;
            uint slot = remove ? item.EquipSlot : (uint)row.slot;
            if (Online)
            {
                if (remove) session.Command(seq => new UnequipReq { Seq = seq, Slot = slot });
                else session.Command(seq => new EquipReq { Seq = seq, Slot = slot, ItemId = item.Id });
                return true;
            }
            if (equipped.TryGetValue(slot, out var old)) old.EquipSlot = 0;
            if (remove) equipped.Remove(slot);
            else
            {
                equipped[slot] = item;
                item.EquipSlot = slot;
            }
            ApplySlot(slot);
            UpdateStats();
            return true;
        }

        void ApplySlot(uint slot)
        {
            if (equipped.TryGetValue(slot, out var item))
                view.SetEquipment((EquipPart)slot, Catalog.Find("item_base", item.TemplateId).appearance);
            else view.RemoveEquipment((EquipPart)slot);
        }

        void UpdateStats()
        {
            if (skills == null) return;
            int attack = 0, defense = 0;
            foreach (var item in equipped.Values)
            {
                var row = Catalog.Find("item_base", item.TemplateId);
                attack += row.attack;
                defense += row.defense;
            }
            skills.SetEquipment(attack, defense);
        }
    }
}
