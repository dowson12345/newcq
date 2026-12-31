using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NewCq
{
    public sealed class TravelPanel : BasePanel
    {
        public override void OnInit()
        {
            base.OnInit();
            var button = displayObject.GetComponent<Button>();
            button.image.sprite = AssetMgr.Instance.LoadShared<Sprite>(AssetMgr.UIPath + "anniu.png");
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0, .5f);
            rect.anchoredPosition = new Vector2(96, 0);
            var label = button.GetComponentInChildren<TMP_Text>(true);
            label.font = ((CityDialog)dlg).Font;
            label.text = "前往传送门";
            button.onClick.AddListener(() => World.Player?.Travel());
        }
    }
}
