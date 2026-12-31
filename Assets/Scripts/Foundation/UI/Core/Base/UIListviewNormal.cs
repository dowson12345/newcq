using GF;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIListviewNormal : IUIListview
{
    private ListviewInfo listviewInfo;
    private ScrollRect scroll;
    public RectTransform rectTransform;
    private RectTransform content;
    private UIListview.CreateItemClass create;
    private Dictionary<string, Queue<UIListviewItem>> dicPools = new Dictionary<string, Queue<UIListviewItem>>();
    private List<UIListviewItem> listItems = new List<UIListviewItem>();
    private List<UIListviewItem> listTemp = new List<UIListviewItem>();
    private float maxPosNum = 0;   //元素中最大坐标值
    private float contentLength = 0;        //网格最大长度，vetival 为width，hor为height
    public UIListviewNormal(ListviewInfo listviewInfo)
    {
        this.listviewInfo = listviewInfo;
    }
    public void InitListview(GameObject listviewGo, UIListview.CreateItemClass create, bool infinite = false)
    {
        this.create = create;
        scroll = listviewGo.GetComponent<ScrollRect>();
        content = listviewGo.transform.Find("Viewport/Content").GetComponent<RectTransform>();
        rectTransform = listviewGo.GetComponent<RectTransform>();
        if (listviewInfo.arrangement == UIListview.Arrangement.Vertical)
        {
            // scroll.vertical = true;
            // scroll.horizontal = false;
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(0, 1);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;
            content.pivot = new Vector2(0, 1);
            content.anchoredPosition3D = Vector3.zero;
            contentLength = scroll.GetComponent<RectTransform>().sizeDelta.x;
        }
        else if (listviewInfo.arrangement == UIListview.Arrangement.Horizontal)
        {
            // scroll.vertical = false;
            // scroll.horizontal = true;
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(0, 1);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;
            content.pivot = new Vector2(0, 1);
            content.anchoredPosition3D = Vector3.zero;
            contentLength = scroll.GetComponent<RectTransform>().sizeDelta.y;
        }
    }
    public List<UIListviewItem> AllItems
    {
        get { return listItems; }
    }
    public UIListviewItem AddItem(GameObject itemObj, UIListview.CreateItemClass customCreate = null)
    {
        UIListviewItem temp = GetItem(itemObj, customCreate);
        temp.rectTrans.gameObject.SetActive(true);
        temp.rectTrans.SetParent(content, false);
        temp.Index = listItems.Count;
        temp.rectTrans.SetSiblingIndex(temp.Index);
        SetAnchorAndPiovt(temp.rectTrans);
        SetPos(temp.rectTrans);
        listItems.Add(temp);
        temp.OnAdd();
        return temp;
    }
    private UIListviewItem GetItem(GameObject itemObj, UIListview.CreateItemClass customCreate)
    {
        UIListviewItem temp = null;
        string key = RemoveClone(itemObj.name);
        Queue<UIListviewItem> poolQue = null;
        dicPools.TryGetValue(key, out poolQue);
        if (null != poolQue && poolQue.Count > 0)
        {
            temp = poolQue.Dequeue();
        }
        if (null == temp)
        {
            GameObject obj = GameObject.Instantiate(itemObj);
            if (null != customCreate)
            {
                temp = customCreate();
            }
            else
            {
                if (null == create)
                {
                    temp = new UIListviewItem();
                }
                else
                {
                    temp = create();
                }
            }
            RectTransform rectTransform = obj.GetComponent<RectTransform>();
            rectTransform.name = RemoveClone(rectTransform.name);
            temp.Init(rectTransform);
            temp.OnInit();
        }
        return temp;
    }
    private void SetAnchorAndPiovt(RectTransform rectTrans)
    {
        rectTrans.pivot = new Vector2(0, 1);
        rectTrans.anchorMin = new Vector2(0, 1);
        rectTrans.anchorMax = new Vector2(0, 1);
    }
    private void SetPos(RectTransform rect)
    {
        if (listviewInfo.arrangement == UIListview.Arrangement.Vertical)
        {
            SetVertical(rect);
        }
        else
        {
            SetHorizontal(rect);
        }
    }
    private void SetVertical(RectTransform rect)
    {
        var viewSize = GetViewRealSize();
        float height;
        if (listItems.Count == 0)
        {
            rect.anchoredPosition3D = new Vector3(0, 0, 0);
            maxPosNum = -rect.sizeDelta.y;
            height = -maxPosNum;
            if (height < viewSize.y)
            {
                height = viewSize.y;
            }
            content.sizeDelta = new Vector2(viewSize.x, height);
            return;
        }
        UIListviewItem tempItem = listItems[listItems.Count - 1];
        if (contentLength - (tempItem.rectTrans.anchoredPosition3D.x + tempItem.rectTrans.sizeDelta.x + listviewInfo.spacingSize.x) > rect.sizeDelta.x)
        {
            //本行
            float posX = tempItem.rectTrans.anchoredPosition3D.x + tempItem.rectTrans.sizeDelta.x + listviewInfo.spacingSize.x;
            float posY = tempItem.rectTrans.anchoredPosition3D.y;
            rect.anchoredPosition3D = new Vector3(posX, posY, 0);
        }
        else
        {
            //下一行
            float posX = 0;
            float posY = tempItem.rectTrans.anchoredPosition3D.y - tempItem.rectTrans.sizeDelta.y - listviewInfo.spacingSize.y;
            rect.anchoredPosition3D = new Vector3(posX, posY < maxPosNum ? posY : maxPosNum - listviewInfo.spacingSize.y, 0);
        }
        if (maxPosNum > rect.anchoredPosition3D.y - rect.sizeDelta.y)
        {
            maxPosNum = rect.anchoredPosition3D.y - rect.sizeDelta.y;
        }
        height = -maxPosNum;
        if (height < viewSize.y)
        {
            height = viewSize.y;
        }
        content.sizeDelta = new Vector2(viewSize.x, height);
    }

    private void SetHorizontal(RectTransform rect)
    {
        float width;
        var viewSize = GetViewRealSize();
        if (listItems.Count == 0)
        {
            rect.anchoredPosition3D = new Vector3(0, 0, 0);
            maxPosNum = rect.sizeDelta.x;
            width = maxPosNum;
            if (width < viewSize.x)
            {
                width = viewSize.x;
            }
            content.sizeDelta = new Vector2(width, viewSize.y);
            return;
        }
        UIListviewItem itemTemp = listItems[listItems.Count - 1];
        if (contentLength - (Math.Abs(itemTemp.rectTrans.anchoredPosition3D.y) + itemTemp.rectTrans.sizeDelta.y + listviewInfo.spacingSize.y) > rect.sizeDelta.y)
        {
            //本列
            float posX = itemTemp.rectTrans.anchoredPosition3D.x;
            float posY = itemTemp.rectTrans.anchoredPosition3D.y - itemTemp.rectTrans.sizeDelta.y - listviewInfo.spacingSize.y;
            rect.anchoredPosition3D = new Vector3(posX, posY, 0);
        }
        else
        {
            //下一列
            float posX = itemTemp.rectTrans.anchoredPosition3D.x + itemTemp.rectTrans.sizeDelta.x + listviewInfo.spacingSize.x;
            float posY = 0;
            rect.anchoredPosition3D = new Vector3(posX < maxPosNum ? maxPosNum + listviewInfo.spacingSize.x : posX, posY, 0);
        }
        if (maxPosNum < rect.anchoredPosition3D.x + rect.sizeDelta.x)
        {
            maxPosNum = rect.anchoredPosition3D.x + rect.sizeDelta.x;
        }
        width = maxPosNum;
        if (width < viewSize.x)
        {
            width = viewSize.x;
        }
        content.sizeDelta = new Vector2(width, viewSize.y);
    }
    public Vector2 GetViewRealSize()
    {
        return rectTransform.rect.size;
    }
    /// <summary>
    /// 设置item到中心点，目前只实现了纵向滑动
    /// </summary>
    /// <param name="index"></param>
    public void SetItemToCenter(int index)
    {
        if (index < 0 || index >= listItems.Count) return;
        UIListviewItem item = listItems[index];
        Vector2 pos = item.rectTrans.anchoredPosition;
        if (listviewInfo.arrangement == UIListview.Arrangement.Vertical)
        {
            float centerY = 0.5f * rectTransform.sizeDelta.y - 0.5f * item.rectTrans.sizeDelta.y;
            if (Mathf.Abs(pos.y) < centerY) return;
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, Mathf.Abs(pos.y) - centerY);
        }
        else if (listviewInfo.arrangement == UIListview.Arrangement.Horizontal)
        {
            float centerX = 0.5f * rectTransform.sizeDelta.x - 0.5f * item.rectTrans.sizeDelta.x;
            content.anchoredPosition = new Vector2(centerX - Mathf.Abs(pos.x), content.anchoredPosition.y);
        }
    }
    public void SetCenter()
    {
        if (listviewInfo.arrangement == UIListview.Arrangement.Vertical)
        {
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, rectTransform.sizeDelta.y / 2 - maxPosNum / 2);
        }
        else
        {
            content.anchoredPosition = new Vector2(rectTransform.sizeDelta.x / 2 - maxPosNum / 2, content.anchoredPosition.y);
        }
    }
    /// <summary>
    /// 重新排列位置
    /// </summary>
    public void RePosition()
    {
        listTemp.Clear();
        for (int i = 0; i < listItems.Count; i++)
        {
            listTemp.Add(listItems[i]);
        }
        listItems.Clear();
        for (int i = 0; i < listTemp.Count; i++)
        {
            SetPos(listTemp[i].rectTrans);
            listItems.Add(listTemp[i]);
        }
        listTemp.Clear();
    }
    public void SetViewPosition(float percent)
    {
        if (percent <= 0) percent = 0.000001f; if (percent >= 1) percent = 0.99999f;   //防止边界刷新问题
        Vector2 pos = Vector2.zero;
        float percentHeight = percent * (content.sizeDelta.y);
        float posY = 0;
        if (percentHeight > rectTransform.sizeDelta.y)
        {
            posY = percentHeight - rectTransform.sizeDelta.y - 1;
        }
        if (posY <= 0) posY = 0.01f;
        pos = new Vector2(content.anchoredPosition.x, posY);
        content.anchoredPosition = pos;
    }
    public void RemoveItem(UIListviewItem item)
    {
        RemoveItem(item.Index);
    }
    public void RemoveItem(int index)
    {
        if (index < 0 || index >= listItems.Count) return;
        FreeItem(listItems[index]);
        for (int i = index; i < listItems.Count; i++)
        {
            listItems[i].Index = i;
        }
    }
    private void FreeItem(UIListviewItem item)
    {
        Queue<UIListviewItem> quePool = null;
        string key = RemoveClone(item.rectTrans.name);
        dicPools.TryGetValue(key, out quePool);
        if (null == quePool) quePool = new Queue<UIListviewItem>();
        quePool.Enqueue(item);
        dicPools[key] = quePool;
        item.OnRemove();
        item.rectTrans.gameObject.SetActive(false);
        listItems.Remove(item);
    }
    public void DisableScroll()
    {
        scroll.vertical = false;
        scroll.horizontal = false;
    }
    public void ResetContent()
    {
        content.anchoredPosition = new Vector2(0, 0);
    }
    /// <summary>
    /// 设置content的高度
    /// 某些情况下需要外部去修改content大小
    /// 比如公告自适应文本的高度
    /// </summary>
    /// <param name="height"></param>
    public void SetContentHeight(float height)
    {
        var viewSize = GetViewRealSize();
        viewSize.y = height;
        content.sizeDelta = viewSize;
    }
    public void ResetContentPos2Zero()
    {
        scroll.StopMovement();
        content.offsetMax = Vector2.zero;
        content.offsetMin = Vector2.zero;
    }
    /// <summary>
    /// 移除所有已经添加的Item
    /// </summary>
    public void RemoveAll()
    {
        for (int i = listItems.Count - 1; i >= 0; i--)
        {
            FreeItem(listItems[i]);
        }
    }
    private string RemoveClone(string str)
    {
        return str.Replace("(Clone)", "");
    }
}
