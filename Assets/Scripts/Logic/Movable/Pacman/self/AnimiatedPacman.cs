using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class AnimiatedPacman : MonoBehaviour
{
    public MeshFilter meshFilter { get; private set; }
    public Mesh[] meshes;
    public float animationTime = 0.25f;
    public int animationFrame { get; private set; }

    private void Awake()
    {
        this.meshFilter = GetComponent<MeshFilter>();
    }

    private void OnEnable()
    {   
        CancelInvoke(nameof(Advance));
        InvokeRepeating(nameof(Advance), animationTime, animationTime);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(Advance));
        animationFrame = 0;
        if (meshes != null && meshes.Length > 0)
        {
            meshFilter.mesh = meshes[0];
        }
    }

    private void Advance()
    {
        animationFrame = (animationFrame + 1) % meshes.Length;
        meshFilter.mesh = meshes[animationFrame];
    }
}
