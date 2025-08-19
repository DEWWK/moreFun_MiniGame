using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorController : MonoBehaviour
{
    public Material RainbowMaterial;

    public float cycleDuration = 5f;

    // Update is called once per frame
    void Update()
    {
        if (RainbowMaterial == null) return;

        float hue = Mathf.Repeat(Time.time / cycleDuration, 1f);
        Color rainbowColor = Color.HSVToRGB(hue, 1f, 1f);

        RainbowMaterial.color = rainbowColor;
    }
}
