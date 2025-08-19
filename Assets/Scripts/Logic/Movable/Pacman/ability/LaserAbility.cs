using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserAbility : PacmanAbility
{
    public override GadgetType type => GadgetType.Laser;
    public GameObject LaserBall;
    public GameObject LaserEndParticle;
    public LayerMask obstacleLayer;

    private void Awake()
    {
        LaserBall.SetActive(false);
        LaserEndParticle.SetActive(false);
    }

    public override void OnAbilityStart()
    {
        LaserBall.SetActive(true);
        LaserEndParticle.SetActive(true);
        UpdateLaser();
    }

    public override void OnAbilityEnd()
    {
        LaserBall.SetActive(false);
        LaserEndParticle.SetActive(false);
    }

    public override void OnAbilityUpdate()
    {
        UpdateLaser();
        
    }

    private void UpdateLaser()
    {
        if (LaserBall == null) return;

        Vector3 startPos = transform.position;
        Vector3 dir = transform.forward;

        if (Physics.Raycast(startPos, dir, out RaycastHit hit, 30f, obstacleLayer))
        {
            Vector3 midPoint = (startPos + hit.point) * 0.5f;

            LaserBall.transform.position = midPoint;

            float distance = Vector3.Distance(startPos, hit.point);
            Vector3 localScale = LaserBall.transform.localScale;
            localScale.z = distance;
            LaserBall.transform.localScale = localScale;

            LaserBall.transform.rotation = Quaternion.LookRotation(dir);

            LaserEndParticle.transform.position = hit.point;
        }
        else
        {
            Vector3 endPoint = startPos + dir * 50f;
            Vector3 midPoint = (startPos + endPoint) * 0.5f;

            LaserBall.transform.position = midPoint;

            float distance = Vector3.Distance(startPos, endPoint);
            Vector3 localScale = LaserBall.transform.localScale;
            localScale.z = distance;
            LaserBall.transform.localScale = localScale;

            LaserBall.transform.rotation = Quaternion.LookRotation(dir);

            LaserEndParticle.transform.position = endPoint;
        }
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
