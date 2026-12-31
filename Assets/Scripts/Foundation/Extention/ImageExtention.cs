using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GF;
using UnityEngine;

public static class ImageExtention
{
    /// <summary>
    /// 设置repeat图片数量
    /// </summary>
    /// <param name="image"></param>
    /// <param name="singleValue">单个尺寸</param>
    /// <param name="count"></param>
    /// <param name="isHorizontal">是否横向布局</param>
    public static void SetRepeatCount(this UIImage image, Vector2 singleValue, int count, bool isHorizontal = true)
    {
        if (isHorizontal)
        {
            image.rectTrans.sizeDelta = new Vector2(singleValue.x * count, singleValue.y);
        }
        else
        {
            image.rectTrans.sizeDelta = new Vector2(singleValue.x, singleValue.y * count);
        }

    }
}
