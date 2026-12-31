using UnityEngine;

namespace NewCq
{
    internal sealed class PlayerHud : HealthHud
    {
        readonly Color normal;
        public PlayerHud(GameObject root) : base(root) => normal = Bar.color;
        public void Bind(bool self) => Bar.color = self ? new Color(.3f, .9f, .4f) : normal;
    }
}
