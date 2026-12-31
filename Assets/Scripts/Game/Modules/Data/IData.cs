using GF;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class IData
{
    public EventSystem<object> Event { get; private set; }

    public virtual void Init()
    {
        Event = EventSystem<object>.Create(this.GetType().FullName);
    }
    public abstract void Clear();
}

