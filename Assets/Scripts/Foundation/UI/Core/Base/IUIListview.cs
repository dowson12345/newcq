using GF;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public interface IUIListview
{
    void InitListview(GameObject listviewGo, UIListview.CreateItemClass Create, bool infinite = false);
    List<UIListviewItem> AllItems { get; }
    UIListviewItem AddItem(GameObject itemObj, UIListview.CreateItemClass customCreate = null);
    Vector2 GetViewRealSize();
    void SetItemToCenter(int index);
    void SetCenter();
    void RePosition();
    void RemoveAll();
    void RemoveItem(UIListviewItem item);
    void RemoveItem(int index);
    void DisableScroll();
    void ResetContent();
    void SetContentHeight(float height);
    void ResetContentPos2Zero();
    void SetViewPosition(float percent);
}
