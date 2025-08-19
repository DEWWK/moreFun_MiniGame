using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct PColor
{
    public Color color;
    public float intensity;

    public PColor(string hex, float intensity = 1f)
    {
        ColorUtility.TryParseHtmlString(hex, out color);
        this.intensity = intensity;
    }
}
public class BackgroundColor : MonoBehaviour
{
    // 在 Inspector 中设置这些颜色
    public PColor normalColor = new PColor(AbilityColors.Normal, 1.5f );
    public PColor beamColor = new PColor(AbilityColors.Beam, 3f);
    public PColor bombColor = new PColor (AbilityColors.Bomb, 2.5f );
    public PColor childColor = new PColor (AbilityColors.Normal, 3.0f );
    public PColor electricColor = new PColor ( AbilityColors.Electric, 3.0f );
    public PColor fireColor = new PColor (AbilityColors.Fire, 3.0f );
    public PColor freezeColor = new PColor { color = Color.magenta, intensity = 2.5f };
    public PColor giantColor = new PColor(AbilityColors.Giant, 3.0f);
    public PColor laserColor = new PColor (AbilityColors.Laser, 3.0f );
    public PColor magnetColor = new PColor { color = Color.green, intensity = 2.5f };
    public PColor radarColor = new PColor { color = Color.blue, intensity = 2.5f };
    public PColor stealthColor = new PColor { color = Color.black, intensity = 2.5f };
    public PColor tornadoColor = new PColor (AbilityColors.Tornado, 3.0f);
    public PColor powerPelletColor = new PColor (AbilityColors.PowerPellet, 3.0f );

    // 背景材质引用
    public Renderer renderer;

    // 颜色过渡的持续时间
    public float duration = 2.5f;
    
    private MaterialPropertyBlock mpb;

    private void Awake()
    {
        mpb = new MaterialPropertyBlock();
        
        renderer.GetPropertyBlock(mpb);
        
        mpb.SetColor("_BaseColor", normalColor.color);
        mpb.SetColor("_EmissionColor", normalColor.color * normalColor.intensity);
        
        renderer.SetPropertyBlock(mpb);
        
    }

    private void OnEnable()
    {
        // 订阅事件
        EventManager.OnBeamEaten += ChangeBackgroundColorToBeam;
        EventManager.OnBombEaten += ChangeBackgroundColorToBomb;
        EventManager.OnChildEaten += ChangeBackgroundColorToChild;
        EventManager.OnElectricEaten += ChangeBackgroundColorToElectric;
        EventManager.OnFireEaten += ChangeBackgroundColorToFire;
        EventManager.OnFreezeEaten += ChangeBackgroundColorToFreeze;
        EventManager.OnGiantEaten += ChangeBackgroundColorToGiant;
        EventManager.OnLaserEaten += ChangeBackgroundColorToLaser;
        EventManager.OnMagnetEaten += ChangeBackgroundColorToMagnet;
        EventManager.OnRadarEaten += ChangeBackgroundColorToRadar;
        EventManager.OnStealthEaten += ChangeBackgroundColorToStealth;
        EventManager.OnTornadoEaten += ChangeBackgroundColorToTornado;
        EventManager.OnPowerPelletEaten += ChangeBackgroundColorToPowerPellet;
    }

    private void OnDisable()
    {
        // 取消订阅事件
        EventManager.OnBeamEaten -= ChangeBackgroundColorToBeam;
        EventManager.OnBombEaten -= ChangeBackgroundColorToBomb;
        EventManager.OnChildEaten -= ChangeBackgroundColorToChild;
        EventManager.OnElectricEaten -= ChangeBackgroundColorToElectric;
        EventManager.OnFireEaten -= ChangeBackgroundColorToFire;
        EventManager.OnFreezeEaten -= ChangeBackgroundColorToFreeze;
        EventManager.OnGiantEaten -= ChangeBackgroundColorToGiant;
        EventManager.OnLaserEaten -= ChangeBackgroundColorToLaser;
        EventManager.OnMagnetEaten -= ChangeBackgroundColorToMagnet;
        EventManager.OnRadarEaten -= ChangeBackgroundColorToRadar;
        EventManager.OnStealthEaten -= ChangeBackgroundColorToStealth;
        EventManager.OnTornadoEaten -= ChangeBackgroundColorToTornado;
        EventManager.OnPowerPelletEaten -= ChangeBackgroundColorToPowerPellet;
    }

