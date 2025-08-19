using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Passage : PoolObject
{
    public float targetX;
    private void OnTriggerEnter(Collider other)
    {
        float z = transform.position.z;
        other.transform.position = new Vector3(targetX, 0.5f, z);
    }
}
