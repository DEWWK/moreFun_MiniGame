using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum GameEvent
{   
    FunkyTurnAround,
    PelletEaten,
    PowerPelletEaten
}

public static class EventManager
{
    public static int FunkyGroupId = 0;
    public static Action<int, Direction> OnChangeDirection; 
    
    public static event Action<int, Vector3> OnPelletEaten;
    public static void PelletEaten(int score, Vector3 pos)
    {
        OnPelletEaten?.Invoke(score, pos);
    }

    public static event Action<float> OnPowerPelletEaten;
    public static void PowerPelletEaten(float duration)
    {
        OnPowerPelletEaten?.Invoke(duration);
    }

    public static event Action<int, Vector3> OnGhostEaten;
    public static void GhostEaten(int score, Vector3 pos)
    {
        OnGhostEaten?.Invoke(score, pos);
    }

    public static event Action<Vector3> OnExplode;
    public static void Explode(Vector3 pos)
    {
        OnExplode?.Invoke(pos);
    }
    
    public static event Action<Vector3> OnBigExplode;
    public static void BigExplode(Vector3 pos)
    {
        OnBigExplode?.Invoke(pos);
    }

    public static event Action OnPacmanEaten;

    public static void PacmanEaten()
    {
        OnPacmanEaten?.Invoke();
    }
    
    public static event Action<float> OnBeamEaten;
    public static void BeamEaten(float duration)
    {
        OnBeamEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnBombEaten;
    public static void BombEaten(float duration)
    {
        OnBombEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnChildEaten;
    public static void ChildEaten(float duration)
    {
        OnChildEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnElectricEaten;
    public static void ElectricEaten(float duration)
    {
        OnElectricEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnFireEaten;
    public static void FireEaten(float duration)
    {
        OnFireEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnFreezeEaten;
    public static void FreezeEaten(float duration)
    {
        OnFreezeEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnGiantEaten;
    public static void GiantEaten(float duration)
    {
        OnGiantEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnLaserEaten;
    public static void LaserEaten(float duration)
    {   
        // Debug.Log("Laser!");
        OnLaserEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnMagnetEaten;
    public static void MagnetEaten(float duration)
    {
        OnMagnetEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnRadarEaten;
    public static void RadarEaten(float duration)
    {
        OnRadarEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnStealthEaten;
    public static void StealthEaten(float duration)
    {
        OnStealthEaten?.Invoke(duration);
    }
    
    public static event Action<float> OnTornadoEaten;
    public static void TornadoEaten(float duration)
    {
        OnTornadoEaten?.Invoke(duration);
    }
}
