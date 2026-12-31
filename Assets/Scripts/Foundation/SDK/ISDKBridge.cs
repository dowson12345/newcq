using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public interface ISDKBridge
{
    void Init();
    void RegisterCallBack(string funcName, UnityAction<string> callback);
    void CallNavive(string funcName, string strData, UnityAction<string> callback = null);
    void InvokCallback(string funcName, string strData);
}
