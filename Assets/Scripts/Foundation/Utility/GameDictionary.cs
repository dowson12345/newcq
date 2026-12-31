using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDictionary<K, V>
{
    public List<V> values = new List<V>();
    public Dictionary<K, V> keyValuePairs = new Dictionary<K, V>();
    public int Count => values.Count;
    public void Add(K k, V v)
    {
        if (!keyValuePairs.ContainsKey(k))
        {
            keyValuePairs[k] = v;
            values.Add(v);
        }
        else
        {
            Debug.LogError("值已经存在  " + k);
        }
    }
    public bool TryGetValue(K k, out V v)
    {
        if (keyValuePairs.ContainsKey(k))
        {
            v = keyValuePairs[k];
            return true;
        }
        v = default;
        return false;
    }
    public bool ContainsKey(K k)
    {
        return keyValuePairs.ContainsKey(k);
    }
    public void Remove(K k)
    {
        if (keyValuePairs.TryGetValue(k, out V v))
        {
            values.Remove(v);
            keyValuePairs.Remove(k);
        }
    }
    public void Clear()
    {
        values.Clear();
        keyValuePairs.Clear();
    }
}
