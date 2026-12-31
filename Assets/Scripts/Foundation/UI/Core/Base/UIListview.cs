using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static GF.UIListview;

namespace GF
{
    [Serializable]
    public class ListviewInfo
    {
        public Arrangement arrangement = Arrangement.Vertical;    //排序方式
        public Vector2 spacingSize = new Vector2(10, 10);   //网格间隙
    }
    public class UIListview : UIControl, IUIListview
    {
        [HideInInspector]
        public RectTransform content;
        [HideInInspector]
        public ScrollRect scroll;
        public ListviewInfo listviewInfo;
        private IUIListview uIListview;
        public UIListviewItem nowSelectItem;
        public delegate UIListviewItem CreateItemClass();
        public delegate void OnUpdateItem(UIListviewItem go, int dataIndex);
        public OnUpdateItem onUpdateItem;
        public enum Arrangement
        {
            /**
            1   2   3
            4   5   6
            7   8   9
            */
            Horizontal,   //水平排列
            /**
            1   4   7
            2   5   8
            3   6   9
            */
            Vertical,       //垂直排列
        }
        public List<UIListviewItem> AllItems => uIListview.AllItems;
        public override void Init()
        {
            Canvas canvas = rectTrans.gameObject.GetOrAddComponent<Canvas>();
            rectTrans.gameObject.GetOrAddComponent<GraphicRaycaster>();
            scroll = GetComponent<ScrollRect>();
            content = transform.Find("Viewport/Content").GetComponent<RectTransform>();
        }
        public void InitListview(GameObject listviewGo, CreateItemClass create, bool infinite = false)
        {
            if (infinite)
            {
                UIListviewInfinite uIListviewInfinite = new UIListviewInfinite(listviewInfo);
                uIListviewInfinite.onUpdateItem = onUpdateItem;
                uIListview = uIListviewInfinite;
            }
            else
            {
                uIListview = new UIListviewNormal(listviewInfo);
            }
            uIListview.InitListview(listviewGo, create, infinite);
        }
        public UIListviewItem AddItem(GameObject itemObj, CreateItemClass customCreate = null)
        {
            UIListviewItem item = uIListview.AddItem(itemObj, customCreate);
            if (null != item)
            {
                item.listview = this;
            }
            return item;
        }
        public Vector2 GetViewRealSize()
        {
            return uIListview.GetViewRealSize();
        }
        public void SetItemToCenter(int index)
        {
            uIListview.SetItemToCenter(index);
        }

        public void SetCenter()
        {
            uIListview.SetCenter();
        }
        public void RePosition()
        {
            uIListview.RePosition();
        }
        public void RemoveAll()
        {
            ///重置选中状态
            if (null != nowSelectItem)
            {
                nowSelectItem.Cancel();
            }
            nowSelectItem = null;
            uIListview.RemoveAll();
        }
        public void RemoveItem(UIListviewItem item)
        {
            uIListview.RemoveItem(item);
        }
        public void RemoveItem(int index)
        {
            uIListview.RemoveItem(index);
        }
        public void DisableScroll()
        {
            uIListview.DisableScroll();
        }
        public void ResetContent()
        {
            uIListview.ResetContent();
        }
        public void SetContentHeight(float height)
        {
            uIListview.SetContentHeight(height);
        }
        public void ResetContentPos2Zero()
        {
            uIListview.ResetContentPos2Zero();
        }

        public void SetViewPosition(float percent)
        {
            uIListview.SetViewPosition(percent);
        }
    }
}
