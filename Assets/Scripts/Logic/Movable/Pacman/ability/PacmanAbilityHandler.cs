using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PacmanAbilityHandler : MonoBehaviour
{
    public Dictionary<GadgetType, PacmanAbility> abilityDict;
    private void Awake()
    {
        abilityDict = new Dictionary<GadgetType, PacmanAbility>();
        foreach (var ab in GetComponents<PacmanAbility>())
        {   
            // Debug.Log("found!");
            abilityDict[ab.type] = ab;
        }
    }

    private void OnEnable()
    {
        EventManager.OnBeamEaten += HandleBeamEaten;
        EventManager.OnBombEaten += HandleBombEaten;
        EventManager.OnChildEaten += HandleChildEaten;
        EventManager.OnElectricEaten += HandleElectricEaten;
        EventManager.OnFireEaten += HandleFireEaten;
        EventManager.OnFreezeEaten += HandleFreezeEaten;
        EventManager.OnGiantEaten += HandleGiantEaten;
        EventManager.OnLaserEaten += HandleLaserEaten;
        EventManager.OnMagnetEaten += HandleMagnetEaten;
        EventManager.OnRadarEaten += HandleRadarEaten;
        EventManager.OnStealthEaten += HandleStealthEaten;
        EventManager.OnTornadoEaten += HandleTornadoEaten;
    }

    private void OnDisable()
    {
        EventManager.OnBeamEaten -= HandleBeamEaten;
        EventManager.OnBombEaten -= HandleBombEaten;
        EventManager.OnChildEaten -= HandleChildEaten;
        EventManager.OnElectricEaten -= HandleElectricEaten;
        EventManager.OnFireEaten -= HandleFireEaten;
        EventManager.OnFreezeEaten -= HandleFreezeEaten;
        EventManager.OnGiantEaten -= HandleGiantEaten;
        EventManager.OnLaserEaten -= HandleLaserEaten;
        EventManager.OnMagnetEaten -= HandleMagnetEaten;
        EventManager.OnRadarEaten -= HandleRadarEaten;
        EventManager.OnStealthEaten -= HandleStealthEaten;
        EventManager.OnTornadoEaten -= HandleTornadoEaten;
    }

    private void HandleBeamEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Beam, out var ability))
        {   
            // Debug.Log("Beam!");
            ability.Activate(duration);
        }
    }

    private void HandleBombEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Bomb, out var ability))
        {
            ability.Activate(duration);
        }
    }
    
    private void HandleChildEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Childs, out var ability))
        {
            ability.Activate(duration);
        }
    }
    
    private void HandleElectricEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Electric, out var ability))
        {
            ability.Activate(duration);
        }
    }

    private void HandleFireEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Fire, out var ability))
        {
            ability.Activate(duration);
        }
    }
    
    private void HandleFreezeEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Freeze, out var ability))
        {
            ability.Activate(duration);
        }
    }
    
    private void HandleGiantEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Giant, out var ability))
        {
            ability.Activate(duration);
        }
    }

    private void HandleLaserEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Laser, out var ability))
        {
            ability.Activate(duration);
        }
    }
    
    private void HandleMagnetEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Magnet, out var ability))
        {
            ability.Activate(duration);
        }
    }
    
    private void HandleRadarEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Radar, out var ability))
        {
            ability.Activate(duration);
        }
    }

    private void HandleStealthEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Stealth, out var ability))
        {
            ability.Activate(duration);
        }
    }
    
    private void HandleTornadoEaten(float duration)
    {
        if (abilityDict.TryGetValue(GadgetType.Tornado, out var ability))
        {
            ability.Activate(duration);
        }
    }
}
