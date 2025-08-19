using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;
    public PoolRegistry registry;

    private Dictionary<int, Queue<PoolObject>> pool = new Dictionary<int, Queue<PoolObject>>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public T Get<T>(int key, Vector3 pos, Quaternion rot, Transform parent = null, System.Action<T> init = null) where T : PoolObject
    {
        PoolObject obj;
        // 得到世界坐标

        Vector3 worldPos = parent == null ? pos : parent.position + pos;
        if (pool.TryGetValue(key, out var queue) && queue.Count > 0)
        {
            obj = queue.Dequeue();
            obj.transform.SetPositionAndRotation(worldPos, rot);
            obj.transform.SetParent(parent);
            obj.gameObject.SetActive(true);
        }
        else
        {
            obj = Instantiate(registry.GetPrefab(key), worldPos, rot, parent);
        }
        
        init?.Invoke((T)obj);
        
        obj.OnSpawn();
        return (T)obj;
    }
    
    public T GetWorld<T>(int key, Vector3 pos, Quaternion rot, Transform parent = null, System.Action<T> init = null) where T : PoolObject
    {
        PoolObject obj;
        // 得到世界坐标
        // Vector3 worldPos = parent.position + pos;
        if (pool.TryGetValue(key, out var queue) && queue.Count > 0)
        {
            obj = queue.Dequeue();
            obj.transform.SetPositionAndRotation(pos, rot);
            obj.transform.SetParent(parent);
            obj.gameObject.SetActive(true);
        }
        else
        {
            obj = Instantiate(registry.GetPrefab(key), pos, rot, parent);
        }
        
        init?.Invoke((T)obj);
        
        obj.OnSpawn();
        return (T)obj;
    }

    public void Return(PoolObject obj)
    {
        if (!obj.gameObject.activeSelf) return;

        obj.OnDespawn();
        obj.gameObject.SetActive(false);
        
        int key = obj.key;
        if (!pool.ContainsKey(key))
        {
            pool[key] = new Queue<PoolObject>();
        }
        
        pool[key].Enqueue(obj);
    }
}
