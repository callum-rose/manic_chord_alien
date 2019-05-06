using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;
using System.Linq;
using CustomExtensions;
using JetBrains.Annotations;

public class MapGenerator : MonoBehaviour {

    public List<Coordinate> perimeterCoordinates;

    [SerializeField] bool drawGizmos;
    [SerializeField] float mapCornerRadius;
    [SerializeField] float hexSize;

    private const int boundaryLayer = 10;

    public MapData CreateMapData()
    {
        Vector2 minCorner;
        List<Vector2> perimeterPoints = ConvertBoundaryCoords2World(out minCorner);

        Transform collidersTransform = new GameObject().transform;
        collidersTransform.gameObject.layer = boundaryLayer;
        CreateBoundaryCollider(perimeterPoints, collidersTransform);

        HexTile[,] hexTiles = CreateContainedGrid(perimeterPoints);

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
            MinCornerOffset = minCorner,
            Tiles = flattenedHexTiles
        };

        return mapData;
    }

    private List<Vector2> ConvertBoundaryCoords2World(out Vector2 offset)
    {
        // convert coordinate to world points
        var tempPoints = perimeterCoordinates.Select(MercatorUtil.FromGlobeToXY);

        Vector2 minCorner = new Vector2
        {
            x = tempPoints.Min(v => v.x),
            y = tempPoints.Min(v => v.y)
        };

        offset = minCorner;

        return tempPoints.Select(v => v - minCorner).ToList();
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
                    hexTiles[col, row] = new HexTile(TileType.GRASS);
                else
                    hexTiles[col, row] = new HexTile(TileType.VOID);
            }
        }

        return hexTiles;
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
            Coordinate minCoord = new Coordinate
            {
                latitude = perimeterCoordinates.Min(c => c.latitude),
                longitude = perimeterCoordinates.Min(c => c.longitude),
                altitude = 0
            };
            Vector3 minCorner = MercatorUtil.FromGlobeToXY(minCoord).XY2XZ();

            int i = 0;
            foreach (var coord in perimeterCoordinates)
            {
                Gizmos.color = Color.Lerp(Color.white, Color.black, (float)i / perimeterCoordinates.Count);
                Gizmos.DrawSphere(MercatorUtil.FromGlobeToXY(coord).XY2XZ() - minCorner, mapCornerRadius);
                i++;
            }
        }
    }
}
