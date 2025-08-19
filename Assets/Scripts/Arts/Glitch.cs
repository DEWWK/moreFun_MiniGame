using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Glitch : MonoBehaviour
{
    public Transform target { get; private set; }
    public float maxDis = 28f;
    public float speed = 3f;

    public void Awake()
    {
        target = GameObject.FindWithTag("Pacman").transform;
    }

    public void Update()
    {
        if (target.position.z < 29f) return;
        
        float dis = target.position.z - transform.position.z;

        if (dis > maxDis)
        {
            transform.position = new Vector3(transform.position.x, 
                transform.position.y, 
                target.position.z - maxDis);
        }
        else
        {
            transform.position += new Vector3(0, 0, speed * Time.deltaTime);
        }
    }
}
