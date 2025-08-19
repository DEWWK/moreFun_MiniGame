using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElectricAbility : PacmanAbility
{
    public override GadgetType type => GadgetType.Electric;
    public GameObject ElectricBall;
    public GameObject LightningLine;
    private Lightening lightening;
    public LayerMask ghostLayer;
    public float detectRadius = 20f;
    public float lightningCooldown = 0.8f;
    public float lastLightningTime = -999f;
    

    public void Awake()
    {   
        ElectricBall.SetActive(false);
        LightningLine.SetActive(false);
        lightening = LightningLine.GetComponent<Lightening>();
    }
    
    public override void OnAbilityStart()
    {
        ElectricBall.SetActive(true);
        LightningLine.SetActive(true);
    }

    public override void OnAbilityEnd()
    {
        ElectricBall.SetActive(false);
        LightningLine.SetActive(false);
    }

    public override void OnAbilityUpdate()
    {
        if (Time.time - lastLightningTime < lightningCooldown) return;

        Collider[] ghosts = Physics.OverlapSphere(transform.position, detectRadius, ghostLayer);

        if (ghosts.Length == 0) return;

        Collider nearest = null;
        float minDist = float.MaxValue;
        foreach (var ghost in ghosts)
        {
            float dist = Vector3.Distance(transform.position, ghost.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = ghost;
            }
        }

        if (nearest != null)
        {
            lastLightningTime = Time.time;
            lightening.EmitLightning(transform.position, nearest.transform.position);
            var ghost = nearest.GetComponent<GhostBase>();
            if (ghost != null)
            {
                ghost.SwitchState(StateType.Eaten);
            }
        }
    }
    
}
