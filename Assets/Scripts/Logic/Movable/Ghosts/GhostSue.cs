using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CrossCheck : StateBase<GhostBase>
{
    public override void OnEnter(GhostBase ghost)
    {
        ghost.NBody.SetActive(true);
        ghost.Eyes.SetActive(true);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);
        ghost.movement.SetSpeedMultiplier(0.2f);

        Direction closer = Direction.Left;
        float distl = ghost.DisToTarget(Direction.Left);
        float distr = ghost.DisToTarget(Direction.Right);
        if (distr < distl) closer = Direction.Right;
        ghost.movement.SetDirection(closer);
    }

    public override void OnUpdate(GhostBase ghost)
    {
        Direction closer = Direction.Left;
        float distl = ghost.DisToTarget(Direction.Left);
        float distr = ghost.DisToTarget(Direction.Right);
        if (distr < distl) closer = Direction.Right;
        ghost.movement.SetDirection(closer);
    }
}

public class SueFrightened : Frightened<GhostBase>
{
    public override void OnUpdate(GhostBase ghost)
    {
        base.OnUpdate(ghost);
        Direction further = Direction.Left;
        float distl = ghost.DisToTarget(Direction.Left);
        float distr = ghost.DisToTarget(Direction.Right);
        if (distr > distl) further = Direction.Right;
        ghost.movement.SetDirection(further);

        if (ghost.remainFrightTime <= 0f)
        {
            ghost.SwitchState(StateType.CrossCheck);
        }
    }
}

public class GhostSue : GhostBase
{
    public override void OnSpawn()
    {
        base.OnSpawn();
        AddState(StateType.CrossCheck, new CrossCheck());
        AddState(StateType.SueFrightened, new SueFrightened());
        SwitchState(StateType.CrossCheck);
    }
    
    public override void EnterFrightenedState(float duration)
    {
        base.EnterFrightenedState(duration);
        SwitchState(StateType.SueFrightened);
    }
}
