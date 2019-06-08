using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using CustomExtensions;
using DG.Tweening;

public class SceneryPlacementManager : MonoBehaviour, IInitialisable
{
    private Vector3[] m_inHexTilePlacementPoints;

    public bool Initialised { get; set; }

    private void Awake()
    {
        m_inHexTilePlacementPoints = new Vector3[3];
        for (int i = 0; i < m_inHexTilePlacementPoints.Length; i++)
            m_inHexTilePlacementPoints[i] = new Vector3
            {
                x = Mathf.Cos((float)i / m_inHexTilePlacementPoints.Length * 2 * Mathf.PI),
                z = Mathf.Sin((float)i / m_inHexTilePlacementPoints.Length * 2 * Mathf.PI)
            } * 0.3f * 3;

        gameObject.SetActive(false);
    }

    public void Init()
    {
        gameObject.SetActive(true);

        Initialised = true;
    }

    private void OnEnable()
    {
        MapManager.Instance.OnNewHexTiles += OnNewHexTilesPlaced;
        MapManager.Instance.OnPooledHexTiles += OnHexTilesPooled;
    }

    private void OnDisable()
    {
        if (MapManager.Instance == null)
            return;

        MapManager.Instance.OnNewHexTiles -= OnNewHexTilesPlaced;
        MapManager.Instance.OnPooledHexTiles -= OnHexTilesPooled;
    }

    private void OnDestroy()
    {
        if (MapManager.Instance == null)
            return;

        MapManager.Instance.OnNewHexTiles -= OnNewHexTilesPlaced;
        MapManager.Instance.OnPooledHexTiles -= OnHexTilesPooled;
    }

    void OnNewHexTilesPlaced(List<HexTileObj> hexTileObjs)
    {
        foreach (HexTileObj h in hexTileObjs)
        {
            // place scenery
            GameObject sceneryPrefab = null;
            int seed = h.DataObject.GetHashCode();

            SizeType size = SizeType.SMALL;
            switch (h.DataObject.type)
            {
                case TileType.SMALL_FOLIAGE:
                    sceneryPrefab = ProceduralSceneryFactory.Instance.GetSmallProceduralPlantPrefab(seed);
                    size = SizeType.SMALL;
                    break;

                case TileType.BIG_FOLIAGE:
                    sceneryPrefab = ProceduralSceneryFactory.Instance.GetBigProceduralPlantPrefab(seed);
                    size = SizeType.BIG;
                    break;

                case TileType.SMALL_ROCK:
                    sceneryPrefab = ProceduralSceneryFactory.Instance.GetSmallProceduralRockPrefab(seed);
                    size = SizeType.SMALL;
                    break;

                case TileType.BIG_ROCK:
                    sceneryPrefab = ProceduralSceneryFactory.Instance.GetBigProceduralRockPrefab(seed);
                    size = SizeType.BIG;
                    break;
            }

            if (sceneryPrefab == null)
                continue;

            Vector3 pos;
            if (size == SizeType.SMALL)
            {
                // place in circle around
                Random.InitState(seed + 1);
                int posIndex = Random.Range(0, m_inHexTilePlacementPoints.Length);
                pos = m_inHexTilePlacementPoints[posIndex];
            }
            else
                // place in center
                pos = Vector3.zero;

            Random.InitState(seed + 2);
            Quaternion randRotation = Quaternion.Euler(0, Random.Range(0, 360), 0);

            Random.InitState(seed + 3);
            float randScale = Random.Range(0.8f, 1.2f);

            GameObject plantObj = Instantiate(sceneryPrefab, h.SceneryContainer);
            plantObj.transform.localPosition = pos;
            plantObj.transform.rotation = randRotation;
            plantObj.transform.localScale *= randScale;
        }
    }

    void OnHexTilesPooled(List<HexTileObj> hexTileObjs)
    {
        foreach (HexTileObj h in hexTileObjs)
        {
            h.SceneryContainer.DestroyAllChildren();
        }
    }
}
