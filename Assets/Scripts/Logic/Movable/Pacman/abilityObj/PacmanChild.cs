using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PacmanChild : MonoBehaviour
{
    private Transform target;
    public LayerMask ghostLayer;
    public float detectRadius = 20f;
    public Movement movement { get; private set; }

    private void Awake()
    {      
        Destroy(gameObject, 6f);
        movement = GetComponent<Movement>();
    }

    private void Start()
    {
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
        adjustRotation(tarDir);
    }

    private void OnTriggerEnter(Collider other)
    {
        Router router = other.GetComponent<Router>();
        if (router == null) return;

        if (target == null || !target.gameObject.activeInHierarchy)
        {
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
    }

    private void Update()
    {
        adjustRotation(movement.direction);
    }

    private float DisToTarget(Direction dir)
    {
        var offset = Utility.GetOffset(dir);
        Vector3 newPos = transform.position + new Vector3(offset.x, 0, offset.y);
        return Vector3.Distance(target.position, newPos);
    }
    
    private void adjustRotation(Direction dir)
    {
        if (dir == Direction.None) return;
        Vector2 offset = Utility.GetOffset(dir);
        Vector3 dir3D = new Vector3(offset.x, 0, offset.y);
        transform.rotation = Quaternion.LookRotation(dir3D, Vector3.up);
    }

    public void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ghost"))
        {
            var g = other.gameObject.GetComponent<GhostBase>();
            g.SwitchState(StateType.Eaten);
        }
    }
}
