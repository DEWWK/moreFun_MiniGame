using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class Visualize : MonoBehaviour
{
    public bool show = true;
    public Color c = Color.yellow;

    private void OnDrawGizmos()
    {
        Collider collider = GetComponent<Collider>();
        if (collider == null) return;
        Gizmos.color = c;
        Gizmos.DrawCube(collider.bounds.center, collider.bounds.size);
    }
}
