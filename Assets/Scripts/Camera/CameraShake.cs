using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CameraShake : MonoBehaviour
{
    public Vector3 maxAngShake = Vector3.one * 2;

    public float frequency = 25;
    public float duration = 0.5f;

    private float seed;
    private Coroutine shakeCoroutine;
    private Quaternion originalRotation;

    private void Awake()
    {
        seed = Random.value;
        originalRotation = transform.localRotation;
        EventManager.OnPowerPelletEaten += StartShake;
        EventManager.OnBeamEaten += StartShake;
        EventManager.OnBombEaten += StartShake;
        EventManager.OnChildEaten += StartShake;
        EventManager.OnElectricEaten += StartShake;
        EventManager.OnFireEaten += StartShake;
        EventManager.OnFreezeEaten += StartShake;
        EventManager.OnGiantEaten += StartShake;
        EventManager.OnLaserEaten += StartShake;
        EventManager.OnMagnetEaten += StartShake;
        EventManager.OnRadarEaten += StartShake;
        EventManager.OnStealthEaten += StartShake;
        EventManager.OnTornadoEaten += StartShake;
        EventManager.OnExplode += StartShakeBomb;
        EventManager.OnBigExplode += StartShakeBigBomb;
    }

    private void OnDisable()
    {   
        EventManager.OnPowerPelletEaten -= StartShake;
        EventManager.OnBeamEaten -= StartShake;
        EventManager.OnBombEaten -= StartShake;
        EventManager.OnChildEaten -= StartShake;
        EventManager.OnElectricEaten -= StartShake;
        EventManager.OnFireEaten -= StartShake;
        EventManager.OnFreezeEaten -= StartShake;
        EventManager.OnGiantEaten -= StartShake;
        EventManager.OnLaserEaten -= StartShake;
        EventManager.OnMagnetEaten -= StartShake;
        EventManager.OnRadarEaten -= StartShake;
        EventManager.OnStealthEaten -= StartShake;
        EventManager.OnTornadoEaten -= StartShake;
        EventManager.OnExplode -= StartShakeBomb;
        EventManager.OnBigExplode -= StartShakeBigBomb;
    }

    private void StartShake(float d)
    {
        // if (shakeCoroutine != null)
        // {
        //     StopCoroutine(shakeCoroutine);
        // }
        seed = Random.value;
        shakeCoroutine = StartCoroutine(ShakeCoroutine(0.6f));
    }
    
    private void StartShakeBomb(Vector3 p)
    {
        // if (shakeCoroutine != null)
        // {
        //     StopCoroutine(shakeCoroutine);
        // }
        seed = Random.value;
        shakeCoroutine = StartCoroutine(ShakeCoroutine(0.4f));
    }
    
    private void StartShakeBigBomb(Vector3 p)
    {
        // if (shakeCoroutine != null)
        // {
        //     StopCoroutine(shakeCoroutine);
        // }
        seed = Random.value;
        shakeCoroutine = StartCoroutine(ShakeCoroutine(0.8f));
    }

    private IEnumerator ShakeCoroutine(float strength)
    {   
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float curStrenth = Mathf.Lerp(strength, 0f, timer / duration);
            ShakeRotate(curStrenth);
            yield return null;
        }

        transform.localRotation = originalRotation;
    }

    private void ShakeRotate(float strength)
    {
        Vector3 offset = new Vector3(
         maxAngShake.x * (Mathf.PerlinNoise(seed + 3, Time.time * frequency) * 2 - 1),
         maxAngShake.y * (Mathf.PerlinNoise(seed + 4, Time.time * frequency) * 2 - 1),
         maxAngShake.z * (Mathf.PerlinNoise(seed + 5, Time.time * frequency) * 2 - 1))
        * strength;

        transform.localRotation = originalRotation * Quaternion.Euler(offset);
    }
}