    // 改变背景颜色
    private void ChangeBackgroundColor(PColor newColor)
    {   
        StopAllCoroutines(); // 停止所有正在运行的协程
        
        mpb.SetColor("_BaseColor", newColor.color);
        mpb.SetColor("_EmissionColor", newColor.color * newColor.intensity);
        
        renderer.SetPropertyBlock(mpb);
        
        StartCoroutine(ChangeColorGradually(newColor, normalColor)); // 启动颜色渐变协程
    }

    // 平滑地过渡到目标颜色
    private System.Collections.IEnumerator ChangeColorGradually(PColor startColor, PColor targetColor)
    {
        float timer = 0f;
        
        Color.RGBToHSV(startColor.color, out float h1, out float s1, out float v1);
        Color.RGBToHSV(targetColor.color, out float h2, out float s2, out float v2);

        if (Mathf.Abs(h2 - h1) > 0.5f)
        {
            if (h1 > h2) h2 += 1f;
            else h1 += 1f;
        }
        
        // 持续过渡，直到达到目标颜色
        while (timer < duration)
        {
            float t = timer / duration;
        
            float h = Mathf.Lerp(h1, h2, t) % 1f;
            float s = Mathf.Lerp(s1, s2, t);
            float v = Mathf.Lerp(v1, v2, t);
            var curColor = Color.HSVToRGB(h, s, v);
            var curIntensity = Mathf.Lerp(startColor.intensity, targetColor.intensity, t);
            mpb.SetColor("_BaseColor", curColor);
            mpb.SetColor("_EmissionColor", curColor * curIntensity);
            renderer.SetPropertyBlock(mpb);
            
            timer += Time.deltaTime;
            yield return null;
        }
        
        mpb.SetColor("_BaseColor", targetColor.color);
        mpb.SetColor("_EmissionColor", targetColor.color * targetColor.intensity);
        renderer.SetPropertyBlock(mpb);
    }

    // 事件处理方法，改变背景颜色为对应的道具颜色
    private void ChangeBackgroundColorToBeam(float d) => ChangeBackgroundColor(beamColor);
    private void ChangeBackgroundColorToBomb(float d) => ChangeBackgroundColor(bombColor);
    private void ChangeBackgroundColorToChild(float d) => ChangeBackgroundColor(childColor);
    private void ChangeBackgroundColorToElectric(float d) => ChangeBackgroundColor(electricColor);
    private void ChangeBackgroundColorToFire(float d) => ChangeBackgroundColor(fireColor);
    private void ChangeBackgroundColorToFreeze(float d) => ChangeBackgroundColor(freezeColor);
    private void ChangeBackgroundColorToGiant(float d) => ChangeBackgroundColor(giantColor);
    private void ChangeBackgroundColorToLaser(float d) => ChangeBackgroundColor(laserColor);
    private void ChangeBackgroundColorToMagnet(float d) => ChangeBackgroundColor(magnetColor);
    private void ChangeBackgroundColorToRadar(float d) => ChangeBackgroundColor(radarColor);
    private void ChangeBackgroundColorToStealth(float d) => ChangeBackgroundColor(stealthColor);
    private void ChangeBackgroundColorToTornado(float d) => ChangeBackgroundColor(tornadoColor);
    private void ChangeBackgroundColorToPowerPellet(float duration) => ChangeBackgroundColor(powerPelletColor);
}
