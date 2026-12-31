using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NewCq
{
    internal sealed class HudPool<T> where T : ActorHud
    {
        const int MaxIdle = 32;
        readonly Stack<T> idle = new();
        readonly Transform storage;
        readonly Func<GameObject, T> create;
        GameObject prefab;

        public HudPool(Transform storage, Func<GameObject, T> create)
        {
            this.storage = storage;
            this.create = create;
        }

        public T Rent()
        {
            if (idle.Count > 0) return idle.Pop();
            if (!prefab)
            {
                prefab = AssetMgr.Instance.LoadShared<GameObject>(AssetMgr.UIPath + typeof(T).Name + ".prefab");
                if (!prefab) throw new InvalidOperationException("Missing HUD: " + typeof(T).Name);
            }
            return create(Object.Instantiate(prefab, storage, false));
        }

        public void Return(T hud)
        {
            hud.Root.SetActive(false);
            if (idle.Count >= MaxIdle) Object.Destroy(hud.Root);
            else
            {
                hud.Root.transform.SetParent(storage, false);
                idle.Push(hud);
            }
        }

        public void Clear()
        {
            idle.Clear();
            prefab = null;
        }
    }
}
