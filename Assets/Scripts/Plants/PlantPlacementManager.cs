using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlantPlacementManager : MonoBehaviour
{
    private void OnEnable()
    {
        MapManager.Instance.OnNewHexTiles += OnNewHexTilesPlaced;
    }

    private void OnDisable()
    {
        MapManager.Instance.OnNewHexTiles -= OnNewHexTilesPlaced;
    }

    private void OnDestroy()
    {
        MapManager?.Instance.OnNewHexTiles -= OnNewHexTilesPlaced;
    }

    void OnNewHexTilesPlaced(List<HexTileObj> hexTileObjs)
    {
        foreach (HexTileObj h in hexTileObjs)
        {
            // make sure the hex is cleared
            h.ClearObjects();

            // place plants
            GameObject plantPrefab = null;
            int seed = h.DataObject.GetHashCode();
            switch (h.DataObject.type)
            {
                case TileType.SMALL_FOLIAGE:
                    plantPrefab = ProceduralPlantFactory.Instance.GetSmallProceduralPlantPrefab(seed);
                    break;

                case TileType.BIG_FOLIAGE:
                    plantPrefab = ProceduralPlantFactory.Instance.GetBigProceduralPlantPrefab(seed);
                    break;

                // TODO temp
                default:
                    plantPrefab = ProceduralPlantFactory.Instance.GetBigProceduralPlantPrefab(seed);
                    break;
            }

            if (plantPrefab == null)
                continue;

            h.AddObject(plantPrefab);
        }
    }
}
