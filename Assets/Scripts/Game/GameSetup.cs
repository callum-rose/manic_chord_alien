using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
using Utils;

public class GameSetup : SceneSetup {

    [SerializeField] MapManager mapManager;
    [SerializeField] MapBoundsController mapBoundsController;
    [SerializeField] AlienMapManager alienMapManager;
    [SerializeField] SceneryPlacementManager sceneryPlacementManager;

    public override void Init(ViewPassThroughData data = null)
    {
        LogUtil.Write();

        mapManager.Init();
        mapBoundsController.Init();
        alienMapManager.Init();
        sceneryPlacementManager.Init();

        NotificationsManager.Instance.Init();
    }
}