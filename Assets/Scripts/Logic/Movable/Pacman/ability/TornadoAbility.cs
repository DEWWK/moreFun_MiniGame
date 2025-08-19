using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TornadoAbility : PacmanAbility
{
    public override GadgetType type => GadgetType.Tornado;
    public Tornado tornado;

    public override void OnAbilityStart()
    {
        PoolManager.Instance.Get<Tornado>(tornado.key,
            new Vector3(transform.position.x, 0.5f, transform.position.z),
            Quaternion.identity);
    }
}
