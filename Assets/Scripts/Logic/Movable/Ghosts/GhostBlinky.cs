using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// 围绕特定墙体进行
public class Idle : StateBase<GhostBase>
{
    public override void OnEnter(GhostBase ghost)
    {   
        // Debug.Log("Idle Entered");
        ghost.NBody.SetActive(true);
        ghost.Eyes.SetActive(true);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);
        if (ghost.movement.direction == Direction.None)
        {
            var dirs = ghost.movement.GetValidDirections();
            ghost.movement.SetDirection(Utility.RandomSelect(dirs));
        }
        ghost.movement.SetSpeedMultiplier(0.6f);
    }

    public override void OnUpdate(GhostBase ghost)
    {
        if (ghost.DisToTarget() <= 7.0f)
        {
            ghost.SwitchState(StateType.BlinkyChase);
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

// 复用Chase基类
// 如果远离Pacman了切换到Idle状态
public class BlinkyChase : Chase<GhostBase>
{
    public override void OnUpdate(GhostBase ghost)
    {
        if (ghost.DisToTarget() > 12.0f)
        {
            ghost.SwitchState(StateType.Idle);
        }
    }
}

// 复用Frightened基类
// 重写OnTrigger，选择远离Pacman的方向
// 结束后根据距离判断转到状态
public class BlinkyFrightened : Frightened<GhostBase>
{
    public override void OnUpdate(GhostBase ghost)
    {
        base.OnUpdate(ghost);

        if (ghost.remainFrightTime <= 0f)
        {
            var dis = ghost.DisToTarget();
            if (dis <= 5f)
            {
                ghost.SwitchState(StateType.BlinkyChase);
            }
            else
            {
                ghost.SwitchState(StateType.Idle);
            }
        }
    }
    
    public override void OnTrigger(GhostBase ghost, Collider other)
    {
        Router router = other.GetComponent<Router>();
        if (router == null) return;

        List<Direction> dirs = new List<Direction>(router.validDirection);
        ghost.movement.RemoveOppositeDir(dirs);

        Direction tarDir = Direction.Left;
        float maxDis = float.MinValue;

        foreach (var dir in dirs)
        {
            var dis = ghost.DisToTarget(dir);
            if (dis > maxDis)
            {
                tarDir = dir;
                maxDis = dis;
            }
        }
        ghost.movement.SetDirection(tarDir);
    }
}

public class GhostBlinky : GhostBase
{
    public override void OnSpawn()
    {
        base.OnSpawn();
        // Debug.Log("Ghost Blinky Spawned!");
        AddState(StateType.Idle, new Idle());
        AddState(StateType.BlinkyChase, new BlinkyChase());
        AddState(StateType.BlinkyFrightened, new BlinkyFrightened());
        SwitchState(StateType.Idle);
    }

    public override void EnterFrightenedState(float duration)
    {
        base.EnterFrightenedState(duration);
        SwitchState(StateType.BlinkyFrightened);
    }
}
