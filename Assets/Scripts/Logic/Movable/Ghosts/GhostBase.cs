using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;


public class Frightened : Frightened<GhostBase>
{
    public override void OnUpdate(GhostBase ghost)
    {
        base.OnUpdate(ghost);

        if (ghost.remainFrightTime <= 0f)
        {
            ghost.SwitchState(StateType.Still);
        }
    }
}

public class Eaten : StateBase<GhostBase>
{
    public override void OnEnter(GhostBase ghost)
    {   
        ghost.StopAllCoroutines();
        EventManager.OnPowerPelletEaten -= ghost.EnterFrightenedState;
        EventManager.OnPacmanEaten -= ghost.StopMove;
        // 广播事件
        EventManager.GhostEaten(ghost.points, ghost.transform.position);
        ghost.gameObject.layer = LayerMask.NameToLayer("GhostEaten");
        if (ghost.movement.direction == Direction.None)
        {
            var dirs = ghost.movement.GetValidDirections();
            ghost.movement.RemoveOppositeDir(dirs);
            
            if (dirs.Contains(Direction.Down))
            {
                ghost.movement.SetDirection(Direction.Down);
            }
            else
            {
                bool hasLeft = dirs.Contains(Direction.Left);
                bool hasRight = dirs.Contains(Direction.Right);

                if (hasLeft && hasRight)
                {   
                    var dir = (Random.value < 0.5f) ? Direction.Left : Direction.Right;
                    ghost.movement.SetDirection(dir); 
                }
                else if (hasLeft)
                {
                    ghost.movement.SetDirection(Direction.Left); 
                }
                else if (hasRight)
                {
                    ghost.movement.SetDirection(Direction.Right); 
                }
                else
                {
                    ghost.movement.SetDirection(Direction.Up); 
                }
            }
        }
        ghost.NBody.SetActive(false);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);
        ghost.Eyes.SetActive(true);
        ghost.movement.SetSpeedMultiplier(2f);

    }

    public override void OnTrigger(GhostBase ghost, Collider other)
    {
        Router router = other.GetComponent<Router>();
        if (router == null) return;

        List<Direction> dirs = new List<Direction>(router.validDirection);
        ghost.movement.RemoveOppositeDir(dirs);
        
        if (dirs.Contains(Direction.Down))
        {
            ghost.movement.SetDirection(Direction.Down);
        }
        else
        {
            bool hasLeft = dirs.Contains(Direction.Left);
            bool hasRight = dirs.Contains(Direction.Right);

            if (hasLeft && hasRight)
            {   
                var dir = (Random.value < 0.5f) ? Direction.Left : Direction.Right;
                ghost.movement.SetDirection(dir); 
            }
            else if (hasLeft)
            {
                ghost.movement.SetDirection(Direction.Left); 
            }
            else if (hasRight)
            {
                ghost.movement.SetDirection(Direction.Right); 
            }
            else
            {
                ghost.movement.SetDirection(Direction.Up); 
            }
        }
    }
}

public class Still : StateBase<GhostBase>
{
    public override void OnEnter(GhostBase ghost)
    {   
        ghost.NBody.SetActive(true);
        ghost.FBody0.SetActive(false);
        ghost.FBody1.SetActive(false);
        ghost.Eyes.SetActive(true);
        ghost.movement.SetDirection(Direction.None);
    }
}

public class GhostBase : PoolObject
{   
    public int points = 200;
    public Transform target { get; private set; }
    private Transform ghostBall;
    public bool isFrightened = false;
    public Movement movement { get; private set; }
    public GameObject NBody;
    public GameObject Eyes;
    public GameObject FBody0;
    public GameObject FBody1;
    
    public float remainFrightTime;
    public float maxFrightTime;
    public IState curState;
    public Dictionary<StateType, IState> states;

    public float DisToTarget(Direction dir)
    {
        if (target == null) return float.MaxValue;
        var offset = Utility.GetOffset(dir);
        Vector3 newPos = transform.position + new Vector3(offset.x, 0, offset.y);
        return Vector3.Distance(target.position, newPos);
    }
    
