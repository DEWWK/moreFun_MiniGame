using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerPellet : Pellet
{
    public float duration = 10f;
    public override void OnTriggerEnter(Collider other)
    {   
        if (other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            EventManager.PowerPelletEaten(duration);
            base.OnTriggerEnter(other);
        }
    }
}
