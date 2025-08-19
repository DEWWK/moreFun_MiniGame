using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public class BeamAbility : PacmanAbility
{
    public override GadgetType type => GadgetType.Beam;
    public GameObject BeamBall;

    public void Awake()
    {   
        BeamBall.SetActive(false);
    }

    public override void OnAbilityStart()
    {
        BeamBall.SetActive(true);
    }

    public override void OnAbilityEnd()
    {
        BeamBall.SetActive(false);
    }

    public override void OnAbilityUpdate()
    {
        BeamBall.transform.rotation = Quaternion.identity;
        BeamBall.transform.position = new Vector3(transform.position.x,
            transform.position.y + 0.25f,
            transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ghost"))
        {
            var ghost = other.GetComponent<GhostBase>();
            if (ghost != null)
            {
                ghost.SwitchState(StateType.Eaten);
            }
        }
    }
}
