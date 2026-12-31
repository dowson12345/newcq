using UnityEngine;
using UnityEngine.EventSystems;
namespace GF
{
    /// <summary>
    /// 挂在需要监听拖动过来的物体上
    /// </summary>
    public class DropItem : MonoBehaviour, IDropHandler
    {
        public delegate void OnDropEvent(DragItem dragItem);
        public OnDropEvent DropEvent;//拖拽结束事件
        public void OnDrop(PointerEventData eventData)
        {
            GameObject dragObj = eventData.pointerDrag;
            if (null == dragObj) return;
            DragItem dragItem = dragObj.GetComponent<DragItem>();
            if (null != DropEvent)
            {
                DropEvent(dragItem);
            }
            else
            {
                Debug.LogWarning("拖拽结束事件为null");
            }
        }
    }
}