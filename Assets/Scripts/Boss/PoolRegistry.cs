using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PoolRegistry", menuName = "Pool/Registry")]
public class PoolRegistry : ScriptableObject
{
    public List<PoolObject> items;

    public PoolObject GetPrefab(int key)
    {
        if (key < 0 || key > items.Count)
        {
            Debug.LogError("Prefab not registered for key: " + key);
            return null;
        }

        return items[key];
    }
}
