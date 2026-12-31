using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class Log
{
    private readonly string name;
    private readonly LogConfig logConfig;
    public static Log defaultLog = Log.Create("Default");
    public static Log Create(string logName, LogConfig logConfig = null)
    {
        if (null == logConfig)
        {
            logConfig = new LogConfig
            {
                showInfo = true,
                showError = true,
                showWarning = true,
                showTodo = true
            };
        }
        return new Log(logName, logConfig);
    }
    private Log(string name, LogConfig logConfig)
    {
        this.name = name;
        this.logConfig = logConfig;
    }
    public void Info(string msg)
    {
        if (!logConfig.showInfo) return;
        UnityEngine.Debug.Log(name + ":" + msg);
    }
    public void Warning(string msg)
    {
        if (!logConfig.showWarning) return;
        UnityEngine.Debug.LogWarning(name + ":" + msg);
    }
    public void Error(string msg)
    {
        if (!logConfig.showError) return;
        UnityEngine.Debug.LogError(name + ":" + msg);
    }
    public void Todo(string msg)
    {
        if (!logConfig.showTodo) return;
        UnityEngine.Debug.Log(name + ":" + "<color=#ffff00> " + msg + "</color>");
    }
}
