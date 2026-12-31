using GF;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static GF.UIListview;

public class UIListviewInfinite : IUIListview
{
    private ListviewInfo listviewInfo;
    private ScrollRect scroll;
    public RectTransform rectTransform;
    private RectTransform content;
    private UIListview.CreateItemClass create;
    public List<UIListviewItem> AllItems => throw new System.NotImplementedException();
    private bool init;
    private Vector2 cellSize;
    private int maxViewCount = 5; //最大可见行数
    private int perLineNum = 2;        //每行个数
    private int maxReuseItemNum;        //最大数量的item
    private int nowReuseItemNum;        //当前数量item
    private GameObject tempItemObj;    //复用item模板缓存
    private int nowDataCount = 0;
    private int curScrollPerLineIndex = -1;  //当前开始显示行或者列的index
    private Queue<UIListviewItem> pools = new Queue<UIListviewItem>();
    private List<UIListviewItem> listItemUsing = new List<UIListviewItem>();
    public UIListview.OnUpdateItem onUpdateItem;
    public UIListviewInfinite(ListviewInfo listviewInfo)
    {
        this.listviewInfo = listviewInfo;
    }
    public void InitListview(GameObject listviewGo, UIListview.CreateItemClass create, bool infinite = false)
    {
        this.create = create;
        scroll = listviewGo.GetComponent<ScrollRect>();
        scroll.onValueChanged.AddListener(OnValueChanged);
        content = listviewGo.transform.Find("Viewport/Content").GetComponent<RectTransform>();
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(0, 1);
        content.pivot = new Vector2(0, 1);
        rectTransform = listviewGo.GetComponent<RectTransform>();
    }

