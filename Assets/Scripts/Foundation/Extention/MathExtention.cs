using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 数学相关拓展
/// </summary>
public static class MathExtention
{
    /// <summary>
    /// 打乱数组
    /// </summary>
    /// <typeparam name="t"></typeparam>
    /// <param name="TList"></param>
    /// <returns></returns>
    public static List<T> DisorderItems<T>(this List<T> TList)  // 打乱 泛型列表项目
    {
        List<T> newList = new List<T>();
        Random Rand = new Random();
        foreach (var item in TList)
        {
            newList.Insert(Rand.Next(newList.Count()), item);
        }
        return newList;
    }
}
