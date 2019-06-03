using System.Collections.Generic;
using CustomExtensions;

public class ItemPositionManager : Singleton<ItemPositionManager>
{
    public delegate void BroadcastItemsEvent(List<InventoryItem> items);
    public event BroadcastItemsEvent OnShowItems;

    private List<HexTile> m_spawnableTiles;
    private List<HexTile> m_tilesHoldingItem = new List<HexTile>();

    public HexTile GetProceeduralHexTileForItem(Item item)
    {
        if (m_spawnableTiles == null || m_spawnableTiles.Count == 0)
            return default;

        int index = item.Id % m_spawnableTiles.Count;
        return m_spawnableTiles[index];
    }

    public void SetSpawnableTiles(List<HexTile> hexTileObjs)
    {
        m_spawnableTiles = hexTileObjs.Shuffle(0);
    }
}
