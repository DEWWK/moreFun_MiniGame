using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GlitchyBodyColor : MonoBehaviour
{
    // public Color[] colors;
    private string[] colors =
    {
        "#FA0000", "#FAC306", "#FF00A2",
        "#00FDDA", "#46FA00"
    };
    public MeshRenderer rend;
    public MaterialPropertyBlock mpb;
    public float cycleDuration = 0.2f;
    public string baseColor = "_BaseColor";
    public string emissionColor = "_EmissionColor";
    public float emissionIntensity = 0.8f;

    private int curIdx = 0;
    private float timer = 0f;
    private Color c;

    public void Awake()
    {
        mpb = new MaterialPropertyBlock();
        
        rend.GetPropertyBlock(mpb);
        ColorUtility.TryParseHtmlString(colors[0], out c);
        mpb.SetColor(baseColor, c);
        mpb.SetColor(emissionColor, c * emissionIntensity);
        rend.SetPropertyBlock(mpb);
    }

    public void Update()
    {
        timer += Time.deltaTime;
        if (timer >= cycleDuration)
        {
            timer = 0f;
            curIdx = (curIdx + 1) % colors.Length;
            
            rend.GetPropertyBlock(mpb);
            ColorUtility.TryParseHtmlString(colors[curIdx], out c);
            mpb.SetColor(baseColor, c);
            mpb.SetColor(emissionColor, c * emissionIntensity);
            rend.SetPropertyBlock(mpb);
        }
    }
}
