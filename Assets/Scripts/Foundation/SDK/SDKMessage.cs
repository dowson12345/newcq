using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class SDKMessage : MonoBehaviour
{
    public class SDKData
    {
        public string FuncName;
        public string Data;
    }
    private SDKManager sdkManager;

    public void Init(SDKManager sdkManager)
    {
        this.sdkManager = sdkManager;
    }
    public void CallGame(string strData)
    {
        SDKData data=JsonConvert.DeserializeObject<SDKData>(strData);
        sdkManager.InvokCallback(data.FuncName, data.Data);
    }
}
