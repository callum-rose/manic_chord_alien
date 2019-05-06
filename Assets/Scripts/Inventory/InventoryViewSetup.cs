using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryViewSetup : SceneSetup
{
    [SerializeField] InventoryCanvasManager inventoryCanvasManager;

    public override void Init(ViewPassThroughData data)
    {
        inventoryCanvasManager.Init();
    }
}