    private void OnValueChanged(Vector2 value)
    {
        int curIndex;
        if (listviewInfo.arrangement == Arrangement.Horizontal)
        {
            if (value.x <= 0)
            {
                curIndex = 0;
            }
            else if (value.x > 1)
            {
                curIndex = Mathf.CeilToInt((float)nowDataCount / (float)perLineNum) - maxViewCount;
            }
            else
            {
                curIndex = GetCurScrollPerLineIndex();
            }
        }
        else
        {
            if (value.y >= 1)
            {
                curIndex = 0;
            }
            else if (value.y <= 0)
            {
                curIndex = Mathf.CeilToInt((float)nowDataCount / (float)perLineNum) - maxViewCount;
            }
            else
            {
                curIndex = GetCurScrollPerLineIndex();
            }
        }

        SetUpdateItemForInfinite(curIndex);
    }
    /// <summary>
    /// 根据Content偏移,计算当前开始显示所在数据列表中的行或列
    /// </summary>
    /// <returns></returns>
    private int GetCurScrollPerLineIndex()
    {
        switch (listviewInfo.arrangement)
        {
            case Arrangement.Horizontal: //水平方向
                return Mathf.FloorToInt(Mathf.Abs(content.anchoredPosition.x) / (cellSize.x + listviewInfo.spacingSize.x));

            case Arrangement.Vertical://垂着方向
                return Mathf.FloorToInt(Mathf.Abs(content.anchoredPosition.y) / (cellSize.y + listviewInfo.spacingSize.y));
        }
        return 0;
    }
    /// <summary>
    /// 更新面板
    /// </summary>
    /// <param name="curIndex">当前开始显示行</param>
    private void SetUpdateItemForInfinite(int curIndex)
    {
        if (curIndex < 0)
        {
            return;
        }
        curScrollPerLineIndex = curIndex;
        int startDataIndex = curScrollPerLineIndex * perLineNum;
        int endDataIndex = (curScrollPerLineIndex + maxViewCount) * perLineNum;
        //移除区域之外的item
        for (int i = listItemUsing.Count - 1; i >= 0; i--)
        {
            UIListviewItem item = listItemUsing[i];
            int index = item.Index;
            if (index < startDataIndex || index >= endDataIndex)
            {
                item.Index = -1;
                listItemUsing.Remove(item);
                pools.Enqueue(item);
                item.container.gameObject.SetActive(false);
            }
        }
        //显示需要显示的item
        for (int i = startDataIndex; i < endDataIndex; i++)
        {
            if (i >= nowDataCount)
            {
                continue;
            }
            if (IsExistingData(i))
            {
                continue;
            }
            AddItemForReUse(i);
        }
    }
    List<int> indexs = new List<int>();
    /// <summary>
    /// 是否已经存在该条数据item
    /// </summary>
    /// <param name="dataIndex"></param>
    /// <returns></returns>
    private bool IsExistingData(int dataIndex)
    {
        if (listItemUsing == null || listItemUsing.Count <= 0)
        {
            return false;
        }
        indexs.Clear();
        foreach (var item in listItemUsing)
        {
            indexs.Add(item.Index);
        }
        for (int i = 0; i < listItemUsing.Count; i++)
        {
            if (listItemUsing[i].Index == dataIndex)
            {
                return true;
            }
        }
        return false;
    }
    public void InitItems(GameObject go)
    {
        if (go.activeSelf) go.SetActive(false);
        //计算需要的最大可见数量，行数，网格大小等
        cellSize = go.GetComponent<RectTransform>().sizeDelta;
        if (listviewInfo.arrangement == Arrangement.Vertical)
        {
            maxViewCount = Mathf.CeilToInt(rectTransform.sizeDelta.y / (listviewInfo.spacingSize.y + cellSize.y)) + 1;  //最大可见行数
            perLineNum = (listviewInfo.spacingSize.x + cellSize.x) > rectTransform.sizeDelta.x ? 1 : Mathf.FloorToInt(rectTransform.sizeDelta.x / (listviewInfo.spacingSize.x + cellSize.x));        //每行个数
        }
        else if (listviewInfo.arrangement == Arrangement.Horizontal)
        {
            maxViewCount = Mathf.CeilToInt(rectTransform.sizeDelta.x / (listviewInfo.spacingSize.x + cellSize.x)) + 1;  //最大可见行数
            perLineNum = (listviewInfo.spacingSize.y + cellSize.y) > rectTransform.sizeDelta.y ? 1 : Mathf.FloorToInt(rectTransform.sizeDelta.y / (listviewInfo.spacingSize.y + cellSize.y));        //每行个数
        }
        maxReuseItemNum = maxViewCount * perLineNum;
        tempItemObj = go;
    }
    public UIListviewItem AddItem(GameObject itemObj, UIListview.CreateItemClass customCreate = null)
    {
        if (!init)
        {
            InitItems(itemObj);
            init = true;
        }
        CheckNum();
        if (pools.Count <= 0)
        {
            SetDataCount(nowDataCount + 1);
            return null;
        }
        UIListviewItem item = pools.Dequeue();
        listItemUsing.Add(item);
        item.Index = nowDataCount;
        onUpdateItem?.Invoke(item, item.Index);
        SetItemPostionForReUse(item);
        item.OnAdd();
        item.container.gameObject.SetActive(true);
        SetDataCount(nowDataCount + 1);
        return item;
    }
    private void AddItemForReUse(int index)
    {
        CheckNum();
        UIListviewItem item = null;
        if (pools.Count > 0)
        {
            item = pools.Dequeue();
        }
        listItemUsing.Add(item);
        item.Index = index;
        onUpdateItem?.Invoke(item, item.Index);
        SetItemPostionForReUse(item);
        item.container.gameObject.SetActive(true);
        SetContentSize();
    }
    private void CheckNum()
    {
        if (nowReuseItemNum < maxReuseItemNum)
        {
            nowReuseItemNum++;
            GameObject obj = GameObject.Instantiate(tempItemObj);
            UIListviewItem temp = create();
            RectTransform rectTransform = obj.GetComponent<RectTransform>();
            rectTransform.name = RemoveClone(rectTransform.name);
            SetAnchorAndPiovt(rectTransform);
            rectTransform.SetParent(content, false);
            tempItemObj.SetActive(false);
            temp.Init(rectTransform);
            temp.OnInit();
            SetAnchorAndPiovt(temp.rectTrans);
            pools.Enqueue(temp);
        }
    }
    /// <summary>
    /// 设置元素坐标
    /// </summary>
    /// <param name="temp"></param>
    public void SetItemPostionForReUse(UIListviewItem temp)
    {
        float thisLineNum = temp.Index % perLineNum;
        float x = 0;
        float y = 0;
        switch (listviewInfo.arrangement)
        {
            case Arrangement.Horizontal: //水平方向
                x = Mathf.FloorToInt((float)temp.Index / (float)perLineNum) * (cellSize.x + listviewInfo.spacingSize.x) + 1;
                y = -thisLineNum * (cellSize.y + listviewInfo.spacingSize.y) - 2;
                break;

            case Arrangement.Vertical://垂着方向
                x = thisLineNum * (cellSize.x + listviewInfo.spacingSize.x) + 1;
                y = -Mathf.FloorToInt((float)temp.Index / perLineNum) * (cellSize.y + listviewInfo.spacingSize.y) - 2;
                break;
        }
        temp.rectTrans.anchoredPosition3D = new Vector3(x, y, 0);
    }
    /// <summary>
    /// 设置添加物体的锚点和对齐锚点
    /// </summary>
    /// <param name="rectTrans"></param>
    private void SetAnchorAndPiovt(RectTransform rectTrans)
    {
        rectTrans.pivot = new Vector2(0, 1);
        rectTrans.anchorMin = new Vector2(0, 1);
        rectTrans.anchorMax = new Vector2(0, 1);
    }
    /// <summary>
    /// 设置ListView位置
    /// </summary>
    /// <param name="percent">0-1</param>
    public void SetViewPosition(float percent)
    {
        if (percent <= 0) percent = 0.000001f; if (percent >= 1) percent = 0.99999f;   //防止边界刷新问题
        Vector2 pos = Vector2.zero;

        if (listviewInfo.arrangement == Arrangement.Vertical)
        {
            float posY = percent * (content.sizeDelta.y - rectTransform.sizeDelta.y) - 1;
            if (posY <= 0) posY = 0.01f;
            pos = new Vector2(content.anchoredPosition.x, posY);
            content.anchoredPosition = pos;
            OnValueChanged(new Vector2(0, percent));
        }
        else if (listviewInfo.arrangement == Arrangement.Horizontal)
        {
            float posX = -(percent * (content.sizeDelta.x - rectTransform.sizeDelta.x) - 1);
            if (posX > 0) posX = 0.01f;
            pos = new Vector2(posX, content.anchoredPosition.y);
            content.anchoredPosition = pos;
            OnValueChanged(new Vector2(percent, 0));
        }
    }
    public void DisableScroll()
    {
    }