    public float DisToTarget()
    {   
        if (target == null) return float.MaxValue;
        return Vector3.Distance(target.position, transform.position);
    }
    
    public void AddState(StateType stateType, IState state)
    {
        if (states.ContainsKey(stateType))
        {
            return;
        }
        states.Add(stateType, state);
    }

    public void SwitchState(StateType stateType)
    {
        if (!states.ContainsKey(stateType))
        {
            return;
        }

        if (curState != null)
        {
            curState.OnExit(this);
        }

        curState = states[stateType];
        curState.OnEnter(this);
    }
    
    protected virtual void Awake()
    {
        movement = GetComponent<Movement>();
        GameObject pacmanObj = GameObject.FindWithTag("Pacman");
        if (pacmanObj != null)
        {
            target = pacmanObj.transform;
        }
        else
        {
            target = null; // 或者做其他处理
            Debug.LogWarning("Pacman not found!");
        }
        ghostBall = transform.Find("Ghost_Ball");
    }

    public override void OnSpawn()
    {
        // Debug.Log("Ghost Base Spawned!");
        states = new Dictionary<StateType, IState>();
        
        AddState(StateType.Still, new Still());
        AddState(StateType.Frightened, new Frightened());
        AddState(StateType.Eaten, new Eaten());
        
        gameObject.layer = LayerMask.NameToLayer("Ghost");

        EventManager.OnPowerPelletEaten += EnterFrightenedState;
        EventManager.OnPacmanEaten += StopMove;
        
        SwitchState(StateType.Still);
    }

    // public void OnEnable()
    // {
    //     EventManager.OnPowerPelletEaten += EnterFrightenedState;
    //     EventManager.OnPacmanEaten += StopMove;
    // }

    public void OnDisable()
    {
        EventManager.OnPowerPelletEaten -= EnterFrightenedState;
        EventManager.OnPacmanEaten -= StopMove;
        
    }

    public override void OnDespawn()
    {
        // EventManager.OnPowerPelletEaten -= EnterFrightenedState;
        // EventManager.OnPacmanEaten -= StopMove;
    }

    public void Update()
    {
        curState.OnUpdate(this);
    }

    public void OnCollisionEnter(Collision other)
    {
        curState.OnCollision(this, other);
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Glitch"))
        {
            // Debug.Log("Ghost Destroyed!");
            PoolManager.Instance.Return(this);
        }
        else
        {
            curState.OnTrigger(this, other);
        }
    }

    public virtual void EnterFrightenedState(float duration)
    {   
        if (!gameObject.activeInHierarchy)
            return;
        // 如果被吃了就不会再进入Frightened状态
        // if (curState == states[StateType.Eaten]) return;
        if (gameObject.layer == LayerMask.NameToLayer("GhostEaten"))
            return;
        maxFrightTime = duration;
        // 停止所有协程
        // StopAllCoroutines();
        SwitchState(StateType.Frightened);
    }

    public IEnumerator StopEffect()
    {
        float scaleTime = 1.2f;
        float shrinkTime = 0.8f;
        float maxScaleMulti = 1.5f;
        Vector3 originScale = ghostBall.localScale;
        Vector3 maxScale = originScale * maxScaleMulti;
        float originY = ghostBall.position.y;
        float maxY = originY * maxScaleMulti;

        float timer = 0f;

        while (timer < 1.5f)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / 1.5f);
            ghostBall.localScale = Vector3.Lerp(originScale, maxScale, t);
            float newY = Mathf.Lerp(originY, maxY, t);
            ghostBall.position = new Vector3(ghostBall.position.x, newY, ghostBall.position.z);
            yield return null;
        }

        timer = 0f;
        while (timer < 0.8f)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / 0.8f);
            ghostBall.localScale = Vector3.Lerp(maxScale, originScale, t);
            float newY = Mathf.Lerp(maxY, originY, t);
            ghostBall.position = new Vector3(ghostBall.position.x, newY, ghostBall.position.z);
            yield return null;
        }

        ghostBall.localScale = originScale;
    }

    public void StopMove()
    {
        movement.SetSpeedMultiplier(0f);
    }
}
