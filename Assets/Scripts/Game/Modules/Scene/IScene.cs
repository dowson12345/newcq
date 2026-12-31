using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
public class SceneChangeInfo
{
    public object customData;
}
public abstract class IScene : IUpdate, IFixedUpdate, IDrawGizmo
{
    public GameObject SceneRoot { get; private set; }
    public int Percent { get; protected set; }
    public abstract int SceneCode { get; }
    public int SceneID { get; set; }
    public virtual async Task OnEnter(SceneChangeInfo data = null)
    {
        SceneRoot = new GameObject(this.GetType().Name);
        GameObject.DontDestroyOnLoad(SceneRoot);
        await Task.Delay(0);
    }
    public virtual void OnUpdate(float deltaTime) { }
    public virtual void OnLazyUpdate() { }
    public virtual void OnFixedUpdate() { }
    public virtual void OnLateUpdate() { }
    public virtual async Task OnExit()
    {
        if (null != SceneRoot)
        {
            GameObject.Destroy(SceneRoot);
        }
        await Task.Delay(0);
    }

    public virtual void DrawGizmo()
    {
    }
}
