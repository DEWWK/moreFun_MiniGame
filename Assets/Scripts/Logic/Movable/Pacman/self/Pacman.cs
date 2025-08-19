using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Pacman : MonoBehaviour
{
    public Movement movement { get; private set; }
    public Direction curDirection { get; private set; }
    public AnimiatedPacman animatedPacman;
    public Transform pacmanBall;
    public GameObject pacmanCrash;
    private Coroutine shakeRoutine;

    private void Awake()
    {
        movement = GetComponent<Movement>();
        adjustRotation(Direction.Up);
        EventManager.OnPacmanEaten += EndEffect;
    }

    private void OnDestroy()
    {
        EventManager.OnPacmanEaten -= EndEffect;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            this.movement.SetDirection(Direction.Up);
        }

        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            this.movement.SetDirection(Direction.Down);
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            this.movement.SetDirection(Direction.Left);
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            this.movement.SetDirection(Direction.Right);
        }

        curDirection = movement.direction;
        // 暂时不让log，以后会改
        if (curDirection != Direction.None)
        {
            Vector2 offset = Utility.GetOffset(curDirection);
            Vector3 direction3D = new Vector3(offset.x, 0, offset.y);
            transform.rotation = Quaternion.LookRotation(direction3D, Vector3.up);
        }

        bool isBlocked = movement.Occupied(curDirection);
        animatedPacman.enabled = (!isBlocked) && (movement.direction != Direction.None);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Glitch"))
        {
            EventManager.PacmanEaten();
        }
    }

    private void adjustRotation(Direction dir)
    {
        if (dir == Direction.None) return;
        Vector2 offset = Utility.GetOffset(dir);
        Vector3 dir3D = new Vector3(offset.x, 0, offset.y);
        transform.rotation = Quaternion.LookRotation(dir3D, Vector3.up);
    }

    private void EndEffect()
    {
        movement.enabled = false;
        
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(DoShake(1.2f, 0.1f));
    }

    private IEnumerator DoShake(float duration, float magnitude)
    {
        Vector3 originPos = pacmanBall.localPosition;
        float timer = 0f;

        while (timer < duration)
        {
            float offsetX = Random.Range(-1f, 1f) * magnitude;
            float offsetY = Random.Range(-1f, 1f) * magnitude;

            pacmanBall.localPosition = originPos + new Vector3(offsetX, offsetY, 0);

            timer += Time.deltaTime;
            yield return null;
        }

        pacmanBall.localPosition = originPos;
        
        if (pacmanCrash != null)
        {
            var crashObj = Instantiate(pacmanCrash,
                transform.position,
                Quaternion.Euler(-90, 0, 0));

            var ps = crashObj.GetComponent<ParticleSystem>();
            if (ps != null)
                ps.Play();
            Destroy(crashObj, 10f);
        }
        
        gameObject.SetActive(false);
    }
}
