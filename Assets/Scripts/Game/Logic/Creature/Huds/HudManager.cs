using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NewCq
{
    // Keys are actor anchors, never reusable HUD instances.
    internal sealed class HudManager : IDisposable
    {
        readonly Transform storage;
        readonly Dictionary<Transform, ActorHud> active = new();
        readonly HudPool<PlayerHud> players;
        readonly HudPool<MonsterHud> monsters;
        readonly HudPool<NpcHud> npcs;

        public HudManager(Transform parent)
        {
            storage = new GameObject("HudPool", typeof(RectTransform)).transform;
            storage.SetParent(parent, false);
            storage.gameObject.SetActive(false);
            players = new HudPool<PlayerHud>(storage, root => new PlayerHud(root));
            monsters = new HudPool<MonsterHud>(storage, root => new MonsterHud(root));
            npcs = new HudPool<NpcHud>(storage, root => new NpcHud(root));
        }

        public PlayerHud Player(Transform owner, bool self)
        {
            var hud = Fetch(owner, players);
            hud.Bind(self);
            return hud;
        }

        public MonsterHud Monster(Transform owner) => Fetch(owner, monsters);

        public void Npc(Transform owner, string name) => Fetch(owner, npcs).Bind(name);

        T Fetch<T>(Transform owner, HudPool<T> pool) where T : ActorHud
        {
            if (!owner) throw new ArgumentNullException(nameof(owner));
            if (active.ContainsKey(owner)) throw new InvalidOperationException("Actor already has a HUD");
            var hud = pool.Rent();
            if (hud is HealthHud health) health.Refresh(0, 0);
            hud.Root.transform.SetParent(owner, false);
            active.Add(owner, hud);
            return hud;
        }

        public void Free(Transform owner)
        {
            if (!active.TryGetValue(owner, out var hud)) return;
            active.Remove(owner);
            if (!hud.Root) return;
            switch (hud)
            {
                case PlayerHud player: players.Return(player); break;
                case MonsterHud monster: monsters.Return(monster); break;
                case NpcHud npc: npcs.Return(npc); break;
            }
        }

        public void Dispose()
        {
            foreach (var hud in active.Values)
                if (hud.Root) Object.Destroy(hud.Root);
            active.Clear();
            players.Clear();
            monsters.Clear();
            npcs.Clear();
            if (storage) Object.Destroy(storage.gameObject);
        }
    }
}
