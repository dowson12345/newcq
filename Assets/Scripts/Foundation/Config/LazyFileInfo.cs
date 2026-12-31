using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class LazyFileInfo
{
    [System.Serializable]
    public class FileInfo
    {
        public int offset;
        public int len;
    }
    public Dictionary<int, FileInfo> lazyFileInfo;
}
