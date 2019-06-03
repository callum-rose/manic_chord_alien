using System.Collections.Generic;
using CustomExtensions;

public class AlienPositionManager : Singleton<AlienPositionManager>
{
    public delegate void BroadcastAliensEvent(List<Alien> aliens);
    public event BroadcastAliensEvent OnShowAliens;

    private List<HexTile> m_spawnableTiles;
    private List<HexTile> m_tilesHoldingAlien = new List<HexTile>();

    public HexTile GetProceeduralHexTileForAlien(Alien alien)
    {
        if (m_spawnableTiles == null || m_spawnableTiles.Count == 0)
            return default;

        int index = alien.Id % m_spawnableTiles.Count;
        return m_spawnableTiles[index];
    }

    public void SetSpawnableTiles(List<HexTile> hexTileObjs)
    {
        m_spawnableTiles = hexTileObjs.Shuffle(1);
    }
}
