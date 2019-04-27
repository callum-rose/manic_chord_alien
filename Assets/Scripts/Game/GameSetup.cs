using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
using Utils;

public class GameSetup : MonoBehaviour {

    [SerializeField] MapManager mapManager;
    [SerializeField] MapBoundsController mapBoundsController;
    [SerializeField] AlienMapManager alienMapManager;

    public void Init()
    {
        LogUtil.Write();

        mapManager.Init();
        mapBoundsController.Init();
        alienMapManager.Init();
    }
}