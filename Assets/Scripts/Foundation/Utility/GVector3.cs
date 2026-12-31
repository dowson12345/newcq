using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GVector3
{
    public float x;
    public float y;
    public float z;
    public GVector3() { }
    public GVector3(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }
    public Vector2 ToVector2()
    {
        return new Vector2(x, y);
    }
    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }
    public GVector3(Vector3 v3)
    {
        this.x = v3.x;
        this.y = v3.y;
        this.z = v3.z;
    }
    public static Vector3 operator *(GVector3 gVector3, Vector3 vector3)
    {
        return new Vector3(gVector3.x * vector3.x, gVector3.y * vector3.y, gVector3.z * vector3.z);
    }
    public static Vector3 operator *(GVector3 gVector3, GVector3 vector3)
    {
        return new Vector3(gVector3.x * vector3.x, gVector3.y * vector3.y, gVector3.z * vector3.z);
    }
}