using GF;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YooAsset;

public enum UILayer
{
    Scene = 1,
    Hud = 2,
    Bottom = 3,
    Middle = 4,
    Alert = 5,
    Top = 6
}
public class UIShowInfo
{
    public string panelName;
    public object customData;
    /// <summary>
    /// 打开这个对话框的来源对话框
    /// </summary>
    public string sourceDialog;
}
public enum UIState
{
    None = 1,
    Loading = 2,
    Loaded = 3
}
public class UIMgr
{
    public class UIEvents
    {
        public const int OnDialogOpen = 1;
        public const int OnDialogClose = 2;
        public const int OnListviewRefresh = 3;
        public const int OnCantOpen = 4;
    }
    private static UIMgr instance;
    public static UIMgr Instance => instance;
    public GameObject uiRoot;
    /// <summary>
    /// UI屏幕设计尺寸
    /// </summary>
    public Vector2 UITargerSize { get; private set; }
    public UnityEngine.EventSystems.EventSystem EventSystem { get; private set; }
    private Dictionary<string, BaseDialog> dicDialogs = new Dictionary<string, BaseDialog>();
    private Dictionary<string, UIConfig> dicUIConfigs = new Dictionary<string, UIConfig>();
    private Dictionary<int, RectTransform> dicLayers = new Dictionary<int, RectTransform>();
    public AssetHandle dlgRootHandle;
    private List<RaycastResult> results = new List<RaycastResult>();
    private PointerEventData eventDataCurrentPosition;
    public EventSystem<string> UIEvent { get; set; }
    private Dictionary<int, List<BaseDialog>> layerDialogs = new Dictionary<int, List<BaseDialog>>();
    /// <summary>
    /// 不可打开的面板
    /// </summary>
    private HashSet<string> cantOpenDlgs = new HashSet<string>();
    public void Init(Camera uiCamera)
    {
        instance = this;
        UIEvent = EventSystem<string>.Create("UIEvent");
        //非editor防止白图
#if !UNITY_EDITOR
            Canvas.GetDefaultCanvasMaterial().SetTexture("_MainTex", Texture2D.blackTexture);
#endif
        eventDataCurrentPosition = new PointerEventData(UnityEngine.EventSystems.EventSystem.current);
        UITargerSize = new Vector2(750 * Screen.width / Screen.height, 750);
        string url = "Assets/ResourcesAB/Prefabs/UIRoot.prefab";
        AssetHandle loadedAsset = AssetMgr.Instance.LoadAsset(url);
        uiRoot = GameObject.Instantiate(loadedAsset.AssetObject) as GameObject;
        loadedAsset.Release();
        EventSystem = uiRoot.GetComponentInChildren<UnityEngine.EventSystems.EventSystem>();
        dlgRootHandle = AssetMgr.Instance.LoadAsset("Assets/ResourcesAB/Prefabs/DialogRoot.prefab");
        dicLayers.Add((int)UILayer.Hud, uiRoot.transform.Find("Hud").GetComponent<RectTransform>());
        dicLayers.Add((int)UILayer.Bottom, uiRoot.transform.Find("Bottom").GetComponent<RectTransform>());
        dicLayers.Add((int)UILayer.Middle, uiRoot.transform.Find("Middle").GetComponent<RectTransform>());
        dicLayers.Add((int)UILayer.Alert, uiRoot.transform.Find("Alert").GetComponent<RectTransform>());
        dicLayers.Add((int)UILayer.Top, uiRoot.transform.Find("Top").GetComponent<RectTransform>());
        foreach (var item in dicLayers)
        {
            Canvas canvas = item.Value.GetComponent<Canvas>();
            canvas.GetComponent<CanvasScaler>().matchWidthOrHeight = 1;
            if (null != canvas)
            {
                canvas.worldCamera = uiCamera;
                CanvasScaler canvasScaler = canvas.GetComponent<CanvasScaler>();
                float s = (float)Screen.width / Screen.height;
                if (s >= 16f / 9)
                {
                    canvasScaler.matchWidthOrHeight = 1;
                    canvasScaler.referenceResolution = new Vector2(1334, 750);
                }
                else
                {
                    canvasScaler.matchWidthOrHeight = 0;
                    canvasScaler.referenceResolution = new Vector2(1500, 750);
                }
            }
        }
    }
    public void HideDialog(string dlgName)
    {
        if (!dicDialogs.TryGetValue(dlgName, out BaseDialog dialog))
            return;
        dialog.TryHide();
    }
    /// <summary>
    /// 显示对话框
    /// 这里是异步操作，暂时隐藏和销毁不考虑，遇到问题再缓存操作
    /// </summary>
    /// <param name="dlgName"></param>
    public void ShowDialog(string dlgName, UIShowInfo uIShowInfo = null)
    {
        if (cantOpenDlgs.Contains(dlgName))
        {
            UIEvent.Dispatch(UIEvents.OnCantOpen, dlgName);
            return;
        }
        if (dicDialogs.TryGetValue(dlgName, out BaseDialog dialog))
        {
            dialog.showInfo = uIShowInfo;
            dialog.root.SetActive(true);
            if (dialog.state == UIState.Loaded)
            {
                if (!dialog.Visiable)
                    dialog.OnResume();
            }
        }
        else
        {
            if (!dicUIConfigs.TryGetValue(dlgName, out UIConfig config))
            {
                Debug.LogError($"对话框name={dlgName} 配置文件不存在");
                return;
            }
            if (dicLayers.TryGetValue((int)config.layer, out RectTransform layer))
            {
                dialog = Activator.CreateInstance(config.cls) as BaseDialog;
                dialog.dlgName = dlgName;
                dicDialogs.Add(dlgName, dialog);
                dialog.showInfo = uIShowInfo;
                dialog.root = GameObject.Instantiate(dlgRootHandle.AssetObject) as GameObject;
                dialog.root.name = dlgName + "_Root";
                EmptyCast emptyCast = dialog.root.GetComponent<EmptyCast>();
                emptyCast.raycastTarget = config.modal;
                dialog.root.transform.SetParent(layer, false);
                dialog.OnLoad(config);
                InsterDlg(config.layer, dialog);
            }
            else
            {
                Debug.LogError("层级不存在 " + config.layer.ToString());
            }
        }
    }
    private void InsterDlg(int uILayer, BaseDialog dlg)
    {
        if (!layerDialogs.TryGetValue(uILayer, out List<BaseDialog> dialogs))
        {
            dialogs = new List<BaseDialog>();
            layerDialogs[uILayer] = dialogs;
        }
        if (dialogs.Count == 0)
        {
            dialogs.Add(dlg);
        }
        else
        {
            bool isInsert = false;
            for (int i = 0; i < dialogs.Count; i++)
            {
                BaseDialog nowDlg = dialogs[i];
                if (dlg.config.sortOrder <= nowDlg.config.sortOrder)
                {
                    dialogs.Insert(i, dlg);
                    dlg.root.transform.SetSiblingIndex(nowDlg.root.transform.GetSiblingIndex());
                    isInsert = true;
                    break;
                }
            }
            if (!isInsert)
            {
                dialogs.Add(dlg);
                dlg.root.transform.SetAsLastSibling();
            }
        }
    }
    public void DestroyDialog(string dlgName)
    {
        if (!dicDialogs.TryGetValue(dlgName, out BaseDialog dialog))
            return;
        if (layerDialogs.TryGetValue(dialog.config.layer, out List<BaseDialog> dialogs))
        {
            dialogs.Remove(dialog);
        }
        dialog.TryHide();
        dialog.OnDestroy();
        GameObject.DestroyImmediate(dialog.root);
        dicDialogs.Remove(dlgName);
    }

