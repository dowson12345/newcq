using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GF
{
    /// <summary>
    /// 挂在需要拖动的物体上
    /// </summary>
    public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private Dictionary<int, RectTransform> dicDragItem = new Dictionary<int, RectTransform>();

        public delegate void OnDrapEvent(PointerEventData eventData);

        public OnDrapEvent OnDragBeginEvent;
        public OnDrapEvent OnDragEvent;
        public OnDrapEvent OnDragEndEvent;

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (null == eventData) return;

            Canvas canvas = FindCanvas(transform);
            GameObject tempObj = Instantiate(gameObject);
            tempObj.transform.SetParent(canvas.transform, false);
            tempObj.transform.position = transform.position;
            tempObj.transform.rotation = transform.rotation;
            tempObj.transform.localScale = transform.localScale;
            CanvasGroup cg = tempObj.gameObject.GetComponent<CanvasGroup>();
            if (null==cg)
            {
                cg= tempObj.gameObject.AddComponent<CanvasGroup>();
            }
            cg.blocksRaycasts = false;
            dicDragItem[eventData.pointerId] = tempObj.GetComponent<RectTransform>();
            SetItemPosition(eventData);
            if (null != OnDragBeginEvent)
            {
                OnDragBeginEvent(eventData);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            SetItemPosition(eventData);
            if (null != OnDragEvent)
            {
                OnDragEvent(eventData);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (dicDragItem.ContainsKey(eventData.pointerId))
            {
                if (null != dicDragItem[eventData.pointerId])
                {
                    if (null != OnDragEndEvent)
                    {
                        OnDragEndEvent(eventData);
                    }
                    RectTransform rect = dicDragItem[eventData.pointerId];
                    dicDragItem.Remove(eventData.pointerId);
                    Destroy(rect.gameObject);
                }
            }
        }

        private Canvas FindCanvas(Transform rt)
        {
            Canvas canvas = null;
            Transform parent = rt.parent;
            while (null != parent)
            {
                canvas = parent.GetComponent<Canvas>();
                if (null != canvas)
                {
                    return canvas;
                }
                else
                {
                    parent = parent.parent;
                }
            }
            return canvas;
        }

        private void SetItemPosition(PointerEventData eventData)
        {
            if (!dicDragItem.ContainsKey(eventData.pointerId)) return;
            RectTransform rect = dicDragItem[eventData.pointerId];
            if (null == rect) return;
            Vector3 pos = Vector3.zero;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out pos))
            {
                rect.position = pos;
                //此处应该根据锚点设置位置，暂时先这样
                rect.anchoredPosition = rect.anchoredPosition;
                rect.rotation = dicDragItem[eventData.pointerId].rotation;
            }
        }
    }
}