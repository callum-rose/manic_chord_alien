using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class AlienPositionManager : Singleton<AlienPositionManager>
{
    public delegate void BroadcastAliensEvent(List<Alien> aliens);
    public event BroadcastAliensEvent OnShowAliens;

    private List<HexTile> m_spawnableTiles;
    private List<HexTile> m_tilesHoldingAlien = new List<HexTile>();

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

    public HexTile GetProceeduralHexTileForAlien(Alien alien)
    {
        if (m_spawnableTiles == null || m_spawnableTiles.Count == 0)
            return default;

        int seed = alien.GetHashCode();
        UnityEngine.Random.InitState(seed);

        int seededIndex = UnityEngine.Random.Range(0, m_spawnableTiles.Count);
        return m_spawnableTiles[seededIndex];
    }

    private void OnAllSpawnableTiles(List<HexTile> hexTileObjs)
    {
        m_spawnableTiles = hexTileObjs;
    }
}
