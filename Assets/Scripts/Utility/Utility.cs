using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Direction
{   
    None = -1,
    Up = 0,
    Right = 1,
    Down = 2,
    Left = 3
}

public static class Utility
{
    public static Vector2Int GetOffset(Direction dir)
    {
        switch (dir)
        {
            case Direction.Up: return new Vector2Int(0, 1);
            case Direction.Down: return new Vector2Int(0, -1);
            case Direction.Left: return new Vector2Int(-1, 0);
            case Direction.Right: return new Vector2Int(1, 0);
            case Direction.None: return new Vector2Int(0, 0);
            default: return Vector2Int.zero;
        }
    }

    public static Direction[] GetAllDirections()
    {
        return new[] { Direction.Up, Direction.Right, Direction.Down, Direction.Left };
    }

    public static bool IsStraight(List<Direction> dirs)
    {
        if (dirs.Count != 2) return false;

        return (dirs.Contains(Direction.Up) && dirs.Contains(Direction.Down)) ||
               (dirs.Contains(Direction.Left) && dirs.Contains(Direction.Right));
    }

    public static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    public static T RandomSelect<T>(List<T> list)
    {
        var idx = Random.Range(0, list.Count);
        return list[idx];
    }
    
    // 泊松采样
    public static int SamplePoisson(float lambda)
    {
        float L = Mathf.Exp(-lambda);
        int k = 0;
        float p = 1f;
        do
        {
            k++;
            p *= Random.value;
        } while (p > L);

        return k - 1;
    }
}

public static class AbilityColors
{
    public const string Normal = "#0058FF";
    public const string PowerPellet = "#FFFFFF"; // 金色
    public const string Laser = "#FF540B"; // 红色
    public const string Beam = "#3BFF00"; // 青色
    public const string Fire = "#FF0B00"; // 橙色
    public const string Giant = "#F4FF00"; // 绿色
    public const string Child = "#BFAA17"; // 紫色
    public const string Electric = "#94E6FF"; // 黄色
    public const string Bomb = "#EA0106"; // 灰色
    public const string Tornado = "#DD21FF"; // 蓝色
}