#if UNITY_ANDROID
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class AndroidBridge : SDKBridge
{
    private AndroidJavaClass jc = null;
    private AndroidJavaObject jo = null;
    public override void Init()
    {
        base.Init();
        jc = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        jo = jc.GetStatic<AndroidJavaObject>("currentActivity");
    }
    public override void CallNavive(string funcName, string strData, UnityAction<string> callback = null)
    {
        base.CallNavive(funcName, strData, callback);
        jo.Call("NativeCall", funcName, strData);
    }
}
#endif
