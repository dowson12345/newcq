using GF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using YooAsset;

public abstract class GameObjectPool<TPool, TObject> where TPool : GameObjectPool<TPool, TObject> where TObject : PoolGameObject<TPool, TObject>, new()
{
    public string poolName;
    public Transform parent;
    public UnityEngine.Object prefab;
    public int initialPoolCount = 4;
    public List<TObject> pool = new List<TObject>();
    public bool Disposed { get; private set; }
    private string address;
    private AssetHandle loadedhandle;
    private int tiemrID;
    /// <summary>
    /// 保留最大数量，并不是可以存在的最大数量，超过数量的prefab，会过期自动销毁
    /// </summary>
    public int MaxCount { get; set; } = 20;
    public float CheckReleaseCD { get; set; } = 10f;
    private readonly static int releaseCount = 1;
    private float lastFetchTime = 0;
    public GameObjectPool(Transform parent, string poolName, string address, int initialPoolCount = 4, bool autoLoad = true, bool sync = false)
    {
        this.poolName = poolName;
        this.address = address;
        this.parent = parent;
        this.initialPoolCount = initialPoolCount;
        InitManual();
        if (autoLoad)
        {
            if (sync)
            {
                PreloadSync();
            }
            else
            {
                _ = Preload();
            }
        }
    }
    public GameObjectPool(Transform parent, string poolName, GameObject prefab, int initialPoolCount = 4)
    {
        this.parent = parent;
        this.poolName = poolName;
        this.initialPoolCount = initialPoolCount;
        this.prefab = prefab;
        InitManual();
    }
    private void PreloadSync()
    {
        AssetHandle handle = Game.Instance.AssetMgr.LoadAsset(address);
        loadedhandle = handle;
        prefab = loadedhandle.AssetObject;
        foreach (var item in pool)
        {
            item.CreateRealGameObject(prefab);
        }
    }
    private Task<AssetHandle> loadTask;
    public bool loaded;
    public virtual async Task Preload()
    {
        if (loaded) return;
        if (null == loadTask)
        {
            loadTask = Game.Instance.AssetMgr.LoadAssetAsync(address);
        }
        AssetHandle handle = await loadTask;
        if (!loaded)
        {
            if (Disposed)
            {
                handle.Release();
                return;
            }
            loadedhandle = handle;
            prefab = loadedhandle.AssetObject;
            foreach (var item in pool)
            {
                item.CreateRealGameObject(prefab);
            }
            loaded = true;
            loadTask.Dispose();
            loadTask = null;
        }
    }
    public void InitManual()
    {
        tiemrID = Game.Instance.Timer.Invoke(AutoRelease, 1);
        lastFetchTime = Game.Instance.RealtimeSinceStartup;
        for (int i = 0; i < initialPoolCount; i++)
        {
            TObject poolObject = CreateNewPoolObject();
            pool.Add(poolObject);
        }
    }
    private TObject CreateNewPoolObject()
    {
        TObject poolObject = new TObject();
        poolObject.objectPool = this as TPool;
        poolObject.gameObject = new GameObject(poolName);
        poolObject.gameObject.transform.SetParent(parent, false);
        poolObject.gameObject.transform.position = new Vector3(2000, 2000, 0);
#if UNITY_EDITOR
        poolObject.referenceCount = poolObject.gameObject.GetOrAddComponent<ReferenceCount>();
#endif
        if (null != prefab)
        {
            poolObject.CreateRealGameObject(prefab);
        }
        poolObject.inPool = true;
        poolObject.Sleep();
        return poolObject;
    }
    protected int RunningCount()
    {
        int count = 0;
        foreach (var item in pool)
        {
            if (!item.inPool)
            {
                count++;
            }
        }
        return count;
    }
    public virtual TObject Fetch()
    {
        //if (null == prefab) return null;
        foreach (var item in pool)
        {
            if (item.inPool)
            {
#if UNITY_EDITOR
                item.referenceCount.count++;
#endif
                item.inPool = false;
                item.WakeUp();
                return item;
            }
        }
        TObject poolObject = CreateNewPoolObject();
#if UNITY_EDITOR
        poolObject.referenceCount.count++;
#endif
        pool.Add(poolObject);
        poolObject.inPool = false;
        poolObject.WakeUp();
        lastFetchTime = Game.Instance.RealtimeSinceStartup;
        return poolObject;
    }
    public void Free(TObject poolObject)
    {
#if UNITY_EDITOR
        poolObject.referenceCount.count--;
#endif
        poolObject.gameObject.transform.position = new Vector3(8000, 8000, 0);
        poolObject.inPool = true;
        poolObject.Sleep();
    }
    private void AutoRelease()
    {
        if (pool.Count <= MaxCount) return;
        if (Game.Instance.RealtimeSinceStartup - lastFetchTime >= CheckReleaseCD)
        {
            lastFetchTime = Game.Instance.RealtimeSinceStartup;
            int count = 0;
            for (int i = pool.Count - 1; i >= 0; i--)
            {
                if (pool.Count <= MaxCount) break;
                TObject obj = pool[i];
                if (!obj.inPool) continue;
                obj.Destroy();
                pool.RemoveAt(i);
                count++;
                if (count > releaseCount) break;
            }
        }
    }
    public void Clear()
    {
        loadedhandle?.Release();
        Disposed = true;
        foreach (var item in pool)
        {
            item.Destroy();
        }
        pool.Clear();
        Game.Instance.Timer.RemoveLoop(tiemrID);
    }
}

