using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Fire : PoolObject
{
    public float lifetime = 5f;

    public override void OnSpawn()
    {   
        StartCoroutine(returnAfterTime());

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ghost")) 
        {
            var ghost = other.GetComponent<GhostBase>();
            if (ghost != null)
            {
                ghost.SwitchState(StateType.Eaten);
            }
        }
    }

    private IEnumerator returnAfterTime()
    {
        yield return new WaitForSeconds(lifetime);
        PoolManager.Instance.Return(this);
    }
}
