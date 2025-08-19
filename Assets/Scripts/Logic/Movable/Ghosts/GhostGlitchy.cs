using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using Debug = System.Diagnostics.Debug;

public class GlitchyChase : Chase<GhostGlitchy>
{
    private float chaseTimer;
    private float chaseLimit = 5.0f;
    public override void OnEnter(GhostGlitchy ghost)
    {
        base.OnEnter(ghost);
        chaseTimer = 0;
        ghost.canDoubleTransmit = true;
        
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

    public override void OnUpdate(GhostGlitchy ghost)
    {
        chaseTimer += Time.deltaTime;
        if (chaseTimer > chaseLimit)
        {
            if (Vector3.Distance(ghost.transform.position, ghost.target.position) > 18.0f)
            {
                chaseTimer = 0;
            }
            else
            {
                ghost.SwitchState(StateType.Transmit);
                chaseTimer = 0;
            }
        }
    }
}

public class Transmit : StateBase<GhostGlitchy>
{
    private float searchRadius = 5f;
    private int maxAttempts = 20;

    public override void OnEnter(GhostGlitchy ghost)
    {   
        ghost.SpawnCircleGlitch(ghost.transform.position.x, ghost.transform.position.z);
        var prob = Random.Range(0, 100);
        if (prob < 60)
        {
            if (ghost.ChoseTransmitPosN(out Vector3 newPos))
            {
                ghost.SpawnCircleGlitch(newPos.x, newPos.z);
                ghost.StartCoroutine(DoTransmit(ghost, newPos));
            }
            else
            {
                // 如果没找到合适的位置就继续追
                ghost.SwitchState(StateType.GlitchyChase);
            }
        }
        else
        {
            if (ghost.ChoseTransmitPosF(out Vector3 newPos))
            {
                ghost.SpawnCircleGlitch(newPos.x, newPos.z);
                ghost.StartCoroutine(DoTransmit(ghost, newPos));
            }
            else
            {
                ghost.SwitchState(StateType.GlitchyChase);
            }
        }
    }

    private IEnumerator DoTransmit(GhostGlitchy ghost, Vector3 newPos)
    {   
        // 传送之前僵直0.8s
        ghost.movement.SetDirection(Direction.None);
        // ghost.movement.SetSpeedMultiplier(0f);
        yield return new WaitForSeconds(0.8f);
        
        var prob = Random.Range(0, 100);
        // 20的概率消失
        if (prob < 20)
        {
            ghost.DestroySelf();
        }
        // 进行传送
        else
        {
            ghost.transform.position = newPos;
            yield return new WaitForSeconds(0.2f);
            // 40的概率继续传送
            if (ghost.canDoubleTransmit && prob < 50)
            {
                ghost.SwitchState(StateType.Transmit);
                ghost.canDoubleTransmit = false;
            }
            // 40的概率进行追逐
            else
            {   
                ghost.SwitchState(StateType.GlitchyChase);
            }
        }
    }
}

public class GlitchyFrightened : Frightened<GhostGlitchy>
{ 
    public override void OnEnter(GhostGlitchy ghost)
    {
        base.OnEnter(ghost);
        ghost.movement.SetDirection(Direction.None);
    }

    public override void OnUpdate(GhostGlitchy ghost)
    {
        base.OnUpdate(ghost);

        if (ghost.remainFrightTime <= 0f)
        {
            ghost.SwitchState(StateType.Transmit);
        }
    }
}

public class GhostGlitchy : GhostBase
{
    public CircleGlitch circleGlitch;
    public Transform parent;
    public bool canDoubleTransmit;
    public override void OnSpawn()
    {
        base.OnSpawn(); 
        // AddState(StateType.Invisible, new Invisible());
        AddState(StateType.GlitchyChase, new GlitchyChase());
        AddState(StateType.Transmit, new Transmit());
        AddState(StateType.GlitchyFrightened, new GlitchyFrightened());
        SwitchState(StateType.GlitchyChase);
    }

    public void SpawnCircleGlitch(float x, float z)
    {
        // UnityEngine.Debug.Log("Glitchy spawned!");
        int rCnt = Random.Range(2, 4);
        for (int i = 0; i < rCnt; i++)
        {
            var height = Random.Range(0.5f, 1.5f);
            PoolManager.Instance.Get<CircleGlitch>(circleGlitch.key,
                new Vector3(x, height, z),
                Quaternion.identity);
        }
    }

    public bool ChoseTransmitPosN(out Vector3 newPos)
    {
        return ChoseTransmitPosWithRange(8f, 11f, out newPos);
    }

    public bool ChoseTransmitPosF(out Vector3 newPos)
    {
        return ChoseTransmitPosWithRange(11f, 15f, out newPos);
    }

    private bool ChoseTransmitPosWithRange(float minRadius, float maxRadius, out Vector3 newPos)
    {
        var targetPos = target.position;
        newPos = transform.position;

        for (int i = 0; i < 20; i++)
        {
            Vector2 offset2D = Random.insideUnitCircle.normalized * Random.Range(minRadius, maxRadius);
            Vector3 candidate = new Vector3(
                targetPos.x + offset2D.x,
                0.5f,
                targetPos.z + offset2D.y
            );

            if (candidate.z < targetPos.z) continue;
            if (candidate.x <= 0 || candidate.x >= 27) continue;
            
            // 排除墙体
            if (Physics.CheckSphere(candidate, 0.2f, movement.obstacleLayer)) continue;
            // 排除不是路的地方
            if (!Physics.Raycast(candidate, Vector3.down, out RaycastHit hit, 1f, movement.obstacleLayer)) continue;

            newPos = candidate;
            return true;
        }

        return false;
    }

    public void DestroySelf()
    {
        PoolManager.Instance.Return(this);
    }

    public override void EnterFrightenedState(float duration)
    {
        base.EnterFrightenedState(duration);
        SwitchState(StateType.GlitchyFrightened);
    }
}