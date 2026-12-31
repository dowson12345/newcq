using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class VFXInstancePool : GameObjectPool<VFXInstancePool, VFXInstance>
{
    private int maxCount;
    public VFXInstancePool(Transform parent, string poolName, string address, int initialPoolCount, int maxCount, bool autoLoad = true) : base(parent, poolName, address, initialPoolCount, autoLoad)
    {
        this.maxCount = maxCount;
    }
    public override VFXInstance Fetch()
    {
        if (RunningCount() >= maxCount)
        {
            return null;
        }
        else
        {
            return base.Fetch();
        }
    }
}

