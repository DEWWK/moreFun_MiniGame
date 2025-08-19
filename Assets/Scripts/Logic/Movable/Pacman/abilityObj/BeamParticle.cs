using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeamParticle : MonoBehaviour
{
    private ParticleSystem ps;
    private Vector3 lastPos;

    private void Start()
    {
        ps = GetComponent<ParticleSystem>();
        lastPos = transform.position;
    }

    private void Update()
    {
        Vector3 velocity = (transform.position - lastPos) / Time.deltaTime;
        lastPos = transform.position;
        var main = ps.main;
        if (velocity.sqrMagnitude > 0.01f)
        {
            main.startSpeed = velocity.x;
        }
    }
}
