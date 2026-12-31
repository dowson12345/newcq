using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public interface IMessageHandle
{
    void Run(object msg);
}

public abstract class IMessageHandle<T> : IMessageHandle where T : class
{
    public void Run(object msg)
    {
        OnMessage(msg as T);
    }
    public abstract void OnMessage(T msg);
}
