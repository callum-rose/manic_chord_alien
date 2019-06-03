using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
using Utils;

public class GameSetup : SceneSetup {

    [Header("IInitialisables")]
    [SerializeField] MapManager mapManager;
    [SerializeField] MapBoundsController mapBoundsController;
    [SerializeField] InventoryManager inventoryManager;
    [SerializeField] ProceduralAlienGenerator alienGenerator;
    [SerializeField] AlienShowManager alienShowManager;
    [SerializeField] ProceduralItemGenerator itemGenerator;
    [SerializeField] ItemShowManager itemShowManager;
    [SerializeField] SceneryPlacementManager sceneryPlacementManager;
    [SerializeField] GameCameraManager gameCameraManager;

    public override void Init(ViewPassThroughData data = null)
    {
        LogUtil.Write();

        (mapManager as IInitialisable).Init();
        (mapBoundsController as IInitialisable).Init();
        (alienShowManager as IInitialisable).Init();
        (alienGenerator as IInitialisable).Init();
        (itemShowManager as IInitialisable).Init();
        (itemGenerator as IInitialisable).Init();
        (inventoryManager as IInitialisable).Init();
        (sceneryPlacementManager as IInitialisable).Init();
        (gameCameraManager as IInitialisable).Init();

        NotificationsManager.Instance.Init();
    }
}