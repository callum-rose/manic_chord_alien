using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class HexTile 
{
    [SerializeField] public TileType Type;
    [SerializeField] int UnconnectedSides;

    public HexTileObj Obj { get; private set; }
        
    public bool Exists => Obj != null;

    public static readonly float hexWidthHeightRatio = 0.5f * Mathf.Sqrt(3);

    public HexTile(TileType type)
    {
        Type = type;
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
        UnconnectedSides = (1 << (int)side) | UnconnectedSides;
    }

    public override string ToString()
    {
        return string.Format("{0}, exists = {1}", Type, Exists);
    }
}

public enum TileType
{
    VOID, WATER, GRASS, DIRT
}

public enum HexSide
{
    TOP, TOP_RIGHT, BOTTOM_RIGHT, BOTTOM, BOTTOM_LEFT, TOP_LEFT
}