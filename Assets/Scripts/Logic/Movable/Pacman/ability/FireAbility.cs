using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireAbility : PacmanAbility
{
    public override GadgetType type => GadgetType.Fire;
    public Fire fire;
    public LayerMask obstacleLayer;

    private HashSet<Vector2Int> spawnPoints = new HashSet<Vector2Int>();
    private const float epsilon = 0.1f;
    private const float maxLevel = 4;
    private float checkDistance = 0.6f;

    private Queue<(Vector2Int pos, int level)> bfsQueue = new Queue<(Vector2Int pos, int level)>();
    
    public override void OnAbilityUpdate()
    {
        Vector3 pos = transform.position;

        float xDiff = Mathf.Abs(pos.x - Mathf.Round(pos.x));
        float zDiff = Mathf.Abs(pos.z - Mathf.Round(pos.z));

        if (xDiff < epsilon && zDiff < epsilon)
        {
            int x = Mathf.RoundToInt(pos.x);
            int z = Mathf.RoundToInt(pos.z);
            Vector2Int point = new Vector2Int(x, z);

            if (!spawnPoints.Contains(point))
            {
                bfsQueue.Enqueue((point, 0));
                StartCoroutine(FireSpread());
            }
        }
    }

    private IEnumerator FireSpread()
    {
        while (bfsQueue.Count > 0)
        {
            var (curPos, curLevel) = bfsQueue.Dequeue();
            
            if (spawnPoints.Contains(curPos)) continue;

            spawnPoints.Add(curPos);
            var f = PoolManager.Instance.Get<Fire>(fire.key,
                new Vector3(curPos.x, 0f, curPos.y),
                Quaternion.identity);

            if (curLevel >= maxLevel) continue;

            foreach (var dir in Utility.GetAllDirections())
            {
                var offset = Utility.GetOffset(dir);
                Vector2Int nextPos = curPos + offset;

                var origin = new Vector3(curPos.x, 0.5f, curPos.y);
                var direction = new Vector3(offset.x, 0, offset.y);

                if (!Physics.Raycast(origin, direction, checkDistance, obstacleLayer))
                {
                    bfsQueue.Enqueue((nextPos, curLevel + 1));
                }
            }

            yield return new WaitForSeconds(1f);
        }
    }
    
}
