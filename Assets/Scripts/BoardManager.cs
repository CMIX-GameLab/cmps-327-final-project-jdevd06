// this script contains the board positions

using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class BoardManager : MonoBehaviour
{
    public Dictionary<HexTile, Unit> tileOccupancy = new Dictionary<HexTile, Unit>();
    public List<HexTile> tileMap;

    public void InitializeOccupancyMap()
    {
        tileOccupancy.Clear();
        foreach (HexTile tile in tileMap) tileOccupancy.Add(tile, null);
    }

    public void RegisterUnit(Unit unit, HexTile tile)
    {
        HexTile existing = GetCurrentTile(unit);
        if (existing != null)
        {
            tileOccupancy[existing] = null;
        }
        if (tile != null)
        {
            tileOccupancy[tile] = unit;
        }
    }

    public void UpdateUnitPosition(Unit unit, HexTile fromTile, HexTile toTile)
    {
        if (tileOccupancy.ContainsKey(fromTile) && tileOccupancy[fromTile] == unit && tileOccupancy.ContainsKey(toTile))
        {
            RegisterUnit(unit, toTile);
            tileOccupancy[fromTile] = null;
        }
    }

    public bool IsTileOccupied(HexTile tile)
    {
        if (tileOccupancy.ContainsKey(tile))        // ensure that tile exists in occupancymap before checking
        {
            return tileOccupancy[tile] != null;     // if tile has a unit, it is occupied
        }
        return false;
    }

    public HexTile GetCurrentTile(Unit unit)
    {
        foreach (KeyValuePair<HexTile,Unit> pair in tileOccupancy)
        {
            // only one instance of a unit should exist at a time
            if (pair.Value != null && pair.Value.Equals(unit)) return pair.Key;
        }
        return null;
    }

    public Unit GetOccupyingUnit(HexTile tile)
    {
        if (IsTileOccupied(tile))
        {
            return tileOccupancy[tile];     
        }
        return null;
    }

    public int TileDistance(HexTile fromTile, HexTile toTile)
    {
        if (fromTile == null || toTile == null) return -1;
        if (fromTile == toTile) return 0;

        HashSet<HexTile> visited = new HashSet<HexTile>();
        Queue<(HexTile tile, int dist)> queue = new Queue<(HexTile tile, int dist)>();

        visited.Add(fromTile);
        queue.Enqueue((fromTile, 0));

        while (queue.Count > 0)
        {
            var (current, dist) = queue.Dequeue();
            
            foreach (HexTile adjacent in current.adjacentTiles)
            {
                if (adjacent == toTile) return dist + 1;
                if (!visited.Contains(adjacent))
                {
                    visited.Add(adjacent);
                    queue.Enqueue((adjacent, dist + 1));
                }
            }
        }

        return -1;
    }

    // uses Breadth-First Search to obtain a List of all tiles in a relevant range. can be used in movement and attacks
    public List<HexTile> GetTilesInRange(HexTile start, int range, bool movement)
    {
        List<HexTile> tiles = new List<HexTile>();
        if (start == null || range < 0) return tiles;   // return empty list if invalid conditions

        HashSet<HexTile> visited = new HashSet<HexTile>();
        Queue<(HexTile tile, int distance)> travel = new Queue<(HexTile, int)>();

        visited.Add(start);
        travel.Enqueue((start, 0));

        while (travel.Count > 0)
        {
            var current = travel.Dequeue();
            if (!IsTileOccupied(current.tile) || !movement)tiles.Add(current.tile);

            if (current.distance >= range) continue;    // stop if range is reached

            foreach (HexTile adjacent in current.tile.adjacentTiles)
            {
                if (!visited.Contains(adjacent))
                {
                    visited.Add(adjacent);
                    travel.Enqueue((adjacent, current.distance + 1));
                }
            }
        }

        return tiles;
    }
}
