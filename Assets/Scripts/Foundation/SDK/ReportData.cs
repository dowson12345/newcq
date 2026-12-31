using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReportData
{
    public string eventType;
    public string eventData;
}
public class ReportEvent
{
    /// <summary>
    /// 游戏启动
    /// </summary>
    public const string App_start = "app_start";
    /// <summary>
    /// 热更开始
    /// </summary>
    public const string Hot_update_start = "hot_update_start";
    /// <summary>
    /// 热更完成
    /// </summary>
    public const string Hot_update_finish = "hot_update_finish";
    /// <summary>
    /// 点击创角
    /// </summary>
    public const string Create_role = "create_role";
    /// <summary>
    /// 点击开始游戏
    /// </summary>
    public const string Game_login = "game_login";
}
public class Report_AppStart_Data
{
    public int is_new;
}
public class Report_HotUpdateFinish_Data
{
    public int update_size;
    public int updatetime;
}
public class EmptyData
{
}