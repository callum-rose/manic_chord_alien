using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;

public class HexTileObj : MonoBehaviour, IDataObject<HexTile>, IPoolable
{
    [SerializeField] Transform sceneryContainer;
    [SerializeField] Transform alienContainer;
    [SerializeField] Material grassMaterial, waterMaterial;

    public Transform SceneryContainer => sceneryContainer;
    public Transform AlienContainer => alienContainer;

    public bool HasAlienOrItem => alienContainer.transform.childCount > 0;

    public MeshRenderer MeshRnderer { get; private set; }

    public HexTile DataObject { get; set; }

    public void Setup(HexTile dataObj)
    {
        DataObject = dataObj;

        switch (DataObject.type)
        {
            case TileType.WATER:
                MeshRnderer.sharedMaterial = waterMaterial;
                break;

            default:
                MeshRnderer.sharedMaterial = grassMaterial;
                break;
        }
    }


    //public void AddObject(GameObject prefab)
    //{
    //    GameObject newObject = Instantiate(prefab, transform);
    //    newObject.transform.localPosition = Vector3.zero;
    //}

    //public void ClearObjects()
    //{
    //    transform.DestroyAllChildren();
    //}

    private void Awake()
    {
        MeshRnderer = GetComponent<MeshRenderer>();
    }

    void IPoolable.Init()
    {

    }

    void IPoolable.Reset()
    {
        DataObject = null;

        sceneryContainer.DestroyAllChildren();
        alienContainer.DestroyAllChildren();
    }
}
