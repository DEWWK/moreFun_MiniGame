using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using URPGlitch.Runtime.AnalogGlitch;

public class GlitchEffect : MonoBehaviour
{
    public GameObject pacman;
    public GameObject glitch;
    public Volume volume;
    private AnalogGlitchVolume glitchVolume;
    public AudioSource audioSource;
    public float range = 13f;
    public float maxVolume = 1.2f;

    private void Awake()
    {
        if (volume != null)
        {
            volume.profile.TryGet(out glitchVolume);
        }
    }

    private void Update()
    {
        float distance = Mathf.Abs(pacman.transform.position.z - glitch.transform.position.z);

        if (distance < range)
        {
            float t = 1 - Mathf.Clamp01(distance / range);
            
            glitchVolume.scanLineJitter.value = Mathf.Lerp(0.02f, 0.15f, t);
            glitchVolume.verticalJump.value = Mathf.Lerp(0.01f, 0.05f, t);
            glitchVolume.horizontalShake.value = Mathf.Lerp(0.02f, 0.15f, t);
            glitchVolume.colorDrift.value = Mathf.Lerp(0.04f, 0.2f, t);

            float volume = Mathf.Lerp(0f, maxVolume, t);
            audioSource.volume = volume;
        }
        else
        {
            // 如果距离大于 10，重置参数
            glitchVolume.scanLineJitter.value = 0f;
            glitchVolume.verticalJump.value = 0f;
            glitchVolume.horizontalShake.value = 0f;
            glitchVolume.colorDrift.value = 0f;

            audioSource.volume = 0f;
        }
    }
}
