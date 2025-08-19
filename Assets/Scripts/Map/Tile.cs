using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Unity.VisualScripting;

public class Tile : PoolObject
{
    [SerializeField]
    private Tile[] upNeighbours;
    [SerializeField]
    private Tile[] rightNeighbours;
    [SerializeField]
    private Tile[] downNeighbours;
    [SerializeField]
    private Tile[] leftNeighbours;

    public Tile[] GetByDirection(Direction dir)
    {
        return dir switch
        {
            Direction.Up => upNeighbours,
            Direction.Right => rightNeighbours,
            Direction.Down => downNeighbours,
            Direction.Left => leftNeighbours,
            _ => Array.Empty<Tile>()
        };
    }
}
