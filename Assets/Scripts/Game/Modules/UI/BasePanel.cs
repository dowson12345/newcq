using GF;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using YooAsset;

public class BasePanel
{
    public GameObject root;
    public GameObject displayObject;
    public BaseDialog dlg;
    public UIContainer container;
    public UIState state = UIState.None;
    private object data;
    private AssetHandle panelHandle;
    private PanelCache panelCache;
    public void OnLoad(PanelCache panel, BaseDialog dlg)
    {
        if (state != UIState.None) return;
        this.panelCache = panel;
        state = UIState.Loading;
        AssetMgr.Instance.LoadAssetWithCallback(panel.address, (handle) =>
          {
              if (null == root)
              {
                  handle.Release();
                  return;
              }
              panelHandle = handle;
              displayObject = GameObject.Instantiate(handle.AssetObject) as GameObject;
              displayObject.transform.SetParent(root.transform, false);
              this.dlg = dlg;
              OnInit();
              state = UIState.Loaded;
              if (root.activeSelf)
              {
                  OnResume(data);
              }
          });
    }
    public virtual void OnInit()
    {
        container = displayObject.AddComponent<UIContainer>();
        container.Init();
        container.BindControl(this);
        container.SetI18N();
    }
    public void TryShow(object data = null)
    {
        if (state == UIState.Loaded)
        {
            OnResume(data);
        }
        else
        {
            this.data = data;
        }
    }
    public void TryHide()
    {
        root.SetActive(false);
        if (state == UIState.Loaded)
        {
            OnPause();
        }
    }
    public virtual void OnResume(object data = null)
    {

    }
    public virtual void OnPause()
    {
    }
    public virtual void OnDestroy()
    {
        panelHandle?.Release();
        GameObject.Destroy(root);
        if (null != panelCache)
        {
            AssetMgr.Instance.UnloadAsset(panelCache.address);
        }
    }

    public virtual bool IsVisible
    {
        get
        {
            if (displayObject && root.activeSelf)
            {
                return true;
            }
            return false;
        }
    }
}
