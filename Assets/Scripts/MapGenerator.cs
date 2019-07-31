#if UNITY_EDITOR

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;
using System.Linq;
using CustomExtensions;
using JetBrains.Annotations;
using Cinemachine;
using Newtonsoft.Json;

public class MapGenerator : MonoBehaviour {

    public List<Coordinate> perimeterCoordinates;

    [SerializeField] bool drawGizmos;
    [SerializeField] float mapCornerRadius;
    [SerializeField] float hexSize;
    [SerializeField] CinemachineSmoothPath dollyTrack;

    private const int boundaryLayer = 10;

    public MapData CreateMapData()
    {
        //// convert coordinates to world space
        //List<Vector2> perimeterPoints = perimeterCoordinates
        //    .Select(MercatorUtil.FromGlobeToXY).ToList();
        
        //Vector2 minCorner = new Vector2
        //{
        //    x = perimeterPoints.Min(v => v.x),
        //    y = perimeterPoints.Min(v => v.y)
        //};

        //// subtract mincorner to move the map to world origin
        //perimeterPoints = perimeterPoints.Select(v => v - minCorner).ToList();

        List<Vector2Double> vecDoubles = new List<Vector2Double>();
        foreach (Coordinate coord in perimeterCoordinates)
            vecDoubles.Add(MercatorUtil.FromGlobeToXY(coord));

        double minX = vecDoubles.Min(v => v.x);
        double minY = vecDoubles.Min(v => v.y);
        Vector2Double minVec = new Vector2Double(minX, minY);

        vecDoubles = vecDoubles.Select(v => v - minVec).ToList();

        List<Vector2>  perimeterPoints = vecDoubles.Select(v => new Vector2((float)v.x, (float)v.y)).ToList();

        Transform collidersTransform = new GameObject().transform;
        collidersTransform.gameObject.layer = boundaryLayer;
        CreateBoundaryCollider(perimeterPoints, collidersTransform);

        HexTile[,] hexTiles = CreateContainedGrid(perimeterPoints);

        SetDistances(ref hexTiles);

        List<HexTile> flattenedHexTiles = new List<HexTile>();
        for (int row = 0; row < hexTiles.GetLength(1); row++)
            for (int col = 0; col < hexTiles.GetLength(0); col++)
                flattenedHexTiles.Add(hexTiles[col, row]);

        // remove
        DestroyImmediate(collidersTransform.gameObject);

        MapData mapData = new MapData
        {
            HexSize = hexSize,
            GridWidth = hexTiles.GetLength(0),
            GridHeight = hexTiles.GetLength(1),
            PerimeterCoords = perimeterCoordinates,
            MinCornerOffset = minVec,
            Tiles = flattenedHexTiles
        };

        return mapData;
    }

    public DollyWayPoint[] GetDollyPoints()
    {
        return dollyTrack.m_Waypoints.Select(w => new DollyWayPoint(w.position)).ToArray();
    }

    private void CreateBoundaryCollider(List<Vector2> perimeterPoints, Transform containerTrans)
    {
        // create boundary
        for (int v = 0; v < perimeterPoints.Count; v++)
        {
            int vNext = (v + 1) % perimeterPoints.Count;
            Vector3 point0 = perimeterPoints[v].XY2XZ();
            Vector3 point1 = perimeterPoints[vNext].XY2XZ();

            CreateEdge(point0, point1, containerTrans);
            CreateCorner(point0, containerTrans);
        }
    }

    private void CreateEdge(Vector3 point0, Vector3 point1, Transform container)
    {
        // create child edge gameobject
        GameObject edgeObj = new GameObject("Edge");
        edgeObj.transform.SetParent(container);
        edgeObj.layer = boundaryLayer;

        // find edge parameters
        Vector3 edgeCenter = (point0 + point1) / 2;
        Vector3 edgeVector = point1 - point0;
        float edgeLength = Vector3.Magnitude(edgeVector);

        // set position
        edgeObj.transform.position = edgeCenter;
        edgeObj.transform.localScale = new Vector3(edgeLength, 1, 0.35f);
        edgeObj.transform.right = edgeVector;

        // add collider for raycast testing
        edgeObj.AddComponent<BoxCollider>();
    }

    private void CreateCorner(Vector3 point, Transform container)
    {
        // create child corner gameobject
        GameObject cornerObj = new GameObject("Corner");
        cornerObj.transform.SetParent(container);
        cornerObj.layer = boundaryLayer;

        // set position
        cornerObj.transform.position = point;

        // add collider for raycast testing
        CapsuleCollider cornerCapsuleCollider = cornerObj.AddComponent<CapsuleCollider>();
        cornerCapsuleCollider.radius = 0.2f;
        cornerCapsuleCollider.height = 1.2f;
    }

