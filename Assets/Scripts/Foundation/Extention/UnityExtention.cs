using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UnityExtention
{
    public static int[] zeroIntArray = new int[0];
    public static string[] zeroStringArray = new string[0];
    public static float[] zeroFloatArray = new float[0];
    public static long[] zeroLongArray = new long[0];
    public static Vector2[] zeroVector2Array = new Vector2[0];
    public static Vector3[] zeroVector3Array = new Vector3[0];
    public static GVector3[] zeroGVector3Array = new GVector3[0];
    public static Vector2Int[] zeroVectorInt2Array = new Vector2Int[0];
    public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
    {
        T t = gameObject.GetComponent<T>();
        if (null == t)
        {
            t = gameObject.AddComponent<T>();
        }
        return t;
    }
    public static int[] ToIntArray(this string strArray)
    {
        if (string.IsNullOrEmpty(strArray))
        {
            return zeroIntArray;
        }
        string[] strs = strArray.Split('|');
        int[] ids = new int[strs.Length];
        for (int i = 0; i < strs.Length; i++)
        {
            ids[i] = int.Parse(strs[i]);
        }
        return ids;
    }
    public static List<int> ToIntList(this string strArray)
    {
        if (string.IsNullOrEmpty(strArray))
        {
            return new List<int>();
        }
        string[] strs = strArray.Split('|');
        List<int> ids = new List<int>(strs.Length);
        for (int i = 0; i < strs.Length; i++)
        {
            ids.Add(int.Parse(strs[i]));
        }
        return ids;
    }
    public static string[] ToStringArray(this string strArray)
    {
        if (string.IsNullOrEmpty(strArray))
        {
            return zeroStringArray;
        }
        string[] strs = strArray.Split('|');
        return strs;
    }

    public static float[] ToFloatArray(this string strArray)
    {
        if (string.IsNullOrEmpty(strArray))
        {
            return zeroFloatArray;
        }
        string[] strs = strArray.Split('|');
        float[] ids = new float[strs.Length];
        for (int i = 0; i < strs.Length; i++)
        {
            ids[i] = float.Parse(strs[i]);
        }
        return ids;
    }
    public static long[] ToLongArray(this string strArray)
    {
        if (string.IsNullOrEmpty(strArray))
        {
            return zeroLongArray;
        }
        string[] strs = strArray.Split('|');
        long[] ids = new long[strs.Length];
        for (int i = 0; i < strs.Length; i++)
        {
            ids[i] = long.Parse(strs[i]);
        }
        return ids;
    }
    public static Vector2[] ToVector2Array(this string strArray)
    {
        if (strArray == "0") return zeroVector2Array;
        string[] strs = strArray.Split('|');
        Vector2[] vector2s = new Vector2[strs.Length];
        for (int i = 0; i < strs.Length; i++)
        {
            vector2s[i] = strs[i].ToVector2();
        }
        return vector2s;
    }
    public static Vector3[] ToVector3Array(this string strArray)
    {
        if (strArray == "0") return zeroVector3Array;
        string[] strs = strArray.Split('|');
        Vector3[] vector3s = new Vector3[strs.Length];
        for (int i = 0; i < strs.Length; i++)
        {
            vector3s[i] = strs[i].ToVector3();
        }
        return vector3s;
    }
    public static Vector2Int[] ToVector2IntArray(this string strArray)
    {
        if (strArray == "0") return zeroVectorInt2Array;
        string[] strs = strArray.Split('|');
        Vector2Int[] vector2s = new Vector2Int[strs.Length];
        for (int i = 0; i < strs.Length; i++)
        {
            vector2s[i] = strs[i].ToVector2Int();
        }
        return vector2s;
    }
    public static GVector2[] ToGVector2Array(this string strArray)
    {
        if (strArray == "0") return new GVector2[0];
        string[] strs = strArray.Split('|');
        GVector2[] vector2s = new GVector2[strs.Length];
        for (int i = 0; i < strs.Length; i++)
        {
            vector2s[i] = strs[i].ToGVector2();
        }
        return vector2s;
    }
    public static GVector3[] ToGVector3Array(this string strArray)
    {
        if (strArray == "0") return zeroGVector3Array;
        string[] strs = strArray.Split('|');
        GVector3[] vector3s = new GVector3[strs.Length];
        for (int i = 0; i < strs.Length; i++)
        {
            vector3s[i] = strs[i].ToGVector3();
        }
        return vector3s;
    }
    /// <summary>
    /// 1=1|2=2|3=3型转成数组
    /// </summary>
    /// <param name="strDic"></param>
    /// <returns></returns>
    public static Dictionary<int, int> ToIntDictionary(this string strDic)
    {
        Dictionary<int, int> dic = new Dictionary<int, int>();
        if (strDic != "0")
        {
            string[] strs = strDic.Split('|');
            foreach (var item in strs)
            {
                string[] kv = item.Split('=');
                dic[int.Parse(kv[0])] = int.Parse(kv[1]);
            }
        }
        return dic;
    }
    /// <summary>
    /// 1=1|2=2|3=3型转成数组
    /// </summary>
    /// <param name="strDic"></param>
    /// <returns></returns>
    public static Dictionary<int, string> ToStringDictionary(this string strDic)
    {
        Dictionary<int, string> dic = new Dictionary<int, string>();
        if (strDic != "0")
        {
            string[] strs = strDic.Split('|');
            foreach (var item in strs)
            {
                string[] kv = item.Split('=');
                dic[int.Parse(kv[0])] = kv[1];
            }
        }
        return dic;
    }
    public static Dictionary<string, int> ToString2IntDictionary(this string strDic)
    {
        Dictionary<string, int> dic = new Dictionary<string, int>();
        if (strDic != "0")
        {
            string[] strs = strDic.Split('|');
            foreach (var item in strs)
            {
                string[] kv = item.Split('=');
                dic[kv[0]] = int.Parse(kv[1]);
            }
        }
        return dic;
    }
    public static Dictionary<string, string> ToString2StringDictionary(this string strDic)
    {
        Dictionary<string, string> dic = new Dictionary<string, string>();
        if (strDic != "0")
        {
            string[] strs = strDic.Split('|');
            foreach (var item in strs)
            {
                string[] kv = item.Split('=');
                dic[kv[0]] = kv[1];
            }
        }
        return dic;
    }
    /// <summary>
    /// 1=1f|2=2f|3=3f型转成数组
    /// </summary>
    /// <param name="strDic"></param>
    /// <returns></returns>
    public static Dictionary<int, float> ToFloatDictionary(this string strDic)
    {
        Dictionary<int, float> dic = new Dictionary<int, float>();
        if (strDic != "0")
        {
            string[] strs = strDic.Split('|');
            foreach (var item in strs)
            {
                string[] kv = item.Split('=');
                dic[int.Parse(kv[0])] = float.Parse(kv[1]);
            }
        }
        return dic;
    }
    /// <summary>
    /// 1=1L|2=2L|3=3L型转成字典
    /// </summary>
    /// <param name="strDic"></param>
    /// <returns></returns>
    public static Dictionary<int, long> ToLongDictionary(this string strDic)
    {
        Dictionary<int, long> dic = new Dictionary<int, long>();
        if (strDic != "0")
        {
            string[] strs = strDic.Split('|');
            foreach (var item in strs)
            {
                string[] kv = item.Split('=');
                dic[int.Parse(kv[0])] = long.Parse(kv[1]);
            }
        }
        return dic;
    }


    public static Dictionary<int, List<int>> ToListIntDictionary(this string strDic)
    {
        Dictionary<int, List<int>> dic = new Dictionary<int, List<int>>();
        if (strDic != "0")
        {
            string[] strs = strDic.Split('|');
            foreach (var item in strs)
            {
                string[] kv = item.Split('=');
                string[] ids = kv[1].Split(',');
                List<int> idList = new List<int>();
                for (int i = 0; i < ids.Length; i++)
                {
                    idList.Add(int.Parse(ids[i]));
                }
                dic[int.Parse(kv[0])] = idList;
            }
        }
        return dic;
    }

    public static GVector2 ToGVector2(this string strVector2)
    {
        if (strVector2 == "0") return new GVector2();
        string[] strs = strVector2.Split(':');
        GVector2 vector2 = new GVector2(float.Parse(strs[0]), float.Parse(strs[1]));
        return vector2;
    }
    public static GVector3 ToGVector3(this string strVector3)
    {
        if (strVector3 == "0") return new GVector3();
        string[] strs = strVector3.Split(':');
        GVector3 vector3 = new GVector3(float.Parse(strs[0]), float.Parse(strs[1]), float.Parse(strs[2]));
        return vector3;
    }
    public static Vector2 ToVector2(this string strVector2)
    {
        if (strVector2 == "0") return Vector2.zero;
        string[] strs = strVector2.Split(':');
        Vector2 vector2 = new Vector2(float.Parse(strs[0]), float.Parse(strs[1]));
        return vector2;
    }
    public static Vector3 ToVector3(this string strVector3)
    {
        if (strVector3 == "0") return Vector3.zero;
        string[] strs = strVector3.Split(':');
        Vector3 vector3 = new Vector3(float.Parse(strs[0]), float.Parse(strs[1]), float.Parse(strs[2]));
        return vector3;
    }
    public static Vector2Int ToVector2Int(this string strVector2)
    {
        if (strVector2 == "0") return Vector2Int.zero;
        string[] strs = strVector2.Split(':');
        Vector2Int vector2 = new Vector2Int(int.Parse(strs[0]), int.Parse(strs[1]));
        return vector2;
    }
    public static string GetVector2String(this Vector2 vector2)
    {
        return vector2.x.ToString() + ":" + vector2.y.ToString();
    }
    public static string GetGVector2String(this GVector2 vector2)
    {
        return vector2.x.ToString() + ":" + vector2.y.ToString();
    }
    public static Vector2 ToVector2(this Vector3 vector3)
    {
        return new Vector2(vector3.x, vector3.y);
    }
    public static float ToFloat(this string str)
    {
        if (!float.TryParse(str, out float result))
        {
            Debug.LogError("转成Float出错  " + str);
        }
        return result;
    }
    public static int ToInt(this string str)
    {
        if (!int.TryParse(str, out int result))
        {
            Debug.LogError("转成Int出错  " + str);
        }
        return result;
    }
    public static long ToLong(this string str)
    {
        if (!long.TryParse(str, out long result))
        {
            Debug.LogError("转成Long出错  " + str);
        }
        return result;
    }
    public static Color ToColor(this string str)
    {
        string[] strs = str.Split('|');
        if (strs.Length < 4)
        {
            Debug.LogError("颜色长度错误  " + str);
        }
        return new Color(strs[0].ToFloat(), strs[1].ToFloat(), strs[2].ToFloat(), strs[3].ToFloat());
    }
    public static void ResetLocal(this Transform transform)
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }
    public static Vector2 Add(this Vector2 vector2, Vector3 vector3)
    {
        vector2.x += vector3.x;
        vector2.y += vector3.y;
        return vector2;
    }
    public static Vector3 Add(this Vector3 vector3, Vector2 vector2)
    {
        Vector3 outV = Vector3.zero;
        outV.x = vector3.x + vector2.x;
        outV.y = vector3.y + vector2.y;
        outV.z = vector3.z;
        return outV;
    }
    public static Vector3 Add(this Vector3 vector3, GVector2 vector2)
    {
        Vector3 outV = Vector3.zero;
        outV.x = vector3.x + vector2.x;
        outV.y = vector3.y + vector2.y;
        outV.z = vector3.z;
        return outV;
    }
    public static void SetLayer(this GameObject gameObject, int layer, bool withChild)
    {
        gameObject.layer = layer;
        if (withChild)
        {
            Transform[] trans = gameObject.transform.GetComponentsInChildren<Transform>(true);
            foreach (var item in trans)
            {
                item.gameObject.layer = layer;
            }
        }
    }

    public static void SetParentAndNormallizeLocalTransform(Transform self, Transform parent)
    {
        if (null != self && null != parent)
        {
            self.SetParent(parent, false);
            self.localPosition = Vector3.zero;
            self.localRotation = Quaternion.identity;
        }
    }
}
