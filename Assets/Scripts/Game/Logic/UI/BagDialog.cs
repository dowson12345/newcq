using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NewCq
{
    public sealed class BagDialog : BaseDialog
    {
        public static void Open() => UIMgr.Instance.ShowDialog(UIRegister.DialogPackage);

        TMP_Text count, heading;
        RectTransform equipment;
        Transform original;
        readonly Button[] cells = new Button[8];
        int page;

        Button MakeButton(string name, Vector2 position, Vector2 size, out TMP_Text label)
        {
            var image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            image.rectTransform.SetParent(equipment, false);
            image.rectTransform.sizeDelta = size;
            image.rectTransform.anchoredPosition = position;
            image.sprite = AssetMgr.Instance.LoadShared<Sprite>(AssetMgr.UIPath + "anniu.png");
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            label = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            label.rectTransform.SetParent(image.transform, false);
            label.rectTransform.sizeDelta = size - new Vector2(16, 8);
            label.font = count.font;
            label.fontSizeMax = 22;
            label.fontSizeMin = 13;
            label.enableAutoSizing = true;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            return button;
        }

        void BuildGear(Transform frame)
        {
            original = frame.Find("ListViewbeibaokuang");
            var background = new GameObject("Equipment", typeof(RectTransform)).AddComponent<Image>();
            background.color = new Color(.07f,.045f,.035f,.97f);
            equipment = background.rectTransform;
            equipment.SetParent(frame, false);
            equipment.sizeDelta = new Vector2(608, 390);
            var bg = background.color;
            bg.a = .78f;
            background.color = bg;
            equipment.anchoredPosition = new Vector2(0,35);
            MakeButton("Previous", new Vector2(-226,155), new Vector2(92,48), out var prev).onClick.AddListener(() => {page--; Refresh();});
            prev.text = "上一页";
            MakeButton("Next", new Vector2(226,155), new Vector2(92,48), out var next).onClick.AddListener(() => {page++; Refresh();});
            next.text = "下一页";
            var title = MakeButton("EquipmentTitle",new Vector2(0,155),new Vector2(300,48),out heading);
            title.image.enabled = false;
            title.enabled = false;
            for(int i=0;i<cells.Length;i++)
            {
                int index=i;
                cells[i] = MakeButton("Gear"+i, new Vector2(i%2==0?-149:149,78-70*(i/2)),new Vector2(280,68),out _);
                cells[i].onClick.AddListener(() => {
                    var player=World.Player;
                    int selected=page*cells.Length+index;
                    if(player?.Equipment == null || selected>=player.Equipment.Items.Count)return;
                    player.ChangeEquipment(player.Equipment.Items[selected]);
                    Refresh();
                });
            }
        }

        public override void OnInit()
        {
            base.OnInit();
            var frame = displayObject.transform.Find("panelbeibao/Imagebeibaowaikuang");
            var split = displayObject.transform.Find("PanelChaifen");
            if (split) split.gameObject.SetActive(false);
            count = frame.Find("Buttonzhengli/Imagewenzihd/TextProbeibaoshuliang").GetComponent<TMP_Text>();
            foreach (string name in new[] { "PanelChaifen", "ButtonChaifenguanbi", "ButtonChaifenOk", "InputFieldChaifenCount", "Buttonhuishou", "Buttoncangku", "Buttonsuishenshangdian", "Buttonbaitan", "Buttonsshc", "Buttonsshs", "Buttonssfj", "Buttonzhengli", "Textjinbishuliang1", "TextProsuissdian" })
            {
                var node = displayObject.transform.Find(name) ?? frame.Find(name) ?? frame.parent.Find(name);
                if (node) node.gameObject.SetActive(false);
            }
            BuildGear(frame);
            count.gameObject.SetActive(false);
            frame.Find("Buttonguanbi").GetComponent<Button>().onClick.AddListener(
                () => UIMgr.Instance.HideDialog(dlgName));
        }

        public override void OnResume()
        {
            base.OnResume();
            Refresh();
        }

        public void Refresh()
        {
            var gear=World.Player?.Equipment;
            equipment.gameObject.SetActive(gear!=null);
            original.gameObject.SetActive(gear==null);
            if(gear==null){count.text=Business.Bag.Count.ToString();return;}
            int pages=Mathf.Max(1,(gear.Items.Count+cells.Length-1)/cells.Length);
            page=(page%pages+pages)%pages;
            int available=0;
            foreach(var item in gear.Items)
                if(item.EquipSlot==0)available++;
            count.text=(gear.Online?Business.Bag.Count:available).ToString();
            heading.text=gear.Items.Count==0?"暂无可穿戴装备":$"角色装备  {gear.Level}级   {page+1}/{pages}";
            for(int i=0;i<cells.Length;i++)
            {
                int index=page*cells.Length+i;
                var button=cells[i];
                button.gameObject.SetActive(index<gear.Items.Count);
                if(index>=gear.Items.Count)continue;
                var item=gear.Items[index];
                EquipmentConfig row = EquipmentConfig.Find(item.TemplateId);
                bool worn=item.EquipSlot!=0;
                button.interactable=worn || gear.CanWear(row);
                string action=worn?"卸下":button.interactable?"穿戴":gear.Level<row.required?row.required+"级可用":"条件不符";
                var label=button.GetComponentInChildren<TMP_Text>(true);
                label.color=worn?new Color(.5f,1,.55f):button.interactable?new Color(1,.87f,.59f):Color.gray;
                label.text=$"{row.name}  {action}\n攻击 {row.attack}   防御 {row.defense}";
            }
        }
    }
}
