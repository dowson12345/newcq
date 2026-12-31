using System.Collections.Generic;

namespace NewCq
{
    internal sealed class MonsterConfig
    {
        public readonly int id;
        public readonly int level;
        public readonly string name;
        public readonly string resource;
        public readonly string mapName;
        public readonly int hp;
        public readonly int required;
        public readonly int intervalMs;
        public readonly int range;
        public readonly int attack;
        public readonly int defense;

        internal MonsterConfig(Catalog.Row row)
        {
            id = row.id;
            level = row.level;
            name = row.name;
            resource = row.resource;
            mapName = row.mapName;
            hp = row.hp;
            required = row.required;
            intervalMs = row.intervalMs;
            range = row.range;
            attack = row.attack;
            defense = row.defense;
        }

        static readonly Dictionary<Catalog.Row, MonsterConfig> cache = new Dictionary<Catalog.Row, MonsterConfig>();

        static MonsterConfig Read(Catalog.Row row)
        {
            if (row == null)
            {
                return null;
            }
            MonsterConfig config;
            if (!cache.TryGetValue(row, out config))
            {
                config = new MonsterConfig(row);
                cache.Add(row, config);
            }
            return config;
        }

        public static MonsterConfig Find(uint id)
        {
            Catalog.Row row = Catalog.Find("monster", id);
            return Read(row);
        }

        public static IEnumerable<MonsterConfig> All()
        {
            IEnumerable<Catalog.Row> rows = Catalog.All("monster");
            foreach (Catalog.Row row in rows)
            {
                yield return Read(row);
            }
        }
    }
}
