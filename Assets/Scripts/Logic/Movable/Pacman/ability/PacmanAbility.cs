using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PacmanAbility : MonoBehaviour
{
    protected float timer;
    public virtual GadgetType type => GadgetType.None;

    public virtual void Activate(float duration)
    {   
        timer = duration;
        enabled = true;
        OnAbilityStart();
    }

    public virtual void DeActivate()
    {
        OnAbilityEnd();
        enabled = false;
    }

    public virtual void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            DeActivate();
        }
        else
        {
            OnAbilityUpdate();
        }
    }

    public virtual void OnAbilityStart() {}
    public virtual void OnAbilityEnd() {}
    public virtual void OnAbilityUpdate() {}
}
