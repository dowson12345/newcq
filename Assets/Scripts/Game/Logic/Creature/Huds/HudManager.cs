using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NewCq
{
    // Keys are actor anchors, never reusable HUD instances.
    internal sealed class HudManager : IDisposable
    {
        const int MaxIdlePerType = 32;
        readonly Transform storage;
        readonly Dictionary<Transform, ActorHud> active = new Dictionary<Transform, ActorHud>();
        readonly Dictionary<Type, Stack<ActorHud>> idle = new Dictionary<Type, Stack<ActorHud>>();
        readonly Dictionary<Type, GameObject> prefabs = new Dictionary<Type, GameObject>();

        public HudManager(Transform parent)
        {
            storage = new GameObject("HudPool", typeof(RectTransform)).transform;
            storage.SetParent(parent, false);
            storage.gameObject.SetActive(false);
        }

        public PlayerHud Player(Transform owner, bool self)
        {
            var hud = Fetch(owner, root => new PlayerHud(root));
            hud.Bind(self);
            return hud;
        }

        public MonsterHud Monster(Transform owner) => Fetch(owner, root => new MonsterHud(root));

        public void Npc(Transform owner, string name) => Fetch(owner, root => new NpcHud(root)).Bind(name);

        T Fetch<T>(Transform owner, Func<GameObject, T> create) where T : ActorHud
        {
            if (!owner) throw new ArgumentNullException(nameof(owner));
            if (active.ContainsKey(owner)) throw new InvalidOperationException("Actor already has a HUD");
            var type = typeof(T);
            if (!idle.TryGetValue(type, out var pool)) idle.Add(type, pool = new Stack<ActorHud>());
            T hud;
            if (pool.Count > 0) hud = (T)pool.Pop();
            else
            {
                if (!prefabs.TryGetValue(type, out var prefab))
                {
                    prefab = AssetMgr.Instance.LoadShared<GameObject>(AssetMgr.UIPath + type.Name + ".prefab");
                    if (!prefab) throw new InvalidOperationException("Missing HUD: " + type.Name);
                    prefabs.Add(type, prefab);
                }
                hud = create(Object.Instantiate(prefab, storage, false));
            }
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
            hud.Root.SetActive(false);
            var pool = idle[hud.GetType()];
            if (pool.Count >= MaxIdlePerType) Object.Destroy(hud.Root);
            else
            {
                hud.Root.transform.SetParent(storage, false);
                pool.Push(hud);
            }
        }

        public void Dispose()
        {
            foreach (var hud in active.Values)
                if (hud.Root) Object.Destroy(hud.Root);
            active.Clear();
            idle.Clear();
            prefabs.Clear();
            if (storage) Object.Destroy(storage.gameObject);
        }
    }
}
