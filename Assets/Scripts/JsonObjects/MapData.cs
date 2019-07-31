using System.Collections.Generic;
using UnityEngine;
using Utils;
using Cinemachine;

public class MapData : IJsonable {

    public float HexSize;

    public int GridWidth;
    public int GridHeight;

    public Vector2Double MinCornerOffset;

    public List<Coordinate> PerimeterCoords;

    public List<HexTile> Tiles;

    public CinemachineSmoothPath.Waypoint[] PreGameDollyTrackWaypoints;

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