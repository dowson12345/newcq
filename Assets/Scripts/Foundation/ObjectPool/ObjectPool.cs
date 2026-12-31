using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace GF
{
    public interface IPoolObject
    {
        void Reset();
        void Dispose();
    }
    public class ObjectPool
    {
        private Queue<IPoolObject> poolObjects = new Queue<IPoolObject>();
        private List<IPoolObject> runningObjects = new List<IPoolObject>(4);
        public delegate IPoolObject CreateObject();
        public CreateObject create;
        public ObjectPool(CreateObject create)
        {
            this.create = create;
        }
        public T Fetch<T>() where T : class, IPoolObject
        {
            T t = null;
            if (poolObjects.Count > 0)
            {
                t = poolObjects.Dequeue() as T;
                runningObjects.Add(t);
                return t;
            }
            t = create() as T;
            runningObjects.Add(t);
            return t;
        }
        public void Free(IPoolObject poolObject)
        {
            runningObjects.Remove(poolObject);
            poolObject.Reset();
            poolObjects.Enqueue(poolObject);
        }
        public void Dispose()
        {
            foreach (var item in runningObjects)
            {
                item.Dispose();
            }
            while (poolObjects.Count > 0)
            {
                try
                {
                    poolObjects.Dequeue().Dispose();
                }
                catch (System.Exception e)
                {
                    Debug.LogError(e);
                }
            }
        }
    }
}

