using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
[Serializable]
public abstract class PoolGameObject<TPool, TObject> where TPool : GameObjectPool<TPool, TObject> where TObject : PoolGameObject<TPool, TObject>, new()
{
    public bool inPool;
    public GameObject gameObject;
    public GameObject realGameObject;
    public TPool objectPool;
    /// <summary>
    ///     出池调用
    /// </summary>
    public abstract void WakeUp();
    /// <summary>
    /// 入池调用
    /// </summary>
    public abstract void Sleep();
#if UNITY_EDITOR
    public ReferenceCount referenceCount;
#endif
    public virtual void CreateRealGameObject(UnityEngine.Object prefab)
    {
        realGameObject = UnityEngine.Object.Instantiate(prefab) as GameObject;
        realGameObject.transform.SetParent(gameObject.transform, false);
        realGameObject.transform.localPosition = Vector3.zero;
        SetReferences(this as TPool);
    }
    public virtual void SetReferences(TPool pool)
    {
    }
    public virtual void Destroy()
    {
        GameObject.Destroy(gameObject);
    }
}
