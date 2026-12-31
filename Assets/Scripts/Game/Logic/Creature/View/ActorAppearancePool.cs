using System;
using System.Collections.Generic;
using UnityEngine;

namespace NewCq
{
    internal sealed class ActorAppearancePool : IDisposable
    {
        readonly Transform parent;
        public ActorAppearancePool(Transform parent) => this.parent = parent;

        // Effects retain the original view and its last position. Only reuse Unity nodes.
        const int MaxIdle = 32;
        readonly Stack<ActorAppearance> idle = new();
        bool closed;

        internal ActorAppearance Rent()
        {
            if (closed) throw new ObjectDisposedException(nameof(ActorAppearancePool));
            return idle.Count > 0 ? idle.Pop() : new ActorAppearance(parent);
        }

        internal void Return(ActorAppearance appearance)
        {
            appearance.Reset();
            var anchor = appearance.Root;
            if (!anchor) return;
            anchor.gameObject.SetActive(false);
            if (closed || idle.Count >= MaxIdle) UnityEngine.Object.Destroy(anchor.gameObject);
            else idle.Push(appearance);
        }

        public void Dispose()
        {
            closed = true;
            // The actors canvas owns the inactive nodes.
            idle.Clear();
        }
    }
}
