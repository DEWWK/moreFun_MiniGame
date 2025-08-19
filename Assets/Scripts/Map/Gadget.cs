using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GadgetType
{   
    Beam,
    Bomb,
    Childs,
    Electric,
    Fire,
    Freeze,
    Giant,
    Laser,
    Magnet,
    Radar,
    Stealth,
    Tornado,
    None
}
public class Gadget : Pellet
{
    public float duration = 8f;
    public GadgetType type;

    public override void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {   
            TriggerGadgetEvent();
            base.OnTriggerEnter(other);
        }
    }

    void TriggerGadgetEvent()
    {
        switch (type)
        {
            case GadgetType.Beam:
                EventManager.BeamEaten(duration);
                break;
            case GadgetType.Bomb:
                EventManager.BombEaten(duration);
                break;
            case GadgetType.Childs:
                EventManager.ChildEaten(duration);
                break;
            case GadgetType.Electric:
                EventManager.ElectricEaten(duration);
                break;
            case GadgetType.Fire:
                EventManager.FireEaten(duration);
                break;
            case GadgetType.Freeze:
                EventManager.FreezeEaten(duration);
                break;
            case GadgetType.Giant:
                EventManager.GiantEaten(duration);
                break;
            case GadgetType.Laser:
                EventManager.LaserEaten(duration);
                break;
            case GadgetType.Magnet:
                EventManager.MagnetEaten(duration);
                break;
            case GadgetType.Radar:
                EventManager.RadarEaten(duration);
                break;
            case GadgetType.Stealth:
                EventManager.StealthEaten(duration);
                break;
            case GadgetType.Tornado:
                EventManager.TornadoEaten(duration);
                break;
        }
    }
}
