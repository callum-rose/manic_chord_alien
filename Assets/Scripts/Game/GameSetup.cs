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
    [SerializeField] AlienShowManager alienShowManager;
    [SerializeField] ProceduralAlienGenerator alienGenerator;
    [SerializeField] ItemShowManager itemShowManager;
    [SerializeField] ProceduralItemGenerator itemGenerator;
    [SerializeField] SceneryPlacementManager sceneryPlacementManager;

    public override void Init(ViewPassThroughData data = null)
    {
        LogUtil.Write();

        (mapManager as IInitialisable).Init();
        (mapBoundsController as IInitialisable).Init();
        (alienShowManager as IInitialisable).Init();
        (alienGenerator as IInitialisable).Init();
        (itemShowManager as IInitialisable).Init();
        (itemGenerator as IInitialisable).Init();
        (sceneryPlacementManager as IInitialisable).Init();

        NotificationsManager.Instance.Init();
    }
}