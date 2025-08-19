using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChildAbility : PacmanAbility
{
    public override GadgetType type => GadgetType.Childs;
    public GameObject child;
    public float spawnInterval = 2f;

    public override void OnAbilityStart()
    {
        InvokeRepeating(nameof(GenChild), 0f, spawnInterval);
    }

    public override void OnAbilityEnd()
    {
        CancelInvoke(nameof(GenChild));
    }

    private void GenChild()
    {
        if (child != null)
        {
            Instantiate(child, transform.position, transform.rotation);
        }
    }
}
