using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class HexTile : IEquatable<HexTile>
{
    public TileType type;
    public int col, row;
    //public int unconnectedSides;
    public bool canAlienSpawn;
    public int distanceToNearestTile = -1;

    public HexTileObj Obj { get; private set; }
        
    public bool Exists => Obj != null;

    public static readonly float hexWidthHeightRatio = 0.5f * Mathf.Sqrt(3);

    public HexTile(int col, int row, TileType type)
    {
        this.col = col;
        this.row = row;
        this.type = type;
    }

    public void SetObj(HexTileObj obj)
    {
        Obj = obj;
    }

    public HexTileObj RemoveObj()
    {
        HexTileObj obj = Obj;
        Obj = null;

        return obj;
    }

    public void SetSideAsUnconnected(HexSide side)
    {
        //unconnectedSides = (1 << (int)side) | unconnectedSides;
    }

    public override string ToString()
    {
        return string.Format("{0}, exists = {1}", type, Exists);
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as HexTile);
    }

    public bool Equals(HexTile other)
    {
        return other != null &&
               type == other.type &&
               col == other.col &&
               row == other.row;
               //unconnectedSides == other.unconnectedSides;
    }

    public override int GetHashCode()
    {
        var hashCode = 734744931;
        hashCode = hashCode * -1521134295 + type.GetHashCode();
        hashCode = hashCode * -1521134295 + col.GetHashCode();
        hashCode = hashCode * -1521134295 + row.GetHashCode();
        //hashCode = hashCode * -1521134295 + unconnectedSides.GetHashCode();
        return hashCode;
    }

    public static bool operator ==(HexTile tile1, HexTile tile2)
    {
        return EqualityComparer<HexTile>.Default.Equals(tile1, tile2);
    }

    public static bool operator !=(HexTile tile1, HexTile tile2)
    {
        return !(tile1 == tile2);
    }
}

[Serializable]
public enum TileType
{
    VOID, // no tile
    EMPTY, // nothing in the tile
    SMALL_FOLIAGE, BIG_FOLIAGE, 
    SMALL_ROCK, BIG_ROCK,
    WATER
}

[Serializable]
public enum TileTheme
{
    GRASS, WATER, SAND // etc
}

[Serializable, Flags]
public enum HexSide
{
    TOP = 0,
    TOP_RIGHT = 1 << 1,
    BOTTOM_RIGHT = 1 << 2,
    BOTTOM = 1 << 3,
    BOTTOM_LEFT = 1 << 4,
    TOP_LEFT = 1 << 5
}