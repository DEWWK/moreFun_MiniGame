using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GhostCrash : PoolObject
{
    private ParticleSystem particleSystem;

    private void Awake()
    {
        particleSystem = GetComponent<ParticleSystem>();
    }

    public override void OnSpawn()
    {   
        // Debug.Log("Crash Spawned!");
        particleSystem.randomSeed = (uint)Random.Range(1, int.MaxValue);
        particleSystem.Play();
    }

    private void OnParticleSystemStopped()
    {
        PoolManager.Instance.Return(this);
    }
}
