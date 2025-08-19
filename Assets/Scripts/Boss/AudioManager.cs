using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip powerPelletEaten;
    public AudioClip powerPelletActive;

    public AudioClip laserEaten;
    public AudioClip laserActive;
    public AudioClip beamEaten;
    public AudioClip electricEaten;
    public AudioClip electricActive;
    public AudioClip fireEaten;
    public AudioClip fireActive;
    public AudioClip giantEaten;
    public AudioClip bombEaten;
    public AudioClip tornadoEaten;
    public AudioClip tornadoActive;
    public AudioClip childEaten;
    public AudioClip childActive;

    public AudioSource audioSource;
    private Coroutine gadgetRoutine;

    private void OnEnable()
    {
        EventManager.OnPowerPelletEaten += powerPelletAudio;
        EventManager.OnBeamEaten += BeamAudio;
        EventManager.OnBombEaten += BombAudio;
        EventManager.OnChildEaten += ChildAudio;
        EventManager.OnElectricEaten += ElectricAudio;
        EventManager.OnFireEaten += FireAudio;
        EventManager.OnGiantEaten += GiantAudio;
        EventManager.OnLaserEaten += LaserAudio;
        EventManager.OnTornadoEaten += TornadoAudio;
    }

    private void OnDisable()
    {
        EventManager.OnPowerPelletEaten -= powerPelletAudio;
        EventManager.OnBeamEaten -= BeamAudio;
        EventManager.OnBombEaten -= BombAudio;
        EventManager.OnChildEaten -= ChildAudio;
        EventManager.OnElectricEaten -= ElectricAudio;
        EventManager.OnFireEaten -= FireAudio;
        EventManager.OnGiantEaten -= GiantAudio;
        EventManager.OnLaserEaten -= LaserAudio;
        EventManager.OnTornadoEaten -= TornadoAudio;
    }

    private void powerPelletAudio(float duration)
    {
        if (gadgetRoutine != null)
        {
            StopCoroutine(gadgetRoutine);
            gadgetRoutine = null;
        }
        gadgetRoutine = StartCoroutine(PowerPelletAudioRoutine(duration));
    }
    
    private IEnumerator PowerPelletAudioRoutine(float duration)
    {
        // 播放一次 powerPelletEaten
        audioSource.loop = false;
        audioSource.clip = powerPelletEaten;
        audioSource.Play();

        // 等待音效播放完毕
        yield return new WaitForSeconds(powerPelletEaten.length);

        // 开始循环播放 powerPelletActive
        audioSource.clip = powerPelletActive;
        audioSource.loop = true;
        audioSource.Play();

        // 等待 duration 秒
        yield return new WaitForSeconds(duration);

        // 停止循环播放
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;

        gadgetRoutine = null;
    }
    private void BombAudio(float duration)
    {
        if (gadgetRoutine != null)
        {
            StopCoroutine(gadgetRoutine);
            gadgetRoutine = null;
        }
        gadgetRoutine = StartCoroutine(BombAudioRoutine(duration));
    }
    
    private IEnumerator BombAudioRoutine(float duration)
    {
        // 播放一次 powerPelletEaten
        audioSource.loop = false;
        audioSource.clip = bombEaten;
        audioSource.Play();

        // 等待音效播放完毕
        yield return new WaitForSeconds(bombEaten.length);

        gadgetRoutine = null;
    }
    private void LaserAudio(float duration)
    {
        if (gadgetRoutine != null)
        {
            StopCoroutine(gadgetRoutine);
            gadgetRoutine = null;
        }
        gadgetRoutine = StartCoroutine(LaserAudioRoutine(duration));
    }
    
    private IEnumerator LaserAudioRoutine(float duration)
    {
        // 播放一次 powerPelletEaten
        audioSource.loop = false;
        audioSource.clip = laserEaten;
        audioSource.Play();

        // 等待音效播放完毕
        yield return new WaitForSeconds(laserEaten.length);

        // 开始循环播放 powerPelletActive
        audioSource.clip = laserActive;
        audioSource.loop = true;
        audioSource.Play();

        // 等待 duration 秒
        yield return new WaitForSeconds(duration);

        // 停止循环播放
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;

        gadgetRoutine = null;
    }
    private void BeamAudio(float duration)
    {
        if (gadgetRoutine != null)
        {
            StopCoroutine(gadgetRoutine);
            gadgetRoutine = null;
        }
        gadgetRoutine = StartCoroutine(BeamAudioRoutine(duration));
    }
    
    private IEnumerator BeamAudioRoutine(float duration)
    {
        // 播放一次 powerPelletEaten
        audioSource.loop = false;
        audioSource.clip = beamEaten;
        audioSource.Play();

        // 等待音效播放完毕
        yield return new WaitForSeconds(beamEaten.length);

        // 开始循环播放 powerPelletActive
        audioSource.clip = laserActive;
        audioSource.loop = true;
        audioSource.Play();

        // 等待 duration 秒
        yield return new WaitForSeconds(duration);

        // 停止循环播放
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;

        gadgetRoutine = null;
    }
    private void GiantAudio(float duration)
    {
        if (gadgetRoutine != null)
        {
            StopCoroutine(gadgetRoutine);
            gadgetRoutine = null;
        }
        gadgetRoutine = StartCoroutine(GiantAudioRoutine(duration));
    }
    
    private IEnumerator GiantAudioRoutine(float duration)
    {
        // 播放一次 powerPelletEaten
        audioSource.loop = false;
        audioSource.clip = giantEaten;
        audioSource.Play();

        // 等待音效播放完毕
        yield return new WaitForSeconds(giantEaten.length);

        gadgetRoutine = null;
    }
    private void FireAudio(float duration)
    {
        if (gadgetRoutine != null)
        {
            StopCoroutine(gadgetRoutine);
            gadgetRoutine = null;
        }
        gadgetRoutine = StartCoroutine(FireAudioRoutine(duration));
    }
    
    private IEnumerator FireAudioRoutine(float duration)
    {
        // 播放一次 powerPelletEaten
        audioSource.loop = false;
        audioSource.clip = fireEaten;
        audioSource.Play();

        // 等待音效播放完毕
        yield return new WaitForSeconds(fireEaten.length);

        // 开始循环播放 powerPelletActive
        audioSource.clip = fireActive;
        audioSource.loop = true;
        audioSource.Play();

        // 等待 duration 秒
        yield return new WaitForSeconds(duration);

        // 停止循环播放
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;

        gadgetRoutine = null;
    }
    private void TornadoAudio(float duration)
    {
        if (gadgetRoutine != null)
        {
            StopCoroutine(gadgetRoutine);
            gadgetRoutine = null;
        }
        gadgetRoutine = StartCoroutine(TornadoAudioRoutine(duration));
    }
    
    private IEnumerator TornadoAudioRoutine(float duration)
    {
        // 播放一次 powerPelletEaten
        audioSource.loop = false;
        audioSource.clip = tornadoEaten;
        audioSource.Play();

        // 等待音效播放完毕
        yield return new WaitForSeconds(tornadoEaten.length);

        // 开始循环播放 powerPelletActive
        audioSource.clip = tornadoActive;
        audioSource.loop = true;
        audioSource.Play();

        // 等待 duration 秒
        yield return new WaitForSeconds(duration);

        // 停止循环播放
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;

        gadgetRoutine = null;
    }
    private void ChildAudio(float duration)
    {
        if (gadgetRoutine != null)
        {
            StopCoroutine(gadgetRoutine);
            gadgetRoutine = null;
        }
        gadgetRoutine = StartCoroutine(ChildAudioRoutine(duration));
    }
    
    private IEnumerator ChildAudioRoutine(float duration)
    {
        // 播放一次 powerPelletEaten
        audioSource.loop = false;
        audioSource.clip = childEaten;
        audioSource.Play();

        // 等待音效播放完毕
        yield return new WaitForSeconds(childEaten.length);

        // 开始循环播放 powerPelletActive
        audioSource.clip = childActive;
        audioSource.loop = true;
        audioSource.Play();

        // 等待 duration 秒
        yield return new WaitForSeconds(duration);

        // 停止循环播放
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;

        gadgetRoutine = null;
    }
    private void ElectricAudio(float duration)
    {
        if (gadgetRoutine != null)
        {
            StopCoroutine(gadgetRoutine);
            gadgetRoutine = null;
        }
        gadgetRoutine = StartCoroutine(ElectircAudioRoutine(duration));
    }
    
    private IEnumerator ElectircAudioRoutine(float duration)
    {
        // 播放一次 powerPelletEaten
        audioSource.loop = false;
        audioSource.clip = electricEaten;
        audioSource.Play();

        // 等待音效播放完毕
        yield return new WaitForSeconds(electricEaten.length);

        // 开始循环播放 powerPelletActive
        audioSource.clip = electricActive;
        audioSource.loop = true;
        audioSource.Play();

        // 等待 duration 秒
        yield return new WaitForSeconds(duration);

        // 停止循环播放
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;

        gadgetRoutine = null;
    }
}
