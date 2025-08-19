using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombAbility : PacmanAbility
{
    public override GadgetType type => GadgetType.Bomb;
    public Renderer rend;
    public Material originMaterial;
    public Material bombMaterial;

    public override void OnAbilityStart()
    {
        rend.material = bombMaterial;
    }

    public override void OnAbilityEnd()
    {   
        EventManager.BigExplode(transform.position);
        rend.material = originMaterial;
    }
}
