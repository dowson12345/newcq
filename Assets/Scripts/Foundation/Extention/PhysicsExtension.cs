using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PhysicsExtension
{
    public static Vector2 GetBoxCollider2DCenter(this BoxCollider2D boxCollider2D)
    {
        return new Vector2(boxCollider2D.transform.position.x + boxCollider2D.offset.x, boxCollider2D.transform.position.y + boxCollider2D.offset.y);
    }
    public static bool OverlapBox(this BoxCollider2D boxCollider2D, BoxCollider2D other)
    {
        Vector2 center1 = boxCollider2D.GetBoxCollider2DCenter();
        Vector2 center2 = other.GetBoxCollider2DCenter();
        return !(Mathf.Abs(center1.x - center2.x) > boxCollider2D.size.x / 2 + other.size.x / 2 || Mathf.Abs(center1.y - center2.y) > boxCollider2D.size.y / 2 + other.size.y / 2);
    }
    public static bool OverlapBox(this BoxCollider2D boxCollider2D, Vector2 position, Vector2 radius)
    {
        Vector2 center = boxCollider2D.GetBoxCollider2DCenter();
        float halfWidth = boxCollider2D.size.x / 2;
        float halfHeight = boxCollider2D.size.y / 2;
        float x1 = Mathf.Max(center.x - halfWidth, position.x - radius.x);
        float y1 = Mathf.Min(center.y + halfHeight, position.y + radius.y);

        float x2 = Mathf.Min(center.x + halfWidth, position.x + radius.x);
        float y2 = Mathf.Max(center.y - halfHeight, position.y - radius.y);

        return x1 <= x2 && y1 >= y2;
    }
    /// <summary>
    /// 获取相交矩形，如果两个矩形相交的话
    /// 判断是否相交  x <= y && z >= w;
    /// </summary>
    /// <param name="boxCollider2D"></param>
    /// <param name="position"></param>
    /// <param name="radius"></param>
    /// <returns>Vector4(x,y,z,w)    相交矩形左上角点和右下角的点,不相交返回Vector4.zero</returns>
    public static Vector4 GetOverlapRectangle(this BoxCollider2D boxCollider2D, Vector2 position, Vector2 radius)
    {
        Vector2 center = boxCollider2D.GetBoxCollider2DCenter();
        float halfWidth = boxCollider2D.size.x / 2;
        float halfHeight = boxCollider2D.size.y / 2;
        float x1 = Mathf.Max(center.x - halfWidth, position.x - radius.x);
        float y1 = Mathf.Min(center.y + halfHeight, position.y + radius.y);

        float x2 = Mathf.Min(center.x + halfWidth, position.x + radius.x);
        float y2 = Mathf.Max(center.y - halfHeight, position.y - radius.y);

        if (x1 <= x2 && y1 >= y2)
        {
            return new Vector4(x1, y1, x2, y2);
        }
        else
        {
            return Vector4.zero;
        }
    }
    public static Vector4 GetOverlapRectangle(this BoxCollider2D boxCollider2D, Vector2 position, GVector2 radius)
    {
        Vector2 center = boxCollider2D.GetBoxCollider2DCenter();
        float halfWidth = boxCollider2D.size.x / 2;
        float halfHeight = boxCollider2D.size.y / 2;
        float x1 = Mathf.Max(center.x - halfWidth, position.x - radius.x);
        float y1 = Mathf.Min(center.y + halfHeight, position.y + radius.y);

        float x2 = Mathf.Min(center.x + halfWidth, position.x + radius.x);
        float y2 = Mathf.Max(center.y - halfHeight, position.y - radius.y);

        if (x1 <= x2 && y1 >= y2)
        {
            return new Vector4(x1, y1, x2, y2);
        }
        else
        {
            return Vector4.zero;
        }
    }

}
