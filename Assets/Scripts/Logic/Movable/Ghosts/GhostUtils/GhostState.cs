using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 状态枚举
public enum StateType
{
    Still,
    Idle,
    BlinkyChase,
    SleepyChase,
    GlitchyChase,
    Frightened,
    BlinkyFrightened,
    PinkyFrightened,
    InkyFrightened,
    ClydeFrightened,
    SleepyFrightened,
    FunkyFrightened,
    SueFrightened,
    GlitchyFrightened,
    Eaten,
    DownChase,
    LineCheck,
    Charge,
    Sleep,
    Cross,
    CrossCheck,
    Transmit
}

// 状态接口
public interface IState
{
    void OnEnter(GhostBase ghost);
    void OnExit(GhostBase ghost);
    void OnUpdate(GhostBase ghost);
    void OnCollision(GhostBase ghost, Collision other);
    void OnTrigger(GhostBase ghost, Collider other);
}

// 状态泛型基类
public abstract class StateBase<TGhost> : IState where TGhost : GhostBase
{
    public virtual void OnEnter(TGhost ghost) {}
    public virtual void OnExit(TGhost ghost) {}
    public virtual void OnUpdate(TGhost ghost) {}

    public virtual void OnCollision(TGhost ghost, Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            bool unbeatable = false;
            var p = other.gameObject;
            if ((p.GetComponent<GiantAbility>() != null && p.GetComponent<GiantAbility>().enabled) ||
                (p.GetComponent<BombAbility>() != null && p.GetComponent<BombAbility>().enabled) ||
                (p.GetComponent<FireAbility>() != null && p.GetComponent<FireAbility>().enabled) || 
                (p.GetComponent<BeamAbility>() != null && p.GetComponent<BeamAbility>().enabled) || 
                (p.GetComponent<ElectricAbility>() != null && p.GetComponent<ElectricAbility>().enabled)) 
            {
                unbeatable = true;
            }

            if (unbeatable)
            {
                ghost.SwitchState(StateType.Eaten);
                if (p.GetComponent<BombAbility>() != null && p.GetComponent<BombAbility>().enabled)
                {
                    EventManager.Explode(p.transform.position);
                }
            }
            else
            {
                EventManager.PacmanEaten();
                ghost.StartCoroutine(ghost.StopEffect());
            }
        }
    }
    public virtual void OnTrigger(TGhost ghost, Collider other) {}
    
    void IState.OnEnter(GhostBase ghost) => OnEnter((TGhost)ghost);
    void IState.OnExit(GhostBase ghost) => OnExit((TGhost)ghost);
    void IState.OnUpdate(GhostBase ghost) => OnUpdate((TGhost)ghost);
    void IState.OnCollision(GhostBase ghost, Collision other) => OnCollision((TGhost)ghost, other);
    void IState.OnTrigger(GhostBase ghost, Collider other) => OnTrigger((TGhost)ghost, other);
}

// Frightened泛型基类
// 书写基本的变蓝、闪烁和被吃逻辑
// 没有规定转出状态
public class Frightened<TGhost> : StateBase<TGhost> where TGhost : GhostBase
{
    public float flashInterval = 0.5f;
    public float flashTimer;
    public bool isBlueVisible = true;
    
    // 这里没有设置方向,保持之前的方向
    public override void OnEnter(TGhost ghost)
    {   
        ghost.StopAllCoroutines();
        ghost.NBody.SetActive(false);
        ghost.Eyes.SetActive(false);
        ghost.FBody0.SetActive(true);
        ghost.FBody1.SetActive(false);
        ghost.movement.SetSpeedMultiplier(0.2f);
        ghost.remainFrightTime = ghost.maxFrightTime;
        ghost.isFrightened = true;
        
        flashTimer = 0f;
        isBlueVisible = true;
    }

    public override void OnUpdate(TGhost ghost)
    {
        ghost.remainFrightTime -= Time.deltaTime;

        if (ghost.remainFrightTime <= ghost.maxFrightTime / 2f)
        {
            flashTimer += Time.deltaTime;
            if (flashTimer >= flashInterval)
            {
                flashTimer = 0f;
                isBlueVisible = !isBlueVisible;
                
                ghost.FBody0.SetActive(isBlueVisible);
                ghost.FBody1.SetActive(!isBlueVisible);
            }
        }
    }

    public override void OnCollision(TGhost ghost, Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            var p = other.gameObject;
            ghost.SwitchState(StateType.Eaten);
            if (p.GetComponent<BombAbility>() != null && p.GetComponent<BombAbility>().enabled)
            {
                EventManager.Explode(p.transform.position);
            }
        }
    }

    public override void OnExit(TGhost ghost)
    {
        ghost.isFrightened = false;
    }
}
// TODO:在Enter时SetDirection
// Chase泛型基类
// 会选择最接近pacman的方向
public class Chase<TGhost> : StateBase<TGhost> where TGhost : GhostBase
{
    public override void OnEnter(TGhost ghost)
    {   
        // Debug.Log("Chase Entered");
        ghost.NBody.SetActive(true);
        ghost.Eyes.SetActive(true);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);

        if (ghost.movement.direction == Direction.None)
        {
            var dirs = ghost.movement.GetValidDirections();
            Direction tarDir = Direction.None;
            float minDis = float.MaxValue;

            foreach (var dir in dirs)
            {
                var dis = ghost.DisToTarget(dir);
                if (dis < minDis)
                {
                    tarDir = dir;
                    minDis = dis;
                }
            }
            ghost.movement.SetDirection(tarDir);
        }

        ghost.movement.SetSpeedMultiplier(1.0f);
    }
    
    public override void OnTrigger(TGhost ghost, Collider other)
    {
        Router router = other.GetComponent<Router>();
        if (router == null) return;

        List<Direction> dirs = new List<Direction>(router.validDirection);
        ghost.movement.RemoveOppositeDir(dirs);
        
        Direction tarDir = Direction.None;
        float minDis = float.MaxValue;

        foreach (var dir in dirs)
        {
            var dis = ghost.DisToTarget(dir);
            if (dis < minDis)
            {
                tarDir = dir;
                minDis = dis;
            }
        }
        ghost.movement.SetDirection(tarDir);
    }
}
