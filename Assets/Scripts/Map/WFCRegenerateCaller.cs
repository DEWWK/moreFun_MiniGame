using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WFCRegenerateCaller : MonoBehaviour
{
    public LevelSpawner levelSpawner;

    // public int[] seeds = new int[] {
    //     254243610,   1065958888,  1091909619
    // };
    private int idx = 0;
    public void Regenerate()
    {
        if (levelSpawner == null)
        {
            Debug.LogWarning("WFCManager not assigned!");
        }
        else
        {
            levelSpawner.seed = Random.Range(0, int.MaxValue);
            // levelSpawner.seed = 1040472890;
            // levelSpawner.seed = seeds[idx++];
            Debug.Log("Regenerate with new seed: " + levelSpawner.seed);
            levelSpawner.Generate();
        }
    }
}
