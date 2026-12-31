using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class CurveAnimation
{
    [Header("曲线类型")]
    public CurveType curveType = CurveType.Dissolve;
    [HideInInspector]
    public string propertyName;
    [HideInInspector]
    public int propertyID;
    [Header("变化时间")]
    public float time = 1;
    [Header("基础值")]
    public float vaule = 1;
    public AnimationCurve curve;

    [Header("是否循环")]
    public bool loop;
    [Header("是否启用")]
    public bool enable = true;
    [HideInInspector]
    public float stateTime = 0;
}
