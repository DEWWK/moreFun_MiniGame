using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pellet : PoolObject
{
   public int points = 1;

   public virtual void OnTriggerEnter(Collider other)
   {
      if (other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
      {
         EventManager.PelletEaten(points, transform.position);
         PoolManager.Instance.Return(this);
      }
   }
}
