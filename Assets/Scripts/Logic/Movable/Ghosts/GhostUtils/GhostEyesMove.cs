using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GhostEyesMove : MonoBehaviour
{
    public GameObject[] eyes;

    public void Show(Direction dir)
    {
        for (int i = 0; i < eyes.Length; i++)
        {
            eyes[i].SetActive(i == (int)dir);
        }
    }

    private void OnDisable()
    {
        foreach (var eye in eyes)
        {
            eye.SetActive(false);
        }
    }
}
