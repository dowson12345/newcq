using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public struct PendingVFX : System.IComparable<PendingVFX>
{
    public int id;
    public VFX vfx;
    public float startAt;
    public bool alive;
    public byte managerType;
    public VFXTriggerInfo triggerInfo;
    public int CompareTo(PendingVFX other)
    {
        return startAt.CompareTo(other.startAt);
    }
}

