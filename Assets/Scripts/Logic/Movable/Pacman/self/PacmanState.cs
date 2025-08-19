using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PacmanState : MonoBehaviour
{
    private bool unbeatable;

    private void OnCollisionEnter(Collision other)
    {   
        // 检查能力脚本是否启用

        if (other.gameObject.layer == LayerMask.NameToLayer("Ghost"))
        {
            var ghost = other.gameObject.GetComponent<GhostBase>();
            unbeatable = false;
            if ((GetComponent<GiantAbility>() != null && GetComponent<GiantAbility>().enabled) ||
                (GetComponent<BombAbility>() != null && GetComponent<BombAbility>().enabled) ||
                (GetComponent<FireAbility>() != null && GetComponent<FireAbility>().enabled))
            {
                unbeatable = true;
            }
            // 如果Pacman处于无敌状态，或者幽灵处于恐惧状态，那么幽灵被吃
            if (unbeatable)
            {
                ghost.SwitchState(StateType.Eaten);
                if (GetComponent<BombAbility>() != null && GetComponent<BombAbility>().enabled)
                {
                    EventManager.Explode(transform.position);
                }
            }
            // 反之pacman被吃
            else
            {
                EventManager.PacmanEaten();
                ghost.StartCoroutine(ghost.StopEffect());
            }
        }
    }
}
