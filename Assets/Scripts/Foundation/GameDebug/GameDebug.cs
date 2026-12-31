using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;
public class GameDebug : IUpdate
{
    public bool WatchTime { get; set; }
    private Stopwatch Stopwatch { get; set; }
    private bool debugObject;
    public bool DebugObject
    {
        get => debugObject;
        set
        {
            debugObject = value;
        }
    }

    private HashSet<object> debugObjects;
    private Dictionary<Type, IDebug> allDebugs;
    public GameDebug()
    {
    }
    [Conditional("UNITY_EDITOR")]
    [Conditional("UNITY_STANDALONE")]
    public void Init(Assembly assembly)
    {
        debugObjects = new HashSet<object>();
        Stopwatch = new Stopwatch();
        allDebugs = new Dictionary<Type, IDebug>();
        Type[] types = assembly.GetTypes();
        foreach (var item in types)
        {
            if (item.IsAbstract || item.IsInterface) continue;
            if (typeof(IDebug).IsAssignableFrom(item))
            {
                GameDebugAttribute gameDebugAttribute = item.GetCustomAttribute<GameDebugAttribute>();
                allDebugs[gameDebugAttribute.debugType] = Activator.CreateInstance(item) as IDebug;
            }
        }
    }
    [Conditional("UNITY_EDITOR")]
    [Conditional("UNITY_STANDALONE")]
    public void StartWatch()
    {
        if (!WatchTime) return;
        Stopwatch.Reset();
        Stopwatch.Start();
    }
    [Conditional("UNITY_EDITOR")]
    [Conditional("UNITY_STANDALONE")]
    public void PauseWatch()
    {
        if (!WatchTime) return;
        Stopwatch.Stop();
    }
    [Conditional("UNITY_EDITOR")]
    [Conditional("UNITY_STANDALONE")]
    public void ResumeWatch()
    {
        if (!WatchTime) return;
        Stopwatch.Start();
    }
    [Conditional("UNITY_EDITOR")]
    [Conditional("UNITY_STANDALONE")]
    public void StopWatch(string msg)
    {
        if (!WatchTime) return;
        Stopwatch.Stop();
        UnityEngine.Debug.LogError($"<color=#ffff00>{msg}: {Stopwatch.ElapsedMilliseconds}    {Stopwatch.Elapsed} </color>");
    }
    [Conditional("UNITY_EDITOR")]
    [Conditional("UNITY_STANDALONE")]
    public void RegisterObject(object obj)
    {
        debugObjects.Add(obj);
    }
    [Conditional("UNITY_EDITOR")]
    [Conditional("UNITY_STANDALONE")]
    public void UnregisterObject(object obj)
    {
        debugObjects.Remove(obj);
    }
    public void OnUpdate(float deltaTime)
    {
        if (!DebugObject) return;
        DebugRegisterObject();
    }
    [Conditional("UNITY_EDITOR")]
    [Conditional("UNITY_STANDALONE")]
    private void DebugRegisterObject()
    {
        foreach (var item in debugObjects)
        {
            if (allDebugs.TryGetValue(item.GetType(), out IDebug debug))
            {
                try
                {
                    debug.Debug(item);
                }
                catch (System.Exception e)
                {
                    UnityEngine.Debug.LogError(e.ToString());
                }
            }
        }
    }
}
