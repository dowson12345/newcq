using GF;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using YooAsset;

public class PanelCache
{
    public string panelName;
    public string address;
    public UIControl parent;
    public BasePanel panel;
}
public abstract class BaseDialog
{
    public string dlgName;
    public UIConfig config;
    public GameObject root;
    public GameObject displayObject;
    public UIContainer container;
    protected GameDictionary<string, PanelCache> panels;
    protected Dictionary<string, string> panlePrefabName2PanelName;
    public UIShowInfo showInfo;
    public bool Disposed { get; set; }
    public UIState state = UIState.None;
    public bool Visiable { get; private set; }
    private AssetHandle dlgHandle;
    public void OnLoad(UIConfig config)
    {
        this.config = config;
        if (config.sync)
        {
            AssetHandle handle = AssetMgr.Instance.LoadAsset(config.address);
            if (null == root)
            {
                Debug.LogError($"对话框已经销毁");
                handle.Release();
                return;
            }
            dlgHandle = handle;
            displayObject = GameObject.Instantiate(handle.AssetObject) as GameObject;
            displayObject.transform.SetParent(root.transform, false);
            displayObject.name = dlgName;
            OnInit();
            state = UIState.Loaded;
            if (root.activeSelf)
            {
                OnResume();
            }
        }
        else
        {
            AssetMgr.Instance.LoadAssetWithCallback(config.address, (handle) =>
             {
                 if (null == root)
                 {
                     Debug.LogError($"对话框已经销毁");
                     handle.Release();
                     return;
                 }
                 dlgHandle = handle;
                 displayObject = GameObject.Instantiate(handle.AssetObject) as GameObject;
                 displayObject.transform.SetParent(root.transform, false);
                 displayObject.name = dlgName;
                 OnInit();
                 state = UIState.Loaded;
                 if (root.activeSelf)
                 {
                     OnResume();
                 }
             });
        }
    }
    public virtual void OnInit()
    {
        container = displayObject.AddComponent<UIContainer>();
        container.Init();
        container.BindControl(this);
        container.SetI18N();
    }
    /// <summary>
    /// 注册panel
    /// </summary>
    /// <param name="panelName">panel名称</param>
    /// <param name="panelCls">panel绑定的类</param>
    /// <param name="address">地址</param>
    /// <param name="parentName">panel父节点</param>
    protected void RegisterPanel(string panelName, Type panelCls, string address, string parentName)
    {
        if (null == panels) panels = new GameDictionary<string, PanelCache>();
        if (null == panlePrefabName2PanelName) panlePrefabName2PanelName = new Dictionary<string, string>();
        if (!panels.TryGetValue(panelName, out PanelCache panel))
        {
            panel = new PanelCache();
            panel.panel = Activator.CreateInstance(panelCls) as BasePanel;
            panel.panel.root = GameObject.Instantiate(UIMgr.Instance.dlgRootHandle.AssetObject) as GameObject;
            panel.panel.root.GetComponent<EmptyCast>().raycastTarget = false;
            panel.panel.root.name = panelName;
            panel.panelName = panelName;
            panel.address = address;
            panel.parent = container.GetControl(parentName);
            panel.panel.root.transform.SetParent(panel.parent.transform, false);
            string[] strs = address.Split('/');
            panlePrefabName2PanelName[strs[strs.Length - 1].Replace(".prefab", "")] = panel.panelName;
            panels.Add(panelName, panel);
            panel.panel.root.SetActive(false);
        }
    }


    public BasePanel FindPanelWithPrefabName(string prefabName)
    {
        if (panels.TryGetValue(panlePrefabName2PanelName[prefabName], out PanelCache cachedPanel))
        {
            return cachedPanel.panel;
        }
        return null;
    }


    public virtual void OnResume()
    {
        Visiable = true;
        UIMgr.Instance.UIEvent.Dispatch(UIMgr.UIEvents.OnDialogOpen, dlgName);
    }
    public void TryHide()
    {
        if (!Visiable) return;
        showInfo = null;
        root.SetActive(false);
        if (state == UIState.Loaded)
        {
            OnPause();
        }
        UIMgr.Instance.UIEvent.Dispatch(UIMgr.UIEvents.OnDialogClose, dlgName);
    }
    public virtual void OnPause()
    {
        showInfo = null;
        Visiable = false;
        if (state != UIState.Loaded) return;
        if (null != panels)
        {
            for (int i = 0; i < panels.values.Count; i++)
            {
                PanelCache panelCache = panels.values[i];
                if (null != panelCache.panel && panelCache.panel.IsVisible)
                {
                    panelCache.panel.OnPause();
                }
            }
        }
    }
    public virtual void OnDestroy()
    {
        dlgHandle?.Release();
        dlgHandle = null;
        Disposed = true;
        if (state != UIState.Loaded) return;
        if (null != panels)
        {
            for (int i = 0; i < panels.values.Count; i++)
            {
                PanelCache panelCache = panels.values[i];
                if (null != panelCache.panel)
                {
                    panelCache.panel.OnDestroy();
                }
            }
        }
        AssetMgr.Instance.UnloadAsset(config.address);
    }
    public void ShowPanel(string panelName, object data = null)
    {
        if (!panels.TryGetValue(panelName, out PanelCache cachedPanel))
        {
            Debug.LogError($"Panel 配置不存在   {panelName}");
        }
        cachedPanel.panel.root.SetActive(true);
        cachedPanel.panel.OnLoad(cachedPanel, this);
        cachedPanel.panel.TryShow(data);
    }
    public void HidePanel(string panelName)
    {
        if (!panels.TryGetValue(panelName, out PanelCache cachedPanel))
        {
            Debug.LogError($"Panel 配置不存在   {panelName}");
        }
        cachedPanel.panel.root.SetActive(false);
        cachedPanel.panel.TryHide();
    }
    /// <summary>
    /// 只有对话框销毁才销毁
    /// </summary>
    /// <param name="panelName"></param>
    public void DestroyPanel(string panelName)
    {
        if (!panels.TryGetValue(panelName, out PanelCache panel))
        {
            Debug.LogError($"Panel 配置不存在   {panelName}");
        }
        GameObject.DestroyImmediate(panel.panel.root);
        panel.panel.OnDestroy();
        panel.panel = null;
    }
}

