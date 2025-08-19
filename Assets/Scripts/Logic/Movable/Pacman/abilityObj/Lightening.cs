using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class Lightening : MonoBehaviour
{
    private LineRenderer linerender;
    public int segmentCnt = 10;
    public float jaggedness = 0.3f;
    public float duration = 0.3f;
    private float timer = 0;
    public AudioClip ElectricShot;
    private AudioSource audioSource;
    private void Awake()
    {
        audioSource = GameObject.FindWithTag("GadgetAudioSource").GetComponent<AudioSource>();
        linerender = GetComponent<LineRenderer>();
        linerender.enabled = false;
        timer = 0;
    }

    public void EmitLightning(Vector3 startPos, Vector3 targetPos)
    {
        StopAllCoroutines();
        StartCoroutine(DoLightning(startPos, targetPos));
    }

    private IEnumerator DoLightning(Vector3 startPos, Vector3 targetPos)
    {
        linerender.positionCount = segmentCnt;
        linerender.enabled = true;
        
        audioSource.PlayOneShot(ElectricShot);
        
        float spacing = 1f / (segmentCnt - 1);

        for (int i = 0; i < segmentCnt; i++)
        {
            float t = i * spacing;
            Vector3 point = Vector3.Lerp(startPos, targetPos, t);

            Vector3 offset = Random.insideUnitCircle * jaggedness;
            point += offset;

            if (point.y <= 0.6f)
            {
                point = new Vector3(point.x, 0.6f, point.z);
            }
            
            linerender.SetPosition(i, point);
        }

        yield return new WaitForSeconds(duration);
        linerender.enabled = false;
    }

    // private void Update()
    // {
    //     timer += Time.deltaTime;
    //     if (timer > 1f)
    //     {
    //         EmitLightning(new Vector3(0, 0, 0), new Vector3(0, 10, 0));
    //         timer = 0;
    //     }
    // }
}
