using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DownChase : StateBase<GhostBase>
{
    public override void OnEnter(GhostBase ghost)
    {
        ghost.NBody.SetActive(true);
        ghost.Eyes.SetActive(true);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);
        ghost.movement.SetSpeedMultiplier(1.0f);
        List<Direction> dirs = new List<Direction>(ghost.movement.GetValidDirections());
        ghost.movement.RemoveOppositeDir(dirs);
        ChooseStrategy(ghost, dirs);
    }

    public override void OnTrigger(GhostBase ghost, Collider other)
    {
        Router router = other.GetComponent<Router>();
        if (router == null) return;
        List<Direction> dirs = new List<Direction>(router.validDirection);
        ghost.movement.RemoveOppositeDir(dirs);
        ChooseStrategy(ghost, dirs);
    }

    private void ChooseStrategy(GhostBase ghost, List<Direction> list)
    {
        if (list.Contains(Direction.Down))
        {
            ghost.movement.SetDirection(Direction.Down);
            return;
        }

        List<Direction> lateral = new List<Direction>();
        if (list.Contains(Direction.Left)) lateral.Add(Direction.Left);
        if (list.Contains(Direction.Right)) lateral.Add(Direction.Right);
        
        if (lateral.Count == 1)
        {
            ghost.movement.SetDirection(lateral[0]);
        }
        else if (lateral.Count == 2)
        {
            Direction closer = lateral[0];
            float dis0 = ghost.DisToTarget(lateral[0]);
            float dis1 = ghost.DisToTarget(lateral[1]);

            if (dis1 < dis0) closer = lateral[1];
            
            ghost.movement.SetDirection(closer);
        }
        else
        {
            ghost.movement.SetDirection(Direction.Up);
        }
    }
}

public class ClydeFrightened : Frightened<GhostBase>
{
    public override void OnUpdate(GhostBase ghost)
    {
        base.OnUpdate(ghost);
        if (ghost.remainFrightTime <= 0f)
        {
            ghost.SwitchState(StateType.DownChase);
        }
    }

    public override void OnTrigger(GhostBase ghost, Collider other)
    {
        Router router = other.GetComponent<Router>();
        if (router == null) return;
        ChooseStrategy(ghost, router.validDirection);
    }

    private void ChooseStrategy(GhostBase ghost, List<Direction> list)
    {
        if (list.Contains(Direction.Down))
        {
            ghost.movement.SetDirection(Direction.Down);
            return;
        }

        List<Direction> lateral = new List<Direction>();
        if (list.Contains(Direction.Left)) lateral.Add(Direction.Left);
        if (list.Contains(Direction.Right)) lateral.Add(Direction.Right);
        
        if (lateral.Count == 1)
        {
            ghost.movement.SetDirection(lateral[0]);
        }
        else if (lateral.Count == 2)
        {
            Direction further = lateral[0];
            float dis0 = ghost.DisToTarget(lateral[0]);
            float dis1 = ghost.DisToTarget(lateral[1]);

            if (dis1 > dis0) further = lateral[1];
            
            ghost.movement.SetDirection(further);
        }
    }
}

public class GhostClyde : GhostBase
{
    public override void OnSpawn()
    {
        base.OnSpawn();
        AddState(StateType.DownChase, new DownChase());
        AddState(StateType.ClydeFrightened, new ClydeFrightened());
        SwitchState(StateType.DownChase);
    }
    public override void EnterFrightenedState(float duration)
    {
        base.EnterFrightenedState(duration);
        SwitchState(StateType.ClydeFrightened);
    }
}
