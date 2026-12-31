using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
[Serializable]
public class GVector2
{
    public float x;
    public float y;
    public GVector2() { }
    public GVector2(float x, float y)
    {
        this.x = x;
        this.y = y;
    }
    public Vector2 ToVector2()
    {
        return new Vector2(x, y);
    }
    public static Vector2 operator *(GVector2 gVector2, Vector2 vector2)
    {
        return new Vector2(gVector2.x * vector2.x, gVector2.y * vector2.y);
    }
    public static Vector2 operator *(GVector2 gVector2, GVector2 vector2)
    {
        return new Vector2(gVector2.x * vector2.x, gVector2.y * vector2.y);
    }
}
