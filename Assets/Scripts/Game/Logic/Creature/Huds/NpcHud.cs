using UnityEngine;

namespace NewCq
{
    internal sealed class NpcHud : ActorHud
    {
        readonly UnityEngine.UI.Text label;
        public NpcHud(GameObject root) : base(root)
        {
            label = root.transform.Find("Name").GetComponent<UnityEngine.UI.Text>();
            label.font = AssetMgr.Instance.LoadShared<Font>(AssetMgr.UIPath + "Han.ttf");
        }

        public void Bind(string name)
        {
            label.text = name;
            Root.SetActive(!string.IsNullOrEmpty(name));
        }
    }
}
