using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolObject : MonoBehaviour
{
   public int key;
   
   public virtual void OnSpawn() {}
   public virtual void OnDespawn() {}
}
