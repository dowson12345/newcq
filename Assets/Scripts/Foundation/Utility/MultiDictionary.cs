//using System.Collections.Generic;


//public class MultiDictionary<K, V>
//{
//    public Dictionary<K, List<V>> keyValuePairs;
//    public MultiDictionary()
//    {
//        keyValuePairs = new Dictionary<K, List<V>>();
//    }
//    public void Add(K key, V value)
//    {
//        if (!keyValuePairs.TryGetValue(key, out List<V> values))
//        {
//            if (null == values)
//            {
//                values = new List<V>();
//                keyValuePairs.Add(key, values);
//            }
//        }
//        values.Add(value);
//    }
//    public void Remove(K key)
//    {
//        if (keyValuePairs.ContainsKey(key))
//        {
//            keyValuePairs.Remove(key);
//        }
//    }
//    public void RemoveOne(K key, V value)
//    {
//        if (keyValuePairs.TryGetValue(key, out List<V> values))
//        {
//            values.Remove(value);
//        }
//    }
//    public bool TryGetValues(K key, out List<V> values)
//    {
//        values = null;
//        bool sucess = false;
//        if (keyValuePairs.TryGetValue(key, out var v))
//        {
//            values = v;
//            sucess = true;
//        }
//        return sucess;
//    }
//    public bool ContainsKey(K key)
//    {
//        return keyValuePairs.ContainsKey(key);
//    }
//    public void Clear()
//    {
//        keyValuePairs.Clear();
//    }
//}