    public Vector2 GetViewRealSize()
    {
        return rectTransform.rect.size;
    }

    public void RemoveAll()
    {
        SetContentSize(Vector2.zero);
        SetDataCount(0);
        for (int i = listItemUsing.Count - 1; i >= 0; i--)
        {
            UIListviewItem temp = listItemUsing[i];
            temp.OnRemove();
            listItemUsing.RemoveAt(i);
            pools.Enqueue(temp);
            temp.container.gameObject.SetActive(false);
        }
    }

    public void RemoveItem(UIListviewItem item)
    {
    }

    public void RemoveItem(int index)
    {
    }

    public void RePosition()
    {
        SetViewPosition(0f);
    }

    public void ResetContent()
    {
    }

    public void ResetContentPos2Zero()
    {
    }

    public void SetItemToCenter(int index)
    {
        if (index < 0 || index >= nowDataCount) return;
        Vector2 viewSize = GetViewRealSize();
        switch (listviewInfo.arrangement)
        {
            case Arrangement.Horizontal: //水平方向
                float x = Mathf.FloorToInt((float)index / (float)perLineNum) * (cellSize.x + listviewInfo.spacingSize.x) - cellSize.x / 2 - listviewInfo.spacingSize.x - viewSize.x / 2;
                Vector2 pos = new Vector2(-x, content.anchoredPosition.y);
                content.anchoredPosition = pos;
                OnValueChanged(new Vector2(Mathf.Abs(x / content.sizeDelta.x), 0));
                break;

            case Arrangement.Vertical://垂着方向
                float y = -Mathf.FloorToInt((float)index / perLineNum) * (cellSize.y + listviewInfo.spacingSize.y) - cellSize.y / 2 - listviewInfo.spacingSize.y - viewSize.y / 2;
                Vector2 pos1 = new Vector2(content.anchoredPosition.x, -y);
                content.anchoredPosition = pos1;
                OnValueChanged(new Vector2(Mathf.Abs(y / Mathf.Max(0, 0.0001f, content.sizeDelta.y)), 0));
                break;
        }
    }
    public void SetCenter()
    {
    }
    public void SetContentHeight(float height)
    {
    }
    public void SetDataCount(int count)
    {
        if (nowDataCount == count)
        {
            return;
        }
        nowDataCount = count;
        SetContentSize();
    }
    /// <summary>
    /// 设置content大小
    /// </summary>
    private void SetContentSize()
    {
        Vector2 sizeDelta = content.sizeDelta;
        sizeDelta.y = Mathf.CeilToInt((float)nowDataCount / (float)perLineNum) * (cellSize.y + listviewInfo.spacingSize.y);
        content.sizeDelta = sizeDelta;

        int lineCount = Mathf.CeilToInt((float)nowDataCount / (float)perLineNum);
        var viewSize = GetViewRealSize();

        switch (listviewInfo.arrangement)
        {
            case Arrangement.Horizontal:
                var width = cellSize.x * lineCount + listviewInfo.spacingSize.x * (lineCount - 1);
                content.sizeDelta = new Vector2(width, viewSize.y);
                break;

            case Arrangement.Vertical:
                var height = cellSize.y * lineCount + listviewInfo.spacingSize.y * (lineCount - 1);
                content.sizeDelta = new Vector2(viewSize.x, height);
                break;
        }
    }
    public void SetContentSize(Vector2 size)
    {
        content.sizeDelta = size;
    }
    private string RemoveClone(string str)
    {
        return str.Replace("(Clone)", "");
    }
}
