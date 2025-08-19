using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tornado : PoolObject
{
    public float lifetime = 10f;
    private Transform target;
    public LayerMask ghostLayer;
    public float detectRadius;
    
    public Movement movement { get; private set; }

    public override void OnSpawn()
    {
        movement = GetComponent<Movement>();
        StartCoroutine(returnAfterTime());
        Collider[] ghosts = Physics.OverlapSphere(transform.position, detectRadius, ghostLayer);
        target = null;
        float minDist = float.MaxValue;
        foreach (var ghost in ghosts)
        {
            float dist = Vector3.Distance(transform.position, ghost.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                target = ghost.transform;
            }
        }

        var dirs = movement.GetValidDirections();
        Direction tarDir = Direction.Left;
        float minDis = float.MaxValue;

        foreach (var dir in dirs)
        {
            var dis = DisToTarget(dir);
            if (dis < minDis)
            {
                tarDir = dir;
                minDis = dis;
            }
        }

        movement.SetDirection(tarDir);
    }

    private void OnTriggerEnter(Collider other)
    {   
        // Debug.Log("Tornado Trigger!");
        Router router = other.GetComponent<Router>();
        if (router == null) return;
        
        // 每次路由时都会寻找最近的幽灵当作目标
        Collider[] ghosts = Physics.OverlapSphere(transform.position, detectRadius, ghostLayer);
        target = null;
        float minDist = float.MaxValue;
        foreach (var ghost in ghosts)
        {
            float dist = Vector3.Distance(transform.position, ghost.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                target = ghost.transform;
            }
        }

        List<Direction> dirs = new List<Direction>(router.validDirection);
        movement.RemoveOppositeDir(dirs);

        Direction tarDir = Direction.None;
        float minDis = float.MaxValue;

        foreach (var dir in dirs)
        {
            var dis = DisToTarget(dir);
            if (dis < minDis)
            {
                tarDir = dir;
                minDis = dis;
            }
        }
        movement.SetDirection(tarDir);
        // Debug.Log(tarDir);
    }

    private IEnumerator returnAfterTime()
    {
        yield return new WaitForSeconds(lifetime);
        PoolManager.Instance.Return(this);
    }
    
    private float DisToTarget(Direction dir)
    {
        var offset = Utility.GetOffset(dir);
        Vector3 newPos = transform.position + new Vector3(offset.x, 0, offset.y);
        return Vector3.Distance(target.position, newPos);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ghost")) 
        {
            var ghost = other.gameObject.GetComponent<GhostBase>();
            if (ghost != null)
            {
                ghost.SwitchState(StateType.Eaten);
            }
        }
    }
}
