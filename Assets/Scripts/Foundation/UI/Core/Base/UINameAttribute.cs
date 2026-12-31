using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false)]
public class UINameAttribute : Attribute
{
    public string name;
    public UINameAttribute(string uiName)
    {
        name = uiName;
    }
}
