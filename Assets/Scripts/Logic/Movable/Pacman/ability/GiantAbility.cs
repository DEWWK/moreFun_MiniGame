using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiantAbility : PacmanAbility
{
    public override GadgetType type => GadgetType.Giant;
    public float scaleTime = 1.2f;
    public float maxScaleMulti = 1.5f;
    public Transform pacmanBall;
    
    private Vector3 originScale;
    private Vector3 maxScale;
    private float originY;
    private float maxY;

    private Coroutine scaleRoutine;

    public AudioClip GiantShrink;
    private AudioSource audioSource;

    public void Awake()
    {   
        originScale = pacmanBall.localScale;
        originY = pacmanBall.position.y;
        maxScale = originScale * maxScaleMulti;
        maxY = originY * maxScaleMulti;
        audioSource = GameObject.FindWithTag("GadgetAudioSource").GetComponent<AudioSource>();
    }

    public override void OnAbilityStart()
    {
        if (scaleRoutine != null)
            StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleRoutine());
    }

    public override void OnAbilityEnd()
    {
       if (scaleRoutine != null)
           StopCoroutine(scaleRoutine);

       pacmanBall.localScale = originScale;
       pacmanBall.position = new Vector3(pacmanBall.position.x, originY, pacmanBall.position.z);
    }

    private IEnumerator ScaleRoutine()
    {
        float t = 0f;

        while (t < scaleTime)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / scaleTime);
            pacmanBall.localScale = Vector3.Lerp(originScale, maxScale, progress);
            var newY = Mathf.Lerp(originY, maxY, progress);
            pacmanBall.position = new Vector3(pacmanBall.position.x, newY, pacmanBall.position.z);
            yield return null;
        }

        yield return new WaitForSeconds(timer - scaleTime);

        t = 0f;
        audioSource.PlayOneShot(GiantShrink);
        while (t < scaleTime)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / scaleTime);
            pacmanBall.localScale = Vector3.Lerp(maxScale, originScale, progress);
            var newY = Mathf.Lerp(maxY, originY, progress);
            pacmanBall.position = new Vector3(pacmanBall.position.x, newY, pacmanBall.position.z);
            yield return null;
        }

        pacmanBall.localScale = originScale;
        pacmanBall.position = new Vector3(pacmanBall.position.x, originY, pacmanBall.position.z);
    }
}