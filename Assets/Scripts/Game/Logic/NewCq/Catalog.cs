using System;
using UnityEngine;
using System.Collections.Generic;
namespace NewCq
{
    public static class Catalog
    {
        [Serializable] public class Row
        {
            public int id, level, slot, appearance, sex, job, required, attack, defense, hp, durability;
            public int minDamage, maxDamage, monsterRate, mana, cdMs, targets, shape, range, delayMs;
            public int selfOnly, damageType, extraDamage, monsterExtra, intervalMs, success, mode, priority;
            public int buffType, buffMs, buffValue, buffRate, buffDurability, buffIntervalMs;
            public string name, resource, mapName;
        }
        [Serializable] class Table { public Row[] rows = null; }
        static readonly Dictionary<string,Dictionary<long,Row>> tables = new Dictionary<string,Dictionary<long,Row>>();
        static long Key(int id,int level) => ((long)id << 32) | (uint)level;
        static Dictionary<long,Row> Load(string table)
        {
            if (!tables.TryGetValue(table,out var rows))
            {
                using var handle = AssetMgr.Instance.LoadAsset(AssetMgr.DataPath + table + ".json");
                var asset = handle.AssetObject as TextAsset;
                if (!asset) throw new InvalidOperationException(table);
                rows = new Dictionary<long,Row>();
                foreach (var row in JsonUtility.FromJson<Table>(asset.text).rows) rows.Add(Key(row.id,row.level),row);
                tables.Add(table,rows);
            }
            return rows;
        }
        public static IEnumerable<Row> All(string table) => Load(table).Values;
        public static Row Find(string table, uint id, int level=0)
        {
            Load(table).TryGetValue(Key((int)id,level),out var result);
            return result;
        }
    }
}
