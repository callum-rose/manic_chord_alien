using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HexTileObj : DataObj<HexTile>, IPoolable
{
    public MeshRenderer MeshRnderer { get; private set; }

    private void Awake()
    {
        MeshRnderer = GetComponent<MeshRenderer>();
    }

    void IPoolable.Init()
    {

    }

    void IPoolable.Reset()
    {

    }
}
