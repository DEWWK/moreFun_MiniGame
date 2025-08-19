using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

// 每个Level的Gadget配置
public class LevelGadgetConfig
{
    public bool hasGadget;
    public GadgetType[] gadgets;
}

public class MapSpawner : MonoBehaviour
{
    public Transform pacman;

    public LevelSpawner[] spawners;

    private int levelLength = 28;

    private int curIndex = 0;

    private float targetZ = 29.0f;

    private List<GadgetType> gadgetCycle = new List<GadgetType>();
    private int gadgetCycleIndex = 0;
    private LevelGadgetConfig lastLevelConfig = null;
    private int powerPelletLevelCnt = 0;

    private List<GadgetType> gs = new List<GadgetType>()
    {
        GadgetType.Beam,
        GadgetType.Bomb,
        GadgetType.Electric,
        GadgetType.Fire,
        GadgetType.Giant,
        GadgetType.Laser,
        GadgetType.Tornado,
    };
    
    void Start()
    {   
        Random.InitState(Guid.NewGuid().GetHashCode());
        spawners[curIndex].seed = Random.Range(0, int.MaxValue);
        spawners[0].transform.position = new Vector3(0, 0, 29);
        // spawners[0].Generate();
        var config = GetNextLevelGadgetConfig();
        spawners[0].shouldSpawnPowerPellet = true;
        spawners[0].gadgetsToSpawn = config.gadgets;
        StartCoroutine(spawners[0].Generate());
    }

    // Update is called once per frame
    void Update()
    {
        float pacmanZ = pacman.position.z;

        if (pacmanZ >= targetZ)
        {
            targetZ += levelLength;
            curIndex = (curIndex + 1) % spawners.Length;
            spawners[curIndex].transform.position = new Vector3(0, 0, targetZ);
            Random.InitState(Guid.NewGuid().GetHashCode());
            spawners[curIndex].seed = Random.Range(0, int.MaxValue);
            var config = GetNextLevelGadgetConfig();
            spawners[curIndex].gadgetsToSpawn = config.gadgets;

            powerPelletLevelCnt++;
            spawners[curIndex].shouldSpawnPowerPellet = (powerPelletLevelCnt % 3 == 0);
            
            StartCoroutine(spawners[curIndex].Generate());
        }
    }

    public LevelGadgetConfig GetNextLevelGadgetConfig()
    {
        if (gadgetCycle.Count == 0 || gadgetCycleIndex >= 12)
        {
            gadgetCycle.Clear();
            // 每种道具每一轮必须出现一次
            foreach (GadgetType g in gs)
                gadgetCycle.Add(g);
            foreach (GadgetType g in gs)
                gadgetCycle.Add(g);
            
            gadgetCycle = gadgetCycle.OrderBy(_ => Random.value).ToList();

            // for (int i = 0; i < 12 - gs.Count; i++)
            // {
            //     gadgetCycle.Add(Utility.RandomSelect(gs));
            //
            //     gadgetCycle = gadgetCycle.OrderBy(_ => Random.value).ToList();
            //     gadgetCycleIndex = 0;
            // }
        }

        float p = Random.value;
        bool hasGadget = true;
        int gadgetCount = 1;
        
        if (lastLevelConfig == null || lastLevelConfig.hasGadget)
        {
            if (p < 0.2f)
            {
                hasGadget = false;
                gadgetCount = 0;
            }
            else if (p < 0.6f)
            {
                hasGadget = true;
                gadgetCount = 2;
            }
            else
            {
                hasGadget = true;
                gadgetCount = 1;
            }
        }
        else
        {
            // 上一关没有道具
            if (p < 0.5f)
            {
                hasGadget = true;
                gadgetCount = 2;
            }
            else
            {
                hasGadget = true;
                gadgetCount = 1;
            }
        }

        GadgetType[] gadgets = new GadgetType[0];
        if (hasGadget)
        {
            // 从gadgetCycle中选 gadgetCount 个不同的
            gadgets = gadgetCycle.Skip(gadgetCycleIndex).Take(gadgetCount).ToArray();
            gadgetCycleIndex += gadgetCount;
        }
        var config = new LevelGadgetConfig
        {
            hasGadget = hasGadget,
            gadgets = gadgets
        };
        lastLevelConfig = config;
        return config;
    }
}
