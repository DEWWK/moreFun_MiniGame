using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LineCheck : StateBase<GhostPinky>
{
    private Dictionary<Direction, float> rays = new Dictionary<Direction, float>();
    private LayerMask pacmanLayer;
    private LayerMask obstacLayer;
    private LayerMask passageLayer;
    private float maxDis = 30f;
    private float updateInterval = 5f;
    private float timer = 0f;
    
    // 试射光线
    public override void OnEnter(GhostPinky ghost)
    {
        ghost.NBody.SetActive(true);
        ghost.Eyes.SetActive(true);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);
        ghost.movement.SetDirection(Direction.None);
        ghost.movement.SetSpeedMultiplier(0f);

        pacmanLayer = LayerMask.GetMask("Pacman");
        obstacLayer = LayerMask.GetMask("Wall");
        passageLayer = LayerMask.GetMask("Passage");
        
        UpdateRays(ghost);
    }
    
    public override void OnUpdate(GhostPinky ghost)
    {
        timer += Time.deltaTime;

        if (timer >= updateInterval)
        {
            UpdateRays(ghost);
            timer = 0f;
        }
        
        var origin = ghost.transform.position;
        foreach (var r in rays)
        {
            Vector2 offset = Utility.GetOffset(r.Key);
            Vector3 rayDir = new Vector3(offset.x, 0, offset.y).normalized;

            if (Physics.Raycast(origin, rayDir, out RaycastHit hit, r.Value, pacmanLayer))
            {
                ghost.movement.SetDirection(r.Key);
                ghost.SwitchState(StateType.Charge);
                break;
            }
        }
    }

    private void UpdateRays(GhostPinky ghost)
    {
        rays.Clear();
        var dirs = ghost.movement.GetValidDirections();
        var origin = ghost.transform.position;

        foreach (var dir in dirs)
        {
            Vector2 offset = Utility.GetOffset(dir);
            Vector3 rayDir = new Vector3(offset.x, 0, offset.y).normalized;

            if (Physics.Raycast(origin, rayDir, out RaycastHit hit, maxDis, obstacLayer))
            {
                rays.Add(dir, hit.distance + 0.5f);
            }
            if (Physics.Raycast(origin, rayDir, out RaycastHit hit2, maxDis, passageLayer))
            {   
                if (!rays.ContainsKey(dir))
                    rays.Add(dir, hit2.distance + 0.5f);
            }
        }
    }
}

public class Charge : StateBase<GhostBase>
{   
    // 防止在Update的过程中多次启动协程
    private bool isWaiting;
    public override void OnEnter(GhostBase ghost)
    {
        ghost.NBody.SetActive(true);
        ghost.Eyes.SetActive(true);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);
        ghost.movement.SetSpeedMultiplier(1.0f);
        isWaiting = false;
    }

    public override void OnUpdate(GhostBase ghost)
    {
        if (!isWaiting && ghost.movement.Occupied(ghost.movement.direction))
        {
            isWaiting = true;
            // 开启僵直
            ghost.StartCoroutine(WaitAndSwitch(ghost));
        }
    }

    private IEnumerator WaitAndSwitch(GhostBase ghost)
    {
        yield return new WaitForSeconds(0.3f);
        ghost.SwitchState(StateType.LineCheck);
    }
}

public class PinkyFrightened : Frightened<GhostBase>
{
    public override void OnEnter(GhostBase ghost)
    {
        base.OnEnter(ghost);
        ghost.movement.SetDirection(Direction.None);
    }

    public override void OnUpdate(GhostBase ghost)
    {   
        base.OnUpdate(ghost);
        if (ghost.remainFrightTime <= 0f)
        {
            ghost.SwitchState(StateType.LineCheck);
        }
    }
}

public class GhostPinky : GhostBase
{   
    public override void OnSpawn()
    {
        base.OnSpawn();
        AddState(StateType.LineCheck, new LineCheck());
        AddState(StateType.Charge, new Charge());
        AddState(StateType.PinkyFrightened, new PinkyFrightened());
        SwitchState(StateType.LineCheck);
    }
    
    public override void EnterFrightenedState(float duration)
    {
        base.EnterFrightenedState(duration);
        SwitchState(StateType.PinkyFrightened);
    }
}
