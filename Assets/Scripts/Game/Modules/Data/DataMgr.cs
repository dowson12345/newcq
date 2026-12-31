using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DataMgr
{
    private Dictionary<Type, IData> allDatas = new Dictionary<Type, IData>();

    public IData GetData(Type type)
    {
        if (!allDatas.TryGetValue(type, out IData data))
        {
            data = Activator.CreateInstance(type) as IData;
            data.Init();
            allDatas.Add(type, data);
        }
        return data;
    }
    public T GetData<T>() where T : IData
    {
        return GetData(typeof(T)) as T;
    }
    public void ClearAll()
    {
        foreach (var item in allDatas)
        {
            item.Value.Clear();
        }
    }
}
