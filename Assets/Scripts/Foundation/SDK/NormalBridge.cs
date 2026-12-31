using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NormalBridge : SDKBridge
{
    public override void Init()
    {
    }
    public override void CallNavive(string funcName, string strData, UnityAction<string> callback = null)
    {
        string ret = string.Empty;
        if (funcName == "SelectRole")
        {
            ret = "{\"Error\":0,\"Msg\":\"\"}";
        }
        callback?.Invoke(ret);
    }
    public override void InvokCallback(string funcName, string strData)
    {
    }
}