    public void ShowConfirm(string msgKey, Action confirm, Action cancle = null, bool showAgain = false, Action<bool> notAgainCb = null)
    {
        UIShowInfo info = new UIShowInfo();
        info.customData = new CommonTipsParam(msgKey, confirm, cancle, showAgain, notAgainCb);
        ShowDialog(UIRegister.DialogSecondTips, info);
    }

    /// <summary>
    /// 显示带“不再提示”选项的确认框
    /// </summary>
    /// <param name="msgKey"></param>
    /// <param name="confirm"></param>
    /// <param name="cancle"></param>
    /// <param name="showAgain"></param>
    /// <param name="notAgainCb"></param>
    public void ShowSelectNotShowAgainConfirm(string msgKey, Action confirm, Action cancle = null, bool showAgain = false, Action<bool> notAgainCb = null)
    {
        UIShowInfo info = new UIShowInfo();
        info.customData = new CommonTipsParam(msgKey, confirm, cancle, showAgain, notAgainCb);
        ShowDialog(UIRegister.DialogHuoBiBuZuTiShi, info);
    }

    public void ShowConfirmWithDiamond(int id, int numNeed, string msgKey, Action confirm, Action cancle = null)
    {
        UIShowInfo info = new UIShowInfo();
        info.customData = new CommonTipsParamWithDiamond(id, numNeed, msgKey, confirm, cancle);
        ShowDialog(UIRegister.DialogConfimeZuanshiTiShi, info);
    }
    /// <summary>
    /// 显示消耗提示
    /// </summary>
    /// <param name="msgKey"></param>
    /// <param name="confirm"></param>
    /// <param name="cancle"></param>
    /// <param name="id">消耗物品ID</param>
    /// <param name="num">消耗物品数量</param>
    public void ShowConsume(string msgKey, Action confirm, Action cancle, int id, int num = 1)
    {
        UIShowInfo info = new UIShowInfo();
        info.customData = new ConsumeTipsParam(msgKey, confirm, cancle, id, num);
        ShowDialog(UIRegister.DialogXiaoHaoTiShi, info);
    }

