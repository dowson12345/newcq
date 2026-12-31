using System.Collections.Generic;
using NewCq.Gameplay;

namespace NewCq
{
    internal sealed class ActorEquipment
    {
        readonly Entry.Role role;
        readonly Entry.EntrySession session;
        readonly ActorView view;
        readonly PlayerStats stats;
        readonly Dictionary<uint, ItemState> equipped = new Dictionary<uint, ItemState>();
        readonly List<ItemState> items = new List<ItemState>();

        public IReadOnlyList<ItemState> Items
        {
            get
            {
                return items;
            }
        }

        public uint Level
        {
            get
            {
                return role.Level;
            }
        }

        public bool Online
        {
            get
            {
                return session != null;
            }
        }

        public ActorEquipment(Entry.Role role, Entry.EntrySession session, ActorView view, PlayerStats stats)
        {
            this.role = role;
            this.session = session;
            this.view = view;
            this.stats = stats;
        }

        public bool CanWear(EquipmentConfig row)
        {
            return row.slot > 0 && row.required <= Level &&
                (row.sex == 0 || row.sex == role.Sex) && (row.job == 0 || row.job == role.Job);
        }

        public void Load(LocalHero hero)
        {
            if (!hero.InventoryInitialized)
            {
                if (hero.Items.Count == 0)
                {
                    SeedEquipment(hero);
                }
                hero.InventoryInitialized = true;
            }
            Bind(hero.Items);
        }

        void SeedEquipment(LocalHero hero)
        {
            IEnumerable<EquipmentConfig> equipment = EquipmentConfig.All();
            foreach (EquipmentConfig row in equipment)
            {
                EquipPart part = (EquipPart)row.slot;
                if (part != EquipPart.Clothes && part != EquipPart.Weapon)
                {
                    continue;
                }
                if (row.required != 1 || !CanWear(row))
                {
                    continue;
                }
                ItemState item = new ItemState();
                item.Id = (ulong)hero.Items.Count + 1;
                item.TemplateId = (uint)row.id;
                item.Count = 1;
                item.Durability = (uint)row.durability;
                hero.Items.Add(item);
            }
        }

        public void Sync()
        {
            Bind(Business.Inventory.Rows.Values);
        }

        static int CompareItems(ItemState left, ItemState right)
        {
            return left.Id.CompareTo(right.Id);
        }

        void Bind(IEnumerable<ItemState> inventory)
        {
            items.Clear();
            List<uint> previousSlots = new List<uint>(equipped.Keys);
            equipped.Clear();
            foreach (ItemState item in inventory)
            {
                EquipmentConfig row = EquipmentConfig.Find(item.TemplateId);
                if (row == null || row.slot <= 0)
                {
                    continue;
                }
                items.Add(item);
                if (item.EquipSlot != 0)
                {
                    equipped[item.EquipSlot] = item;
                }
            }
            items.Sort(CompareItems);
            foreach (uint slot in previousSlots)
            {
                if (!equipped.ContainsKey(slot))
                {
                    view.RemoveEquipment((EquipPart)slot);
                }
            }
            ApplySlot((uint)EquipPart.Clothes);
            foreach (uint slot in equipped.Keys)
            {
                if (slot != (uint)EquipPart.Clothes)
                {
                    ApplySlot(slot);
                }
            }
            UpdateStats();
        }

        public bool Toggle(ItemState item)
        {
            if (!items.Contains(item))
            {
                return false;
            }
            EquipmentConfig row = EquipmentConfig.Find(item.TemplateId);
            bool remove = item.EquipSlot != 0;
            if (!remove && !CanWear(row))
            {
                return false;
            }
            uint slot = remove ? item.EquipSlot : (uint)row.slot;
            if (Online)
            {
                SendChange(item, slot, remove);
                return true;
            }
            ItemState old;
            if (equipped.TryGetValue(slot, out old))
            {
                old.EquipSlot = 0;
            }
            if (remove)
            {
                equipped.Remove(slot);
            }
            else
            {
                equipped[slot] = item;
                item.EquipSlot = slot;
            }
            ApplySlot(slot);
            UpdateStats();
            return true;
        }

        void SendChange(ItemState item, uint slot, bool remove)
        {
            UnequipReq BuildUnequip(uint sequence)
            {
                UnequipReq request = new UnequipReq();
                request.Seq = sequence;
                request.Slot = slot;
                return request;
            }

            EquipReq BuildEquip(uint sequence)
            {
                EquipReq request = new EquipReq();
                request.Seq = sequence;
                request.Slot = slot;
                request.ItemId = item.Id;
                return request;
            }

            if (remove)
            {
                session.Command<UnequipReq>(BuildUnequip);
            }
            else
            {
                session.Command<EquipReq>(BuildEquip);
            }
        }

        void ApplySlot(uint slot)
        {
            ItemState item;
            if (equipped.TryGetValue(slot, out item))
            {
                EquipmentConfig row = EquipmentConfig.Find(item.TemplateId);
                view.SetEquipment((EquipPart)slot, row.appearance);
            }
            else
            {
                view.RemoveEquipment((EquipPart)slot);
            }
        }

        void UpdateStats()
        {
            if (Online)
            {
                return;
            }
            int attack = 0;
            int defense = 0;
            foreach (ItemState item in equipped.Values)
            {
                EquipmentConfig row = EquipmentConfig.Find(item.TemplateId);
                attack += row.attack;
                defense += row.defense;
            }
            stats.SetEquipment(attack, defense);
        }
    }
}
