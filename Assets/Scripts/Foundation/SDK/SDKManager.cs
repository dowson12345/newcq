using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;

public class SDKManager : ISDKBridge
{
    public ISDKBridge sdkBridge;
    private static SDKManager instance;
    public static SDKManager Instance => instance ?? (instance = new SDKManager());
    public Dictionary<string, string> Infos { get; set; } = new Dictionary<string, string>();
    public void Init()
    {
        GameObject gameObject = new GameObject("SDKManager");
        GameObject.DontDestroyOnLoad(gameObject);
        SDKMessage sDKMessage = gameObject.AddComponent<SDKMessage>();
        sDKMessage.Init(this);
    }
    public void InitBridge(Action action)
    {
        action?.Invoke();
        sdkBridge.Init();
    }
    public void CallNavive(string funcName, string strData, UnityAction<string> callback = null)
    {
        sdkBridge?.CallNavive(funcName, strData, callback);
    }

    public void InvokCallback(string funcName, string strData)
    {
        sdkBridge?.InvokCallback(funcName, strData);
    }
    public void SDKInit(string strData, UnityAction<string> callback = null)
    {
        sdkBridge.CallNavive("SDKInit", strData, callback);
    }
    public void Login(string strData, UnityAction<string> callback = null)
    {
        sdkBridge.CallNavive("Login", strData, callback);
    }
    public void CreateRole(string strData, UnityAction<string> callback = null)
    {
        sdkBridge.CallNavive("CreateRole", strData, callback);
    }
    /// <summary>
    /// sdk选择角色
    /// </summary>
    /// <param name="roleData"></param>
    /// <param name="callback">{"Error":0,"Data":""}</param>
    public void SelectRole(string roleData, UnityAction<string> callback = null)
    {
        sdkBridge.CallNavive("SelectRole", roleData, callback);
    }
    public void Logout(string strData, UnityAction<string> callback = null)
    {
        sdkBridge.CallNavive("Logout", strData, callback);
    }
    public void Pay(string payData, UnityAction<string> callback = null)
    {
        sdkBridge.CallNavive("Pay", payData, callback);
    }

    public void RegisterCallBack(string funcName, UnityAction<string> callback)
    {
        sdkBridge.RegisterCallBack(funcName, callback);
    }
}
