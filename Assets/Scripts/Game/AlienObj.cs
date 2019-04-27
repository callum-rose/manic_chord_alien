using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;
using Utils;

public class AlienObj : DataObj<Alien> {

    [SerializeField] MeshRenderer meshRenderer;

    public Vector2 Position { get; private set; }

    public override void Setup(Alien dataObj)
    {
        base.Setup(dataObj);

        float mapY;
        if (MapManager.Instance.GetHeightAt(DataObject.Position, out mapY))
        {
            Position = MapManager.Instance.GetHexPosAt(DataObject.Position);
            transform.position = Position.XY2XZ().SetY(mapY);
        }
        else
            LogUtil.WriteError("Alien spawned over a void.");

        MaterialPropertyBlock block = new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(block);
        block.SetColor("_Colour", DataObject.Colour);
        meshRenderer.SetPropertyBlock(block);
    }
}