using System.Collections.Generic;
using UnityEngine;
using Utils;

public class MapData : IJsonable {

    public float HexSize;

    public int GridWidth;
    public int GridHeight;

    public Vector2Double MinCornerOffset;

    public List<Coordinate> PerimeterCoords;

    public List<HexTile> Tiles;

    public bool CheckPropertiesValid()
    {
        if (Mathf.Abs(HexSize) < Mathf.Epsilon)
            return false;

        if (GridHeight == 0 || GridWidth == 0)
            return false;

        if (PerimeterCoords == null || PerimeterCoords.Count == 0)
            return false;

        if (Tiles == null || Tiles.Count == 0)
            return false;

        return true;
    }
}