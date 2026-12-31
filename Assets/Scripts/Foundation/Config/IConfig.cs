using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
namespace GF
{
    public interface IConfig
    {
        void Deserialize(byte[] bytes, bool lazy = false);
    }
    /// <summary>
    /// 配置的类继承这个，数据细分这些操作都在这个类的子类里面操作
    /// </summary>
    /// <typeparam name="T">具体的数据类型,映射到CSV的数据结构</typeparam>
    public class Config<T> : IConfig where T : class, new()
    {
        public bool lazy;
        public Dictionary<int, object> values;
        public Dictionary<int, byte[]> byteData;
        private int[] keys;
        private MemoryStream deserializeMS = new MemoryStream();
        private BinaryFormatter binaryFormatter = new BinaryFormatter();
        public virtual void Deserialize(byte[] bytes, bool lazy = false)
        {
            this.lazy = lazy;
            //values = CSVHelper.ParseToObject<T>(bytes);
            if (lazy)
            {
                DeserializeLazy(bytes);
            }
            else
            {
                DeserializeAll(bytes);
            }
            OnDataInit();
        }
        private void DeserializeLazy(byte[] bytes)
        {
            values = new Dictionary<int, object>();
            MemoryStream ms = new MemoryStream(bytes);
            int lazyLen = ms.ReadInt();
            byte[] b = ms.ReadBytes(lazyLen);
            using MemoryStream lMs = new MemoryStream(b);
            LazyFileInfo lazyFileInfo = binaryFormatter.Deserialize(lMs) as LazyFileInfo;
            byteData = new Dictionary<int, byte[]>();
            foreach (var item in lazyFileInfo.lazyFileInfo)
            {
                lMs.SetLength(0);
                lMs.Seek(0, SeekOrigin.Begin);
                lMs.Write(bytes, item.Value.offset, item.Value.len);
                byteData[item.Key] = lMs.ToArray();
            }
        }
        private void DeserializeAll(byte[] bytes)
        {
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                BinaryFormatter binaryFormatter = new BinaryFormatter();
                values = binaryFormatter.Deserialize(ms) as Dictionary<int, object>;
            }
        }
        protected virtual void OnDataInit()
        {

        }
        private T DeserializeOneValue(int key)
        {
            T t = null;
            if (byteData.TryGetValue(key, out byte[] data))
            {
                deserializeMS.SetLength(0);
                deserializeMS.Seek(0, SeekOrigin.Begin);
                deserializeMS.Write(data, 0, data.Length);
                deserializeMS.Seek(0, SeekOrigin.Begin);
                t = binaryFormatter.Deserialize(deserializeMS) as T;
                byteData.Remove(key);
                values[key] = t;
            }
            return t;
        }
        public T GetConfig(int key)
        {
            if (values.TryGetValue(key, out object v))
            {
                return v as T;
            }
            else
            {
                if (lazy)
                {
                    T t = DeserializeOneValue(key);
                    if (null == t)
                    {
                        Log.defaultLog.Warning("配置不存在  " + this.GetType().Name + "      " + key.ToString());
                    }
                    return t;
                }
            }
            Log.defaultLog.Warning("配置不存在  " + this.GetType().Name + "      " + key.ToString());
            return null;
        }
        public int[] GetAllKeys()
        {
            if (keys == null)
            {
                keys = values.Keys.ToArray();
            }
            return keys;
        }
    }
}

