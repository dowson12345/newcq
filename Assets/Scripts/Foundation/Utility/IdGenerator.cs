using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 唯一id生成器
/// 先随机生成，后面要根据具体类型去生成对应id
/// </summary>
public static class IdGenerator
{
    private static int index = 1;
    public static int Generator()
    {
        return index++;
    }
}