    private HexTile[,] CreateContainedGrid(List<Vector2> boundaryPoints)
    {
        // get bounds
        Vector2 maxCorner = new Vector2(
            boundaryPoints.Max(p => p.x), 
            boundaryPoints.Max(p => p.y)
        );

        int mapHexHeight = Mathf.RoundToInt(maxCorner.y / hexSize);
        int mapHexWidth = Mathf.RoundToInt(maxCorner.x / (hexSize * HexTile.hexWidthHeightRatio));
        HexTile[,] hexTiles = new HexTile[mapHexWidth, mapHexHeight];

        for (int col = 0; col < mapHexWidth; col++)
        {
            for (int row = 0; row < mapHexHeight; row++)
            {
                Vector3 point = GetWorldHexPos(col, row);
                if (Contains(point))
                    hexTiles[col, row] = new HexTile(col, row, TileType.EMPTY);
                else
                    hexTiles[col, row] = new HexTile(col, row, TileType.VOID);
            }
        }

        return hexTiles;
    }

    private void SetDistances(ref HexTile[,] tiles)
    {
        for (int col = 0; col < tiles.GetLength(0); col++)
        {
            for (int row = 0; row < tiles.GetLength(1); row++)
            {
                Vector2Int startPos = new Vector2Int(col, row);
                int dist = -1;
                
                for (int d = 1; d < 1000; d++)
                {
                    if (dist > -1)
                    {
                        // search complete
                        tiles[col, row].distanceToNearestTile = dist;
                        break;
                    }

                    for (int i = 0; i < d + 1; i++)
                    {
                        Vector2Int pos1 = new Vector2Int(col - d + i, row - i);
                        if (pos1.x >= 0 && pos1.y >= 0 && pos1.x < tiles.GetLength(0) && pos1.y < tiles.GetLength(1))
                        {
                            if (tiles[pos1.x, pos1.y].type != TileType.VOID)
                            {
                                // found tile
                                dist = Mathf.RoundToInt(startPos.Distance(pos1));
                                break;
                            }
                        }

                        Vector2Int pos2 = new Vector2Int(col + d - i, row + i);
                        if (pos2.x >= 0 && pos2.y >= 0 && pos2.x < tiles.GetLength(0) && pos2.y < tiles.GetLength(1))
                        {
                            if (tiles[pos2.x, pos2.y].type != TileType.VOID)
                            {
                                // found tile
                                dist = Mathf.RoundToInt(startPos.Distance(pos2));
                                break;
                            }
                        }
                    }
                }
            }
        }
    }

    private Vector3 GetWorldHexPos(int col, int row)
    {
        Vector3 pos = new Vector3
        {
            x = (col + (float)(row & 1) / 2) * HexTile.hexWidthHeightRatio * hexSize,
            y = 0,
            z = row * hexSize
        };

        return pos;
    }

    private bool Contains(Vector3 point)
    {
        // cast up first to see if this point is insider a collider
        if (Physics.Raycast(new Ray(point, Vector3.up), 100, 1 << boundaryLayer))
            // hit something
            return true;

        // raycast in a random direction
        RaycastHit[] hits = Physics.RaycastAll(point, Random.onUnitSphere.SetY(0), 100000, 1 << boundaryLayer);

        if (hits.Any(r => r.collider.name.Contains("Corner")))
            // ray has hit a corner so try again to avoid hitting unioned walls
            return Contains(point);

        // if raycast hits an edge collider an odd number of times point is inside map
        return hits.Length % 2 == 1;
    }

    private void FindUnconnectedHexSides(HexTile[,] tileGrid)
    {

    }

    private void OnDrawGizmos()
    {
        if (drawGizmos)
        {
            //Coordinate minCoord = new Coordinate
            //{
            //    latitude = perimeterCoordinates.Min(c => c.latitude),
            //    longitude = perimeterCoordinates.Min(c => c.longitude)
            //};
            //Vector3 minCorner = MercatorUtil.FromGlobeToXY(minCoord).XY2XZ();

            //int i = 0;
            //foreach (var coord in perimeterCoordinates)
            //{
            //    Gizmos.color = Color.Lerp(Color.white, Color.black, (float)i / perimeterCoordinates.Count);
            //    Gizmos.DrawSphere(MercatorUtil.FromGlobeToXY(coord).XY2XZ() - minCorner, mapCornerRadius);
            //    i++;
            //}
        }
    }
}

#endif