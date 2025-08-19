using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Sleep : StateBase<GhostSleepy>
{
    private float minSleepTime = 1.5f;
    private float sleepTimer;
    
    public override void OnEnter(GhostSleepy ghost)
    {
        ghost.NBody.SetActive(true);
        ghost.Eyes.SetActive(true);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);
        ghost.movement.SetDirection(Direction.None);
        sleepTimer = 0f;
    }

    public override void OnUpdate(GhostSleepy ghost)
    {
        sleepTimer += Time.deltaTime;

        if (sleepTimer < minSleepTime) return;

        if (ghost.DisToTarget() <= 5.0f)
        {
            ghost.StartCoroutine(FlashThenChase(ghost));
        }
    }

    private IEnumerator FlashThenChase(GhostSleepy ghost)
    {
        ghost.SetColor(ghost.flashColor);
        yield return new WaitForSeconds(0.4f);
        ghost.SetColor(ghost.sleepyColor);
        ghost.SwitchState(StateType.SleepyChase);
    }
}

public class SleepyChase : Chase<GhostBase>
{
    private float chaseTimer;
    private float chaseLimit = 5.0f;

    public override void OnEnter(GhostBase ghost)
    {
        base.OnEnter(ghost);
        chaseTimer = 0;
    }

    public override void OnUpdate(GhostBase ghost)
    {
        chaseTimer += Time.deltaTime;
        if (chaseTimer > chaseLimit)
        {
            ghost.SwitchState(StateType.Sleep);
        }
    }
}

public class SleepyFrightened : Frightened<GhostBase>
{   
    // 保持之前的方向
    // 如果在Sleepy就依然不动, 如果在Chase就会反方向移动
    public override void OnUpdate(GhostBase ghost)
    {
        base.OnUpdate(ghost);

        if (ghost.remainFrightTime <= 0f)
        {
            ghost.SwitchState(StateType.Sleep);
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

public class GhostSleepy : GhostBase
{
    public Color sleepyColor = Color.grey;
    public Color flashColor = Color.white;
    public MeshRenderer rend;
    public MaterialPropertyBlock mpb;
    public override void OnSpawn()
    {
        base.OnSpawn();
        AddState(StateType.Sleep, new Sleep());
        AddState(StateType.SleepyChase, new SleepyChase());
        AddState(StateType.SleepyFrightened, new SleepyFrightened());

        // rend.GetComponent<Renderer>();
        mpb = new MaterialPropertyBlock();
        SetColor(sleepyColor);
        
        SwitchState(StateType.Sleep);
    }
    
    public override void EnterFrightenedState(float duration)
    {
        base.EnterFrightenedState(duration);
        SwitchState(StateType.SleepyFrightened);
    }
    //
    public void SetColor(Color color)
    {
        rend.GetPropertyBlock(mpb);
        mpb.SetColor("_BaseColor", color);
        rend.SetPropertyBlock(mpb);
    }
    
    public override void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Glitch"))
        {
            // Debug.Log("Sleepy Destroyed!");
            PoolManager.Instance.Return(this);
        }
        else
        {
            curState.OnTrigger(this, other);
        }
    }
}
