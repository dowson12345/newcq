using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SDKBridge : ISDKBridge
{
    protected Dictionary<string, UnityAction<string>> callbacks = new Dictionary<string, UnityAction<string>>();
    public virtual void Init()
    {

    }
    public virtual void RegisterCallBack(string funcName, UnityAction<string> callback)
    {
        callbacks[funcName] = callback;
    }
    public virtual void CallNavive(string funcName, string strData, UnityAction<string> callback = null)
    {
        if (null == callback) return;
        callbacks[funcName] = callback;
    }
    public virtual void InvokCallback(string funcName, string strData)
    {
        if (callbacks.TryGetValue(funcName, out var callback))
        {
            callback?.Invoke(strData);
        }
    }
}
