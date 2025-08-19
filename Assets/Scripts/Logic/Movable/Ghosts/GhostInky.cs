using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InkyFrightened : Frightened<GhostBase>
{
    public override void OnUpdate(GhostBase ghost)
    {
        base.OnUpdate(ghost);
        if (ghost.remainFrightTime <= 0f)
        {
            ghost.SwitchState(StateType.Idle);
        }
    }

    public override void OnTrigger(GhostBase ghost, Collider other)
    {
        Router router = other.GetComponent<Router>();
        if (router == null) return;

        List<Direction> dirs = new List<Direction>(router.validDirection);
        ghost.movement.RemoveOppositeDir(dirs); 
        
        var curDir = ghost.movement.direction;
        Direction rightDir = (Direction)(((int)curDir + 1) % 4);
        Direction leftDir = (Direction)(((int)curDir + 3) % 4);
        Direction backDir = (Direction)(((int)curDir + 2) % 4);
        if (dirs.Contains(rightDir))
        {
            ghost.movement.SetDirection(rightDir);
        }
        else if (dirs.Contains(curDir))
        {
            ghost.movement.SetDirection(curDir);
        }
        else if (dirs.Contains(leftDir))
        {
            ghost.movement.SetDirection(leftDir);
        }
        else if (dirs.Contains(backDir))
        {
            ghost.movement.SetDirection(backDir);
        }
    }
}

public class GhostInky : GhostBase
{
    public override void OnSpawn()
    {
        base.OnSpawn();
        AddState(StateType.Idle, new Idle());
        AddState(StateType.InkyFrightened, new InkyFrightened());
        SwitchState(StateType.Idle);
    }
    
    public override void EnterFrightenedState(float duration)
    {
        base.EnterFrightenedState(duration);
        SwitchState(StateType.InkyFrightened);
    }
}
