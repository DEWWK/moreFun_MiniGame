using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class GhostEyesController : MonoBehaviour
{
    protected Movement movement;
    public Direction dir; 
    
    public GameObject eyesMove;
    public GameObject eyesStill;
    private GhostEyesMove moveScript;

    private void Awake()
    {
        movement = GetComponentInParent<Movement>();
        moveScript = eyesMove.GetComponent<GhostEyesMove>();

        if (eyesMove == null || eyesStill == null)
        {
            Debug.LogError("SubObject Missing!");
        }
    }

    protected void Update()
    {
        if (movement == null) return;

        Direction dir = movement.direction;

        if (dir == Direction.None)
        {
            eyesMove.SetActive(false);
            eyesStill.SetActive(true);
        }
        else
        {
            eyesMove.SetActive(true);
            eyesStill.SetActive(false);

            moveScript.Show(dir); 
        }
    }
    
}
