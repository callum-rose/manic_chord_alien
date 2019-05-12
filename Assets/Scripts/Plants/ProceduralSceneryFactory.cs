using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ProceduralSceneryFactory : Singleton<ProceduralSceneryFactory>
{
    private GameObject[] m_allBigPlantPrefabs;
    private GameObject[] m_allSmallPlantPrefabs;

    private GameObject[] m_allBigRockPrefabs;
    private GameObject[] m_allSmallRockPrefabs;

    public void Awake()
    {
        m_allSmallRockPrefabs = Resources.LoadAll<GameObject>("Prefabs/Game/World/Scenery/SmallRocks");
        m_allBigRockPrefabs = Resources.LoadAll<GameObject>("Prefabs/Game/World/Scenery/BigRocks");

        m_allSmallPlantPrefabs = Resources.LoadAll<GameObject>("Prefabs/Game/World/Scenery/SmallPlants");
        m_allBigPlantPrefabs = Resources.LoadAll<GameObject>("Prefabs/Game/World/Scenery/SmallPlants");
    }

    public GameObject GetBigProceduralPlantPrefab(int seed)
    {
        Random.InitState(seed);

        int seededIndex = Random.Range(0, int.MaxValue);
        seededIndex %= m_allBigPlantPrefabs.Length;

        return m_allBigPlantPrefabs[seededIndex];
    }

    public GameObject GetSmallProceduralPlantPrefab(int seed)
    {
        Random.InitState(seed);

        int seededIndex = Random.Range(0, int.MaxValue);
        seededIndex %= m_allSmallPlantPrefabs.Length;

        return m_allSmallPlantPrefabs[seededIndex];
    }

    public GameObject GetBigProceduralRockPrefab(int seed)
    {
        Random.InitState(seed);

        int seededIndex = Random.Range(0, int.MaxValue);
        seededIndex %= m_allBigRockPrefabs.Length;

        return m_allBigRockPrefabs[seededIndex];
    }

    public GameObject GetSmallProceduralRockPrefab(int seed)
    {
        Random.InitState(seed);

        int seededIndex = Random.Range(0, int.MaxValue);
        seededIndex %= m_allSmallRockPrefabs.Length;

        return m_allSmallRockPrefabs[seededIndex];
    }
}
