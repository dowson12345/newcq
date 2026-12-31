
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using GF;
using System;

/// <summary>
/// 特效管理类型
/// </summary>
public class VFXManagerType
{
    /// <summary>
    /// 过场景就卸载
    /// </summary>
    public const byte SceneOnly = 0;
    /// <summary>
    /// 常驻
    /// </summary>
    public const byte AlwaysInMemory = 1;
    /// <summary>
    /// 没有在使用可以卸载
    /// </summary>
    public const byte CanUnloadIfNotUsed = 2;
}
public class VFXController : IUpdate
{
    public GameObject gameObject;
    private static VFXController instance;
    public static VFXController Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new VFXController();
            }
            return instance;
        }
    }
    private int instancedId;
    public ObjectPool triggerInfoPool = new ObjectPool(() =>
    {
        return new VFXTriggerInfo();
    });
    private Dictionary<int, VFX> pooledVFX = new Dictionary<int, VFX>();
    [SerializeField]
    private List<VFXInstance> runningVfx = new List<VFXInstance>();
    private PriorityQueue<PendingVFX> pendingVfx = new PriorityQueue<PendingVFX>();
    public delegate VFX GenVFX(int id);
    public GenVFX genVFX;
    public VFXController()
    {
        gameObject = new GameObject("VFXController");
        GameObject.DontDestroyOnLoad(gameObject);
    }
    private int GenerateID()
    {
        return ++instancedId;
    }
    public void AddVFX(VFX[] vfxConfig)
    {
        foreach (var item in vfxConfig)
        {
            AddVFX(item);
        }
    }
    public void AddVFX(VFX vfx)
    {
        if (pooledVFX.ContainsKey(GetVfxHash(vfx.vfxName)))
        {
            return;
        }
        vfx.pool = new VFXInstancePool(gameObject.transform, vfx.vfxName, vfx.address, vfx.initCount, vfx.maxCount);
        pooledVFX[GetVfxHash(vfx.vfxName)] = vfx;
    }
    public void OnUpdate(float deltaTime)
    {
        while (!pendingVfx.Empty && pendingVfx.First.startAt < Time.time)
        {
            PendingVFX pendingVFX = pendingVfx.Pop();
            if (pendingVFX.alive)
            {
                CreateInstance(pendingVFX.id, pendingVFX.vfx, pendingVFX.triggerInfo);
            }
        }
        for (int i = runningVfx.Count - 1; i >= 0; i--)
        {
            VFXInstance vFXInstance = runningVfx[i];
            if (vFXInstance.parent != null)
            {
                vFXInstance.gameObject.transform.localScale = vFXInstance.parent.transform.localScale;
                vFXInstance.gameObject.transform.rotation = vFXInstance.parent.rotation;
                if (vFXInstance.offset != Vector3.zero)
                {
                    Vector3 localPos = vFXInstance.parent.localPosition + vFXInstance.offset;
                    vFXInstance.gameObject.transform.position = vFXInstance.parent.TransformPoint(localPos);
                }
                else
                {
                    vFXInstance.gameObject.transform.position = vFXInstance.parent.position;
                }
            }
            if (vFXInstance.expires <= Time.time)
            {
                vFXInstance.objectPool.Free(vFXInstance);
                runningVfx.RemoveAt(i);
            }
        }
    }
    public int Trigger(VFXTriggerInfo triggerInfo)
    {
        VFX vfx;
        if (!pooledVFX.TryGetValue(GetVfxHash(triggerInfo.vfxName), out vfx))
        {
            VFX vfxConfig = genVFX(int.Parse(triggerInfo.vfxName));
            vfxConfig.initCount = 1;
            AddVFX(vfxConfig);
            vfx = pooledVFX[GetVfxHash(triggerInfo.vfxName)];
        }
        if (triggerInfo.startDelay > 0)
        {
            PendingVFX pendingVFX = new PendingVFX() { id = GenerateID(), vfx = vfx, startAt = Time.time + triggerInfo.startDelay, alive = true, managerType = vfx.managerType, triggerInfo = triggerInfo };
            pendingVfx.Push(pendingVFX);
            return pendingVFX.id;
        }
        else
        {
            int id = GenerateID();
            CreateInstance(id, vfx, triggerInfo);
            return id;
        }
    }
    private void CreateInstance(int id, VFX vfx, VFXTriggerInfo triggerInfo)
    {
        if (null == vfx.pool) return;
        VFXInstance vfxInstance = vfx.pool.Fetch();
        if (vfxInstance == null) return;
        vfxInstance.id = id;
        vfxInstance.name = vfx.vfxName;
        vfxInstance.expires = Time.time + triggerInfo.lifeTime;
        vfxInstance.gameObject.transform.localScale = new Vector3(triggerInfo.scale, triggerInfo.scale, 1);
        vfxInstance.gameObject.transform.rotation = triggerInfo.rotation;
        vfxInstance.gameObject.transform.position = triggerInfo.position + triggerInfo.offset;
        vfxInstance.parent = triggerInfo.parent;
        //vfxInstance.followParentScale = triggerInfo.followParentScale;
        vfxInstance.offset = triggerInfo.offset;
        //vfxInstance.SetSpeed(triggerInfo.speed);
        //vfxInstance.SetEffectCount(triggerInfo.count);
        vfxInstance.managerType = vfx.managerType;
        runningVfx.Add(vfxInstance);
        triggerInfoPool.Free(triggerInfo);
    }
    //public void SetVFXSpeed(int id, float speed)
    //{
    //    foreach (var item in runningVfx)
    //    {
    //        if (item.id == id)
    //        {
    //            item.SetSpeed(speed);
    //            break;
    //        }
    //    }
    //}
    //public void SetVFXCount(int id, int count)
    //{
    //    foreach (var item in runningVfx)
    //    {
    //        if (item.id == id)
    //        {
    //            item.SetEffectCount(count);
    //            break;
    //        }
    //    }
    //}

    /// <summary>
    /// 获取运行中的vfx
    /// </summary>
    /// <param name="vfxID"></param>
    /// <returns></returns>
    public VFXInstance GetRunningVFX(int vfxID)
    {
        VFXInstance vFXInstance = null;
        for (int i = 0; i < runningVfx.Count; i++)
        {
            vFXInstance = runningVfx[i];
            if (vfxID == vFXInstance.id)
            {
                return vFXInstance;
            }
        }
        return vFXInstance;
    }
    public void FreeVFX(int id)
    {
        if (id == 0) return;
        for (int i = 0; i < pendingVfx.Items.Count; i++)
        {
            PendingVFX pendingVFX = pendingVfx.Items[i];
            if (pendingVFX.id == id)
            {
                pendingVFX.alive = false;
                pendingVfx.Items[i] = pendingVFX;
            }
        }
        for (int i = 0; i < runningVfx.Count; i++)
        {
            VFXInstance vFXInstance = runningVfx[i];
            if (id == vFXInstance.id)
            {
                runningVfx.RemoveAt(i);
                vFXInstance.objectPool.Free(vFXInstance);
            }
        }
    }
    public void AddRunningVfxExpires(int id, float addTime)
    {
        for (int i = 0; i < runningVfx.Count; i++)
        {
            VFXInstance vFXInstance = runningVfx[i];
            if (id == vFXInstance.id)
            {
                vFXInstance.expires += addTime;
            }
        }
    }
    public void RemoveVFXPool(string vfxName)
    {
        int key = GetVfxHash(vfxName);
        if (pooledVFX.TryGetValue(key, out var vfx))
        {
            vfx.pool.Clear();
            pooledVFX.Remove(key);
        }
    }
    public static int GetVfxHash(string vfxName)
    {
        return vfxName.GetHashCode();
    }
    public void ClearSceneOnly()
    {
        List<int> removeVFX = new List<int>();
        HashSet<string> notRemoveVFX = new HashSet<string>();
        for (int i = 0; i < runningVfx.Count; i++)
        {
            VFXInstance vFXInstance = runningVfx[i];
            if (vFXInstance.managerType == VFXManagerType.SceneOnly)
            {
                removeVFX.Add(vFXInstance.id);
            }
            else if (vFXInstance.managerType == VFXManagerType.CanUnloadIfNotUsed)
            {
                notRemoveVFX.Add(vFXInstance.name);
            }
        }
        for (int i = 0; i < pendingVfx.Items.Count; i++)
        {
            PendingVFX pendingVFX = pendingVfx.Items[i];
            if (pendingVFX.managerType == VFXManagerType.SceneOnly)
            {
                removeVFX.Add(pendingVFX.id);
            }
            else if (pendingVFX.managerType == VFXManagerType.CanUnloadIfNotUsed)
            {
                notRemoveVFX.Add(pendingVFX.vfx.vfxName);
            }
        }
        foreach (var item in removeVFX)
        {
            FreeVFX(item);
        }
        removeVFX.Clear();
        foreach (var item in pooledVFX)
        {
            removeVFX.Add(item.Key);
        }
        foreach (var item in removeVFX)
        {
            VFX vFX = pooledVFX[item];
            if (vFX.managerType == VFXManagerType.SceneOnly || vFX.managerType == VFXManagerType.CanUnloadIfNotUsed)
            {
                if (!notRemoveVFX.Contains(vFX.vfxName))
                {
                    vFX.pool.Clear();
                    vFX.prefab = null;
                    pooledVFX.Remove(item);
                }
            }
        }
    }
    public void Clear()
    {
        List<int> removeVFX = new List<int>();
        for (int i = 0; i < runningVfx.Count; i++)
        {
            VFXInstance vFXInstance = runningVfx[i];
            removeVFX.Add(vFXInstance.id);
        }
        for (int i = 0; i < pendingVfx.Items.Count; i++)
        {
            PendingVFX pendingVFX = pendingVfx.Items[i];
            removeVFX.Add(pendingVFX.id);
        }
        foreach (var item in removeVFX)
        {
            FreeVFX(item);
        }
        removeVFX.Clear();
        foreach (var item in pooledVFX)
        {
            removeVFX.Add(item.Key);
        }
        foreach (var item in removeVFX)
        {
            VFX vFX = pooledVFX[item];
            if (vFX.managerType == VFXManagerType.SceneOnly || vFX.managerType == VFXManagerType.CanUnloadIfNotUsed)
            {
                vFX.pool.Clear();
                vFX.prefab = null;
                pooledVFX.Remove(item);
            }
        }
    }
}
public class VFXTriggerInfo : IPoolObject
{
    public string vfxName;
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 offset;
    public float scale;
    public float startDelay;
    public float lifeTime;
    public float speed = 1;
    public int count;
    public Transform parent;
    /// <summary>
    /// 缩放跟随父节点
    /// </summary>
    //public bool followParentScale;
    public void Dispose()
    {

    }

    public void Reset()
    {
        vfxName = string.Empty;
        position = Vector3.zero;
        offset = Vector3.zero;
        scale = 1;
        startDelay = 0;
        lifeTime = 0;
        speed = 1;
        count = 0;
        parent = null;
        //followParentScale = false;
    }
}