using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;

namespace NewCq
{
    // Only the eight visible sockets in DialogMainCity form the radial bar.
    internal sealed class SkillPanel : IDisposable
    {
        sealed class Socket
        {
            public Button button;
            public Image icon, mask;
            public TMP_Text label;
            public int slot;
            public uint id;
            public string caption;
        }

        readonly List<Socket> sockets = new List<Socket>();
        readonly List<int> active = new List<int>();
        readonly Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
        readonly SubAssetsHandle atlas;
        readonly Button switchPage;
        SkillBar bound;
        int page;
        double time;

        internal static string DisplayName(string name)
        {
            int suffix = name?.LastIndexOf('_') ?? -1;
            return suffix > 0 && uint.TryParse(name.Substring(suffix + 1), out _)
                ? name.Substring(0, suffix) : name;
        }

        public SkillPanel(Transform root, Action<int> use)
        {
            atlas = AssetMgr.Instance.Package.LoadSubAssetsSync<Sprite>("Assets/ResourcesAB/Sprite/ui_mian/mian-0.png");
            foreach (var sprite in atlas.GetSubAssetObjects<Sprite>()) icons[sprite.name] = sprite;
            root.Find("PanelSelectTarget/Buttongongji").GetComponent<Button>().onClick.AddListener(() => use(0));
            for (int i = 1; i < SkillBar.Capacity; i++)
            {
                var node = root.Find("Buttonjineng" + i);
                if (!node || !node.gameObject.activeSelf) continue;
                var socket = new Socket {
                    button = node.GetComponent<Button>(),
                    icon = node.Find("SkillIcon").GetComponent<Image>(),
                    mask = node.Find("SkillCDMask").GetComponent<Image>(),
                    label = node.Find("txtid").GetComponent<TMP_Text>()
                };
                socket.mask.type = Image.Type.Filled;
                socket.mask.fillMethod = Image.FillMethod.Radial360;
                socket.mask.raycastTarget = socket.icon.raycastTarget = socket.label.raycastTarget = false;
                socket.label.gameObject.SetActive(true);
                socket.label.enabled = true;
                socket.label.rectTransform.sizeDelta = new Vector2(66, 48);
                socket.label.color = Color.white;
                socket.label.outlineWidth = .2f;
                socket.label.enableAutoSizing = true;
                socket.label.fontSizeMin = 10;
                socket.label.fontSizeMax = 18;
                socket.label.alignment = TextAlignmentOptions.Center;
                socket.label.transform.SetAsLastSibling();
                socket.button.onClick.AddListener(() => { if (socket.slot != 0) use(socket.slot); });
                sockets.Add(socket);
            }
            switchPage = root.parent.Find("Buttonqiehuan").GetComponent<Button>();
            switchPage.onClick.AddListener(() => {
                if (bound == null || !switchPage.interactable) return;
                page++;
                Refresh(bound, time);
            });
        }

        public void Refresh(SkillBar skills, double now)
        {
            if (bound != skills) page = 0;
            bound = skills;
            time = now;
            active.Clear();
            for (int i = 1; i < SkillBar.Capacity; i++)
                if (skills.Id(i) != 0 && !skills.Passive(i)) active.Add(i);
            switchPage.interactable = active.Count > sockets.Count;
            if (page * sockets.Count >= active.Count) page = 0;
            for (int i = 0; i < sockets.Count; i++)
            {
                var socket = sockets[i];
                int index = page * sockets.Count + i;
                int slot = index < active.Count ? active[index] : 0;
                uint id = slot == 0 ? 0 : skills.Id(slot);
                if (id != socket.id || slot != socket.slot || socket.caption == null)
                {
                    socket.slot = slot;
                    socket.id = id;
                    socket.caption = slot == 0 ? "" : PlayerActor.SkillKeys[slot].label + "\n" +
                        (DisplayName(skills.Row(slot)?.name) ?? id.ToString());
                    Sprite icon = null;
                    if (id != 0) icons.TryGetValue("mian_skillC_" + id + "_1", out icon);
                    socket.icon.sprite = icon;
                    socket.icon.enabled = icon != null;
                }
                double left = slot == 0 ? 0 : skills.Remaining(slot, now);
                socket.button.interactable = slot != 0 && left <= 0;
                socket.mask.enabled = left > 0;
                if (left > 0)
                {
                    int ms = skills.Row(slot)?.cdMs ?? 0;
                    socket.mask.fillAmount = ms > 0 ? Mathf.Clamp01((float)(left * 1000 / ms)) : 1;
                    socket.label.text = left.ToString("0.0");
                }
                else socket.label.text = socket.caption;
            }
        }

        public void Dispose() => atlas.Release();
    }
}
