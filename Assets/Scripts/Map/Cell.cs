using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell
{
    public List<Tile> TileOptions;
    public int Entropy => TileOptions.Count;
    public bool Collapsed { get; private set; }
    public Vector2Int GridPosition { get; set; }

    private Transform Parent;

    public Cell(List<Tile> tiles, Vector2Int position, Transform trans)
    {
        TileOptions = tiles;
        GridPosition = position;
        Collapsed = false;
        Parent = trans;
    }
    
    // 坍缩到指定块
    public void Collapse(Tile specificTile)
    {
        if (specificTile == null)
        {
            Debug.LogError($"({GridPosition.x}, {GridPosition.y}) trying to collapse to null tile!");
            return;
        }

        Collapsed = true;
        TileOptions = new List<Tile> { specificTile };
        
        // Vector3 localOffset = new Vector3(GridPosition.x, 0, GridPosition.y);
        // Vector3 worldPosition = Parent.position + localOffset;
        
        var tileObject = PoolManager.Instance.Get<Tile>(
            specificTile.key, 
            new Vector3(GridPosition.x, 0, GridPosition.y), 
            Quaternion.identity, 
            Parent);
        
        tileObject.name = $"Tile_{specificTile.name}_({GridPosition.x}, {GridPosition.y})";
    }
    
    public void LiteCollapse(Tile specificTile)
    {
        if (specificTile == null)
        {
            Debug.LogError($"({GridPosition.x}, {GridPosition.y}) trying to collapse to null tile!");
            return;
        }

        Collapsed = true;
        TileOptions = new List<Tile> { specificTile };
    }

    public void UpdateOption(List<Tile> newOptions)
    {
        TileOptions = newOptions;
        if (Entropy < 1)
        {
            Debug.LogError($"({GridPosition.x}, {GridPosition.y}) is updated to 0 entropy options!");
        }

        if (Entropy == 1)
        {
            Collapsed = true;
            var selected = TileOptions[0];
            // Vector3 localOffset = new Vector3(GridPosition.x, 0, GridPosition.y);
            // Vector3 worldPosition = Parent.position + localOffset;
            var tileObject = PoolManager.Instance.Get<Tile>(
                selected.key,
                new Vector3(GridPosition.x, 0, GridPosition.y),
                Quaternion.identity, 
                Parent);
        
            tileObject.name = $"Tile_{selected.name}_({GridPosition.x}, {GridPosition.y})";
        }
    }
}