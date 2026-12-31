using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PathTool
{
    /// <summary>
    /// 创建文件夹
    /// </summary>
    /// <param name="path">文件夹路径</param>
    public static void CreateDir(string path)
    {
        DirectoryInfo pPath = new DirectoryInfo(path);
        if (!pPath.Exists)
        {
            Directory.CreateDirectory(path);
        }
    }
    /// <summary>
    /// 创建文件夹
    /// </summary>
    /// <param name="filePath">文件路径</param>
    public static void CreateDirWithFilePath(string filePath)
    {
        string[] s = filePath.Split('/');
        if (s.Length > 0)
        {
            filePath = filePath.Replace(s[s.Length - 1], "");
        }
        //创建文件夹
        if (!string.IsNullOrEmpty(filePath))
        {
            DirectoryInfo dir = new DirectoryInfo(filePath);
            if (!dir.Exists)
            {
                Directory.CreateDirectory(filePath);
            }
        }
    }
}
