using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class ColorAnimation
{
    [Header("属性名称")]
    public string propertyName = string.Empty;
    [HideInInspector]
    public int propertyID = 0;
    [Header("起始颜色")]
    public Color startColor = Color.white;
    [Header("结束颜色")]
    public Color endColor = Color.white;
    [Header("变化时间")]
    public float time = 1;
    public AnimationCurve curve;

    [Header("是否循环")]
    public bool loop;
    [Header("是否启用")]
    public bool enable = true;
    [HideInInspector]
    public float stateTime = 0;
}
