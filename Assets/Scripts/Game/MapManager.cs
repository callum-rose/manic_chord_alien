using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;
using Utils;
using System.Linq;

public class MapManager : Singleton<MapManager>, IInitialisable {

    [SerializeField] HexTileObj hexTilePrefab;
    [SerializeField] LayerMask mapLayerMask;
    [SerializeField] Color waterCol, grassCol, dirtCol;

    public float HexSize => m_mapData.HexSize;

    public delegate void HexTileObjEvent(List<HexTileObj> hexTileObjs);
    public event HexTileObjEvent OnNewHexTiles;
    public event HexTileObjEvent OnPooledHexTiles;

    public delegate void HexTilesEvent(List<HexTile> hexTiles);
    public event HexTilesEvent OnAllSpawnableTiles;
    public event HexTilesEvent OnTilesShowingUpdate;

    private Transform m_mapContainerTrans;

    private MapData m_mapData;

    private Pool<HexTileObj> m_hexTilePool;

    private MaterialPropertyBlock m_block;

    public void Init()
    {
        m_hexTilePool = new Pool<HexTileObj>("Hex Tile", hexTilePrefab);
        m_block = new MaterialPropertyBlock();

        m_mapContainerTrans = new GameObject("Map Container").transform;
        m_mapContainerTrans.position = Vector3.zero;

        m_mapData = FileUtil.LoadJsonFromResources<MapData>("SaveData/map_data");

        if (m_mapData == null || !m_mapData.CheckPropertiesValid())
        {
            LogUtil.WriteError("Map data invalid. " + m_mapData);
            return;
        }

        List<HexTile> spawnablesTiles = m_mapData.Tiles.Where(t => t.canAlienSpawn).ToList();
        OnAllSpawnableTiles?.Invoke(spawnablesTiles);
    }

    public Vector2 GetPosOnMapFromCoordinate(Coordinate coordinate)
    {
        Vector2 globePos = MercatorUtil.FromGlobeToXY(coordinate);
        Vector2 mapPos = globePos - m_mapData.MinCornerOffset;

        return mapPos;
    }

    public Vector2Int ConvertWorld2GridPos(Vector2 pos)
    {
        return new Vector2Int(
            Mathf.FloorToInt(pos.x / (m_mapData.HexSize * HexTile.hexWidthHeightRatio)),
            Mathf.FloorToInt(pos.y / m_mapData.HexSize)
        );
    }

    public Vector2 RoundToHex(Vector2 pos)
    {
        Vector2Int gridPos = ConvertWorld2GridPos(pos);
        return GetTilePosFromGrid(gridPos.x, gridPos.y).XZ2XY();
    }

    public void ShowTerrainInBounds(CenterIntRect rect)
    {
        List<HexTileObj> newHexTiles = new List<HexTileObj>();
        List<HexTileObj> pooledHexTiles = new List<HexTileObj>();

        List<HexTile> currentTiles = new List<HexTile>();

        int width = m_mapData.GridWidth;
        int height = m_mapData.GridHeight;
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                if (m_mapData.Tiles[width * row + col].type == TileType.VOID)
                    continue;

                if (col < rect.LowerX || col > rect.UpperX || row < rect.LowerY || row > rect.UpperY)
                {
                    if (m_mapData.Tiles[width * row + col].Exists)
                    {
                        // outside bounds
                        HexTileObj usedHexTileObj = m_mapData.Tiles[width * row + col].RemoveObj();
                        m_hexTilePool.Enpool(usedHexTileObj);

                        pooledHexTiles.Add(usedHexTileObj);
                    }
                    continue;
                }

                currentTiles.Add(m_mapData.Tiles[width * row + col]);

                if (m_mapData.Tiles[width * row + col].Exists)
                    // already placed
                    continue;

                // get new tile
                HexTileObj newTile = m_hexTilePool.Depool();
                newTile.Setup(m_mapData.Tiles[width * row + col]);

                PlaceTileAt(newTile, col, row);
                m_mapData.Tiles[width * row + col].SetObj(newTile);

                newHexTiles.Add(newTile);
            }
        }

        OnTilesShowingUpdate?.Invoke(currentTiles);

        if (newHexTiles.Count > 0)
            OnNewHexTiles?.Invoke(newHexTiles);

        if (pooledHexTiles.Count > 0)
            OnPooledHexTiles?.Invoke(pooledHexTiles);
    }

    public bool GetHeightAt(Vector2 pos, out float y)
    {
        y = 0;
        return true;

        RaycastHit hit;
        if (Physics.Raycast(new Ray(pos.XY2XZ().SetY(100), Vector3.down), out hit, 200, mapLayerMask))
        {
            y = hit.point.y;
            return true;
        }

        y = 0;
        return false;
    }

    private void PlaceTileAt(HexTileObj tile, int col, int row)
    {
        tile.name = string.Format("Tile [{0},{1}]", row, col);
        tile.transform.SetParent(m_mapContainerTrans);
        tile.transform.localScale = Vector3.one * m_mapData.HexSize;

        tile.transform.position = GetTilePosFromGrid(col, row);

        tile.MeshRnderer.GetPropertyBlock(m_block);

        Color colour = grassCol;
        m_block.SetColor("_Colour", colour);
        tile.MeshRnderer.SetPropertyBlock(m_block);
    }

    private Vector3 GetTilePosFromGrid(int col, int row)
    {
        return new Vector3
        {
            z = (row + (col & 1) / 2f) * m_mapData.HexSize,
            y = 0,
            x = col * HexTile.hexWidthHeightRatio * m_mapData.HexSize,
        }; 
    }
}
