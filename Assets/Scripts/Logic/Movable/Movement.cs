using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Movement : MonoBehaviour
{   
    [SerializeField]
    private float speed = 5.0f;
    public float speedMultiplier { get; private set; } = 1.0f;
    
    public Direction direction { get; private set; } = Direction.None;
    public Direction? nextDirection { get; private set; } = null;

    public new Rigidbody rigidbody { get; private set; }
    public LayerMask obstacleLayer;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
    }
    
    private void Update()
    {
        if (nextDirection.HasValue)
        {
            SetDirection(nextDirection.Value);
        }
    }

    private void FixedUpdate()
    {
        Vector3 position = rigidbody.position;
        Vector2 offset = Utility.GetOffset(direction);
        Vector2 translation = offset * (speed * speedMultiplier * Time.fixedDeltaTime);
        Vector3 newPosition = new Vector3(
            position.x + translation.x,
            0.5f,
            position.z + translation.y);
        rigidbody.MovePosition(newPosition);
    }

    public void SetDirection(Direction dir)
    {
        if (!Occupied(dir))
        {
            direction = dir;
            this.nextDirection = null;
        }
        else
        {
            this.nextDirection = dir;
        }
    }

    public void SetSpeedMultiplier(float mul)
    {
        speedMultiplier = Mathf.Max(0f, mul);
    }
    
    public bool Occupied(Direction dir)
    {
        float distance = 0.1f;
        Vector3 boxSize = new Vector3(0.9f, 0.9f, 0.9f);
        RaycastHit hit;

        Vector2 offset = Utility.GetOffset(dir);
        Vector3 dir3D = new Vector3(offset.x, 0, offset.y);
        
        if (Physics.BoxCast(transform.position, boxSize * 0.5f,
                            dir3D.normalized, out hit, Quaternion.identity,
                            distance, obstacleLayer))
        {
            return true;
        }

        return false;
    }

    public List<Direction> GetValidDirections()
    {
        List<Direction> validDirs = new List<Direction>();
        foreach (var dir in Utility.GetAllDirections())
        {
            if (!Occupied(dir))
            {
                validDirs.Add(dir);
            }
        }
        return validDirs;
    }
    
    // 移除反方向
    public void RemoveOppositeDir(List<Direction> dirs)
    {
        if (direction == Direction.None) return;
        var oppositeDir = (Direction)(((int)direction + 2) % 4);
        dirs.Remove(oppositeDir);
    }
    
}
