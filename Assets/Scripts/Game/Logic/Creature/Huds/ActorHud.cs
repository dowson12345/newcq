using UnityEngine;

namespace NewCq
{
    internal abstract class ActorHud
    {
        internal GameObject Root { get; }
        protected ActorHud(GameObject root) => Root = root;
    }
}
