using System.Collections.Generic;
using UnityEngine;
using Utils;
using Cinemachine;

[System.Serializable]
public class MapData {

    public float HexSize;

    public int GridWidth;
    public int GridHeight;

    public Vector2Double MinCornerOffset;

    public List<Coordinate> PerimeterCoords;

    public List<HexTile> Tiles;

    public DollyWayPoint[] PreGameDollyTrackWaypoints;

    public bool CheckPropertiesValid()
    {
        if (Mathf.Abs(HexSize) < Mathf.Epsilon)
        {
            LogUtil.WriteError("Hex size too small");
            return false;
        }

        if (GridHeight == 0 || GridWidth == 0)
        {
            LogUtil.WriteError("Height or width is 0");
            return false;
        }

        if (PerimeterCoords == null || PerimeterCoords.Count == 0)
        {
            LogUtil.WriteError("perimeter coords are null or 0");
            return false;
        }

        if (Tiles == null || Tiles.Count == 0)
        {
            LogUtil.WriteError("Tiles are null or zero");
            return false;
        }

        return true;
    }
}

public struct DollyWayPoint
{
    public float x, y, z;

    public DollyWayPoint(Vector3 v)
    {
        x = v.x;
        y = v.y;
        z = v.z;
    }
}