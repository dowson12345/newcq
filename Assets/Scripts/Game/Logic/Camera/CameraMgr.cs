using NewCq;
using UnityEngine;
using YooAsset;

public sealed class CameraMgr
{
    const string PrefabPath = "Assets/ResourcesAB/Prefabs/Camera.prefab";
    AssetHandle cameraHandle;
    public Camera GameCamera { get; private set; }
    public Camera UICamera { get; private set; }
    public Transform CamFxRoot { get; private set; }

    public void Init()
    {
        if (GameCamera != null && UICamera != null) return;
        cameraHandle?.Dispose();
        cameraHandle = Game.Instance.AssetMgr.LoadAsset(PrefabPath);
        var prefab = cameraHandle.AssetObject as GameObject;
        if (prefab == null)
            throw new System.InvalidOperationException("Missing camera prefab: " + PrefabPath);

        var root = Object.Instantiate(prefab);
        Object.DontDestroyOnLoad(root);
        GameCamera = root.transform.Find("GameCamera").GetComponent<Camera>();
        UICamera = root.transform.Find("UICamera").GetComponent<Camera>();
        CamFxRoot = root.transform.Find("CamFx");
        // Keep the UI canvas at distance 100 inside the clipping range.
        UICamera.farClipPlane = 200f;
        GameCamera.gameObject.AddComponent<AudioListener>();
    }

    readonly MapBounds bounds = new MapBounds();
    World world;
    PlayerActor target;

    internal void Bind(World world, Vector2 spawn)
    {
        this.world = world;
        target = null;
        Focus(spawn);
    }

    internal void SetTarget(PlayerActor player)
    {
        target = player;
        OnLateUpdate();
    }

    internal void Unbind(MapManager worldMap)
    {
        if (world?.Map != worldMap) return;
        target = null;
        world = null;
    }

    public void OnLateUpdate()
    {
        if (target != null && world != null && world.Map.Alive)
            Focus(target.Position);
    }

    void Focus(Vector2 position)
    {
        RectInt visible = bounds.Follow(position, world.Map.Extent, Screen.width, Screen.height);
        world.ApplyViewport(bounds.Origin, bounds.Scale, visible);
    }

    public Vector2 ScreenToMap(Vector2 screen) => bounds.ScreenToMap(screen);
}
