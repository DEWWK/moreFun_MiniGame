using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostEyesStill : MonoBehaviour
{
    public GameObject[] eyeCycle;
    
    private float interval = 0.6f;
    private int index;

    private void OnEnable()
    {
        index = 0;
        SetCycle(index);
        InvokeRepeating(nameof(NextCycle), interval, interval);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(NextCycle));
        foreach (var obj in eyeCycle)
        {
            obj.SetActive(false);
        }
    }

    private void NextCycle()
    {
        index = (index + 1) % eyeCycle.Length;
        SetCycle(index);
    }

    private void SetCycle(int activeIdx)
    {
        for (int i = 0; i < eyeCycle.Length; i++)
        {
            eyeCycle[i].SetActive(i == activeIdx);
        }
    }
}
