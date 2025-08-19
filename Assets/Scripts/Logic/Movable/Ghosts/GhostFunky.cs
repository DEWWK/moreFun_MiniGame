using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Cross : StateBase<GhostFunky>
{
    public override void OnEnter(GhostFunky ghost)
    {
        ghost.NBody.SetActive(true);
        ghost.Eyes.SetActive(true);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);
        ghost.movement.SetSpeedMultiplier(1.0f);
        
        ghost.movement.SetDirection(Direction.Left);
    }

    public override void OnUpdate(GhostFunky ghost)
    {
        if (ghost.movement.Occupied(ghost.movement.direction))
        {   
            // Debug.Log("Clashed!");
            Direction newDir = ghost.movement.direction == Direction.Left
                ? Direction.Right
                : Direction.Left;
            // Debug.Log(newDir);
            EventManager.OnChangeDirection?.Invoke(ghost.groupId, newDir);
        }
    }
}

public class FunkyFrightened : Frightened<GhostFunky>
{
    public override void OnUpdate(GhostFunky ghost)
    {
        base.OnUpdate(ghost);
        if (ghost.movement.Occupied(ghost.movement.direction))
        {   
            // Debug.Log("Clashed!");
            Direction newDir = ghost.movement.direction == Direction.Left
                ? Direction.Right
                : Direction.Left;
            // Debug.Log(newDir);
            EventManager.OnChangeDirection?.Invoke(ghost.groupId, newDir);
        }

        if (ghost.remainFrightTime <= 0f)
        {
            ghost.SwitchState(StateType.Cross);
        }
    }
}

public class GhostFunky : GhostBase
{
    public int groupId;
    public override void OnSpawn()
    {
        base.OnSpawn();
        AddState(StateType.Cross, new Cross());
        AddState(StateType.FunkyFrightened, new FunkyFrightened());

        EventManager.OnChangeDirection += OnChangeDirection;
        
        SwitchState(StateType.Cross);
    }

    public override void OnDespawn()
    {
        base.OnDespawn();
        EventManager.OnChangeDirection -= OnChangeDirection;
    }

    public void OnChangeDirection(int gid, Direction dir)
    {
        if (gid == groupId)
        {
            movement.SetDirection(dir);
        }
    }

    public override void EnterFrightenedState(float duration)
    {
        base.EnterFrightenedState(duration);
        SwitchState(StateType.FunkyFrightened);
    }
}
