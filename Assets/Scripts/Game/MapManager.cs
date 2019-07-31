using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;
using Utils;
using System.Linq;
using DG.Tweening;

public class MapManager : Singleton<MapManager>, IInitialisable {

    [SerializeField] HexTileObj hexTilePrefab;
    [SerializeField] LayerMask mapLayerMask;

    public float HexSize => m_mapData.HexSize;

    public delegate void HexTileObjEvent(List<HexTileObj> hexTileObjs);
    public event HexTileObjEvent OnNewHexTiles;
    public event HexTileObjEvent OnPooledHexTiles;

    private Transform m_mapContainerTrans;

    private MapData m_mapData;

    private Pool<HexTileObj> m_hexTilePool;

    private MaterialPropertyBlock m_block;

    public bool Initialised { get; set; }

    public void Init()
    {
        m_hexTilePool = new Pool<HexTileObj>("Hex Tile", hexTilePrefab);
        m_block = new MaterialPropertyBlock();

        m_mapContainerTrans = new GameObject("Map Container").transform;
        m_mapContainerTrans.position = Vector3.zero;

        //if (MapDataManager.Instance.ReceivedData)
        //{
            // use existing data
            m_mapData = MapDataManager.Instance.Data;
            DeployMap();
        //}
        //else
        //{
        //    // wait for data
        //    MapDataManager.Instance.WaitForData(
        //        () =>
        //        {
        //            m_mapData = MapDataManager.Instance.Data;
        //            DeployMap();
        //        }
        //    );
        //}
    }

    private void DeployMap()
    {
        if (m_mapData == null)
        {
            LogUtil.WriteError("Map data null.");
            return;
        }

        if (!m_mapData.CheckPropertiesValid())
        {
            LogUtil.WriteError("Map data invalid.");
            return;
        }

        // get all spawnable tiles
        List<HexTile> spawnableTiles = m_mapData.Tiles.Where(t => t.canAlienSpawn && t.type != TileType.WATER).ToList();
        // split them up between the item and alien position generators so they don't get any conflicts
        List<HexTile> tilesForAliens = new List<HexTile>();
        List<HexTile> tilesForItems = new List<HexTile>();
        for (int i = 0; i < spawnableTiles.Count; i++)
        {
            if (i % 2 == 0)
                // give to aliens
                tilesForAliens.Add(spawnableTiles[i]);
            else
                // give to items
                tilesForItems.Add(spawnableTiles[i]);
        }

        AlienPositionManager.Instance?.SetSpawnableTiles(tilesForAliens);
        ItemPositionManager.Instance?.SetSpawnableTiles(tilesForItems);

        Initialised = true;
    }

    public Vector2 GetPosOnMapFromCoordinate(Coordinate coordinate)
    {
        Vector2Double vec = MercatorUtil.FromGlobeToXY(coordinate);

        double offsetX = vec.x - m_mapData.MinCornerOffset.x;
        double offsetY = vec.y - m_mapData.MinCornerOffset.y;

        Vector2 mapPos = new Vector2((float)offsetX, (float)offsetY);

        return mapPos;
    }

    public Vector2Int ConvertWorld2GridPos(Vector2 pos)
    {
        return new Vector2Int(
            Mathf.FloorToInt(pos.x / (m_mapData.HexSize * HexTile.hexWidthHeightRatio)),
            Mathf.FloorToInt(pos.y / m_mapData.HexSize)
        );
    }

    public void ShowTerrainInBounds(CenterIntRect rect)
    {
        // split this process over multiple frames
        StartCoroutine(ShowTerrainInBoundsRoutine(rect));
    }

    public int GetPlayerTileDistToNearestLand(Vector2Int pos)
    {
        int dx = 0;
        if (pos.x < 0)
        {
            dx = pos.x;
        }
        else if (pos.x >= m_mapData.GridWidth)
        {
            dx = pos.x - (m_mapData.GridWidth - 1);
        }

        int dy = 0;
        if (pos.y < 0)
        {
            dy = pos.y;
        }
        else if (pos.y >= m_mapData.GridHeight)
        {
            dy = pos.y - (m_mapData.GridHeight - 1);
        }

        if (dx != 0 || dy != 0)
        {
            // outside of range
            HexTile nearestTile = GetTileAt(pos.x - dx, pos.y - dy);
            return nearestTile.distanceToNearestTile + Mathf.Abs(dx) + Mathf.Abs(dy);
        }

        return m_mapData.Tiles[pos.y * m_mapData.GridWidth + pos.x].distanceToNearestTile;
    }

