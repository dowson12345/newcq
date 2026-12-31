#if UNITY_IPHONE 

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
public class IOSBridge : SDKBridge
{
    [DllImport("__Internal")]
    public static extern void NativeCall(string funcName, string strData);
    public override void Init()
    {
        base.Init();
    }
    public override void CallNavive(string funcName, string strData, UnityAction<string> callback = null)
    {
        base.CallNavive(funcName, strData, callback);
        NativeCall(funcName, strData);
    }
}
#endif
