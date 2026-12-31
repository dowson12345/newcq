
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using GF;
public class SceneEventType
{

    public const int LoadDone = 1;
    public const int BeginChange = 2;
}
public class SceneMgr : IFixedUpdate, IUpdate, IDrawGizmo
{
    public IScene curScene;
    private bool loading;
    private Queue<WaittingForLoad> waitingForLoad = new Queue<WaittingForLoad>();
    public EventSystem EventSystem { get; set; }
    private float lastLazyUpdateTime = -1;
    public SceneMgr()
    {
        EventSystem = EventSystem.Create("SceneMgr");
    }
    public async void ChangeScene(IScene scene, SceneChangeInfo data = null)
    {
        EventSystem.Dispatch(SceneEventType.BeginChange);
        if (loading)
        {
            waitingForLoad.Enqueue(new WaittingForLoad() { scene = scene, changeInfo = data });
            return;
        }
        loading = true;
        if (null != curScene)
        {
            await curScene.OnExit();
            curScene = null;
            await Resources.UnloadUnusedAssets();
            System.GC.Collect(0, System.GCCollectionMode.Forced);
        }
        curScene = scene;
        await curScene.OnEnter(data);
        EventSystem.Dispatch(SceneEventType.LoadDone);
        loading = false;
        if (waitingForLoad.Count > 0)
        {
            WaittingForLoad waitting = waitingForLoad.Dequeue();
            ChangeScene(waitting.scene, waitting.changeInfo);
        }
    }
    public void OnUpdate(float deltaTime)
    {
        curScene?.OnUpdate(deltaTime);
    }
    public void OnLazyUpdate()
    {
        if (Game.Instance.RealtimeSinceStartup > lastLazyUpdateTime)
        {
            lastLazyUpdateTime = Game.Instance.RealtimeSinceStartup + 0.2f;
            curScene?.OnLazyUpdate();
        }
    }
    public void OnFixedUpdate()
    {
        curScene?.OnFixedUpdate();
    }
    public void OnLateUpdate()
    {
        curScene?.OnLateUpdate();
    }

    public void DrawGizmo()
    {
        curScene?.DrawGizmo();
    }

    private class WaittingForLoad
    {
        public IScene scene;
        public SceneChangeInfo changeInfo;
    }
}
