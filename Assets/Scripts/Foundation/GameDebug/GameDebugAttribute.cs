using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDebugAttribute : Attribute
{
    public Type debugType;
    public GameDebugAttribute(Type debugType)
    {
        this.debugType = debugType;
    }
}
