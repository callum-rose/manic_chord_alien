using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ItemPositionManager : Singleton<ItemPositionManager>
{
    public delegate void BroadcastItemsEvent(List<InventoryItem> items);
    public event BroadcastItemsEvent OnShowItems;

    private List<HexTile> m_spawnableTiles;
    private List<HexTile> m_tilesHoldingItem = new List<HexTile>();

    private void OnEnable()
    {
        MapManager.Instance.OnAllSpawnableTiles += OnAllSpawnableTiles;
    }

    private void OnDisable()
    {
        MapManager.Instance.OnAllSpawnableTiles -= OnAllSpawnableTiles;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (MapManager.Instance != null)
            MapManager.Instance.OnAllSpawnableTiles -= OnAllSpawnableTiles;
    }

    public HexTile GetProceeduralHexTileForItem(Item item)
    {
        if (m_spawnableTiles == null || m_spawnableTiles.Count == 0)
            return default;

        int seed = item.GetHashCode();
        UnityEngine.Random.InitState(seed);

        int seededIndex = UnityEngine.Random.Range(0, m_spawnableTiles.Count);
        return m_spawnableTiles[seededIndex];
    }

    private void OnAllSpawnableTiles(List<HexTile> hexTileObjs)
    {
        m_spawnableTiles = hexTileObjs;
    }
}