    public void ShowOperate(string oName)
    {
        UIShowInfo info = new UIShowInfo();
        info.customData = oName;
        if (IsVisible(UIRegister.DialogOprateTips))
        {
            HideDialog(UIRegister.DialogOprateTips);
        }
        ShowDialog(UIRegister.DialogOprateTips, info);
    }

    public void ShowTextMessage(string oName)
    {
        UIShowInfo info = new UIShowInfo();
        info.customData = oName;
        if (IsVisible(UIRegister.DialogTextMessage))
        {
            HideDialog(UIRegister.DialogTextMessage);
        }
        ShowDialog(UIRegister.DialogTextMessage, info);
    }

    public void RegisterUI(UIConfig config)
    {
        dicUIConfigs[config.dialogName] = config;
    }

    public RectTransform GetLayer(UILayer uILayer)
    {
        return dicLayers[(int)uILayer];
    }

    public bool IsVisible(string dlgName)
    {
        if (!dicDialogs.TryGetValue(dlgName, out BaseDialog dialog))
        {
            return false;
        }
        return dialog.Visiable && dialog.displayObject;
    }

    /// <summary>
    /// 一般不要用这个方法，严格来说禁止外部去引用一个对话框对话
    /// 这里主要给引导用
    /// </summary>
    /// <param name="dlgName"></param>
    public BaseDialog GetDialog(string dlgName)
    {
        dicDialogs.TryGetValue(dlgName, out BaseDialog dialog);
        return dialog;
    }

    /// <summary>
    /// 点击在ui上
    /// </summary>
    /// <returns></returns>
    public bool IsTouchOnUI()
    {
        if (Input.touchCount > 0 || Input.GetMouseButton(0))
        {
            Vector2 mousePos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            eventDataCurrentPosition.pressPosition = mousePos;
            eventDataCurrentPosition.position = mousePos;
            results.Clear();
            UnityEngine.EventSystems.EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
            return results.Count > 0;
        }
        return false;
    }
    //隐藏所有对话框
    public void HideAllDialog()
    {
        foreach (var item in dicDialogs)
        {
            HideDialog(item.Key);
        }
    }

    /// <summary>
    /// 场景退出的时候，是否需要关闭对话框
    /// </summary>
    public void CheckHideOnSceneExit()
    {
        foreach (var item in dicUIConfigs)
        {
            if (item.Value.needCloseOnSceneEixit)
            {
                HideDialog(item.Key);
            }
        }
    }
    /// <summary>
    /// 注册不可打开面板
    /// </summary>
    public void AddCantOpen(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        cantOpenDlgs.Add(name);
    }
    /// <summary>
    /// 清理不可打开面板
    /// </summary>
    public void DelCantOpen(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        cantOpenDlgs.Remove(name);
    }
}
