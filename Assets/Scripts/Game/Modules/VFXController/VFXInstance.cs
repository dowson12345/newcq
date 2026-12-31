using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
[Serializable]
public class VFXInstance : PoolGameObject<VFXInstancePool, VFXInstance>, IComparable<VFXInstance>
{
    public int id;
    public string name;
    /// <summary>
    /// 销毁时间
    /// </summary>
    public float expires;
    public Transform parent;
    /// <summary>
    /// 缩放跟随父节点
    /// </summary>
    //public bool followParentScale;
    public Vector3 offset;
    //public IVFXSpeed speedSet;
    public byte managerType;
    private ParticleSystem[] ps;
    public override void Sleep()
    {
        gameObject.SetActive(false);
        parent = null;
    }

    public override void WakeUp()
    {
        gameObject.SetActive(true);
        if (null == ps) return;
        foreach (var item in ps)
        {
            item.Clear();
            item.Simulate(0);
            item.Play();
        }
    }
    public override void SetReferences(VFXInstancePool pool)
    {
        base.SetReferences(pool);
        ps = realGameObject.GetComponentsInChildren<ParticleSystem>();
        //speedSet = realGameObject.GetOrAddComponent<VFXSpeed>();
    }
    //public void SetSpeed(float speed)
    //{
    //    speedSet?.SetSpeed(speed);
    //}

    //public void SetEffectCount(int count)
    //{
    //}


    public int CompareTo(VFXInstance other)
    {
        return expires.CompareTo(other.expires);
    }
}

