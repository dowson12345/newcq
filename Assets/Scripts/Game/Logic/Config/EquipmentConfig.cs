using System.Collections.Generic;

namespace NewCq
{
    internal sealed class EquipmentConfig
    {
        public readonly int id;
        public readonly int level;
        public readonly string name;
        public readonly string resource;
        public readonly int slot;
        public readonly int appearance;
        public readonly int sex;
        public readonly int job;
        public readonly int required;
        public readonly int durability;
        public readonly int attack;
        public readonly int defense;

        internal EquipmentConfig(Catalog.Row row)
        {
            id = row.id;
            level = row.level;
            name = row.name;
            resource = row.resource;
            slot = row.slot;
            appearance = row.appearance;
            sex = row.sex;
            job = row.job;
            required = row.required;
            durability = row.durability;
            attack = row.attack;
            defense = row.defense;
        }

        static readonly Dictionary<Catalog.Row, EquipmentConfig> cache = new Dictionary<Catalog.Row, EquipmentConfig>();

        static EquipmentConfig Read(Catalog.Row row)
        {
            if (row == null)
            {
                return null;
            }
            EquipmentConfig config;
            if (!cache.TryGetValue(row, out config))
            {
                config = new EquipmentConfig(row);
                cache.Add(row, config);
            }
            return config;
        }

        public static EquipmentConfig Find(uint id)
        {
            Catalog.Row row = Catalog.Find("item_base", id);
            return Read(row);
        }

        public static IEnumerable<EquipmentConfig> All()
        {
            IEnumerable<Catalog.Row> rows = Catalog.All("item_base");
            foreach (Catalog.Row row in rows)
            {
                yield return Read(row);
            }
        }
    }
}
