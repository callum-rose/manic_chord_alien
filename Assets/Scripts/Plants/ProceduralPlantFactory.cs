using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ProceduralPlantFactory : Singleton<ProceduralPlantFactory>
{
    private List<PlantScriptableObject> m_allBigPlantAssets;
    private List<PlantScriptableObject> m_allSmallPlantAssets;

    public void Awake()
    {
        var plantAssets = Resources
            .LoadAll<PlantScriptableObject>("PlantsScriptableObjects")
            .Where(p => p.prefab != null)
            .GroupBy(p => p.type);

        m_allBigPlantAssets = plantAssets
            .First(g => g.Key == PlantType.BIG)
            .ToList();

        m_allSmallPlantAssets = plantAssets
            .First(g => g.Key == PlantType.SMALL)
            .ToList();
    }

    public GameObject GetBigProceduralPlantPrefab(int seed)
    {
        Random.InitState(seed);

        int seededIndex = Random.Range(0, int.MaxValue);
        seededIndex %= m_allBigPlantAssets.Count;

        return m_allBigPlantAssets[seededIndex].prefab;
    }

    public GameObject GetSmallProceduralPlantPrefab(int seed)
    {
        Random.InitState(seed);

        int seededIndex = Random.Range(0, int.MaxValue);
        seededIndex %= m_allSmallPlantAssets.Count;

        return m_allSmallPlantAssets[seededIndex].prefab;
    }
}
