using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ComboText : PoolObject
{
    public float lifetime = 1f;

    public override void OnSpawn()
    {
        StartCoroutine(returnAfterTime());
    }
    
    private IEnumerator returnAfterTime()
    {
        yield return new WaitForSeconds(lifetime);
        PoolManager.Instance.Return(this);
    }
}