    //public TileType GetTileTypeAtHex(Vector2Int gridPos)
    //{
    //    if (gridPos.x < 0 || gridPos.y < 0)
    //    {
    //        // outside bounds
    //        return TileType.VOID;
    //    }

    //    if (gridPos.x >= m_mapData.GridWidth || gridPos.y >= m_mapData.GridHeight)
    //    {
    //        // outside bounds
    //        return TileType.VOID;
    //    }

    //    return m_mapData.Tiles[m_mapData.GridWidth * gridPos.y + gridPos.x].type;
    //}

    private IEnumerator ShowTerrainInBoundsRoutine(CenterIntRect rect)
    {
        // num loops allowed per frame
        const int perFrameLoopLimit = 5000;
        int loopsThisFrame = 0;
        int numFramesUsed = 0;

        List<HexTileObj> newHexTiles = new List<HexTileObj>();
        List<HexTileObj> removedHexTiles = new List<HexTileObj>();

        List<HexTile> currentTiles = new List<HexTile>();

        int width = m_mapData.GridWidth;
        int height = m_mapData.GridHeight;
        HexTileObj hexTileObj;
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                if (loopsThisFrame >= perFrameLoopLimit)
                {
                    // if frame limit exceeded then wait until next frame before continuing
                    // send data that has been collected already to space out messages
                    SendChangedHexTilesThenClear(ref newHexTiles, ref removedHexTiles);

                    yield return null;

                    numFramesUsed++;
                    // reset
                    loopsThisFrame = 0;
                }

                loopsThisFrame++;

                if (GetTileAt(col, row).type == TileType.VOID)
                    continue;

                if (col < rect.LowerX || col > rect.UpperX || row < rect.LowerY || row > rect.UpperY)
                {
                    if (GetTileAt(col, row).Exists)
                    {
                        // outside bounds
                        hexTileObj = GetTileAt(col, row).RemoveObj();

                        hexTileObj.DOKill();
                        //hexTileObj.transform.DOLocalMoveY(-5, 0.25f)
                        //    .SetRelative()
                        //    .OnComplete(() => 
                        m_hexTilePool.Enpool(hexTileObj);

                        removedHexTiles.Add(hexTileObj);
                    }
                    continue;
                }

                currentTiles.Add(GetTileAt(col, row));

                if (GetTileAt(col, row).Exists)
                    // already placed
                    continue;

                // get new tile
                hexTileObj = m_hexTilePool.Depool();
                hexTileObj.Setup(GetTileAt(col, row));

                PlaceTileAt(hexTileObj, col, row);
                GetTileAt(col, row).SetObj(hexTileObj);

                newHexTiles.Add(hexTileObj);
            }
        }

        //OnTilesShowingUpdate?.Invoke(currentTiles);

        SendChangedHexTilesThenClear(ref newHexTiles, ref removedHexTiles);

        //LogUtil.Write(string.Format("Used {0} frames", numFramesUsed));
    }

    private void SendChangedHexTilesThenClear(ref List<HexTileObj> newTiles, ref List<HexTileObj> removedTiles)
    {
        if (newTiles.Count > 0)
        {
            OnNewHexTiles?.Invoke(newTiles);
            newTiles.Clear();
        }

        if (removedTiles.Count > 0)
        {
            OnPooledHexTiles?.Invoke(removedTiles);
            removedTiles.Clear();
        }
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

    private HexTile GetTileAt(int col, int row)
    {
        return m_mapData.Tiles[m_mapData.GridWidth * row + col];
    }

    private void PlaceTileAt(HexTileObj tile, int col, int row)
    {
        tile.name = string.Format("Tile [{0},{1}]", row, col);
        tile.transform.SetParent(m_mapContainerTrans);

        //tile.DOKill();
        //tile.transform.localScale = Vector3.zero;
        //tile.transform.DOScale(m_mapData.HexSize, 0.25f);

        tile.transform.localScale = Vector3.one * m_mapData.HexSize;

        float y;
        switch (tile.DataObject.type)
        {
            case TileType.WATER:
                y = -0.5f;
                break;

            default:
                y = 0;
                break;
        }

        tile.transform.position = GetTilePosFromGrid(col, row).SetY(y);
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
