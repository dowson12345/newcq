using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum LoginType
{
    Normal = 1,
    SDK = 2,
}
public class Config
{
    public static Config Instance;
    /// <summary>
    /// 1编辑器 2内网cdn 3外网cdn正式服
    /// </summary>
    public int resType = 1;
    public string getCDNPath;
    public string getNoticesPath;
    public string getServerListPath;
    public string getOrderPath;
    public string getLastServerURL;
    public string setLastServerURL;
    /// <summary>
    /// 1内网2外网
    /// </summary>
    public int loginType = 1;
    public int log = (1 << 0) | (1 << 1) | (1 << 2) | (1 << 3);
}
