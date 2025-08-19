using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlitchFollow : MonoBehaviour
{
    public string shaderProperty = "_MaxLine";
    private Renderer rend;
    private MaterialPropertyBlock mpb;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        mpb = new MaterialPropertyBlock();
    }

    private void Update()
    {
        rend.GetPropertyBlock(mpb);

        float zPos = transform.position.z;
        mpb.SetFloat(shaderProperty, zPos);
        
        rend.SetPropertyBlock(mpb);
    }
}
