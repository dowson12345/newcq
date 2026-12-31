using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace GF
{
    public class UIListviewItem
    {
        public UIListview listview;
        public RectTransform rectTrans;
        public UIContainer container;
        private int index = -1;
        public int Index
        {
            get { return index; }
            set
            {
                index = value;
            }
        }
        public void Init(RectTransform rectTrans)
        {
            this.rectTrans = rectTrans;
            container = rectTrans.gameObject.AddComponent<UIContainer>();
            container.Init();
            container.BindControl(this);
        }
        public virtual void OnInit() { }
        public virtual void OnAdd() { }
        public virtual void OnRemove() { }
        public virtual void OnSelect() { }
        public virtual void OnCancel() { }
        public virtual void Select()
        {
            if (null != listview.nowSelectItem)
            {
                listview.nowSelectItem.Cancel();
            }
            OnSelect();
            listview.nowSelectItem = this;
        }
        public virtual void Cancel()
        {
            OnCancel();
        }
    }
}
