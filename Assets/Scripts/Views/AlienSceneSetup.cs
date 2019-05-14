using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienSceneSetup : SceneSetup
{
    [SerializeField] AlienViewContainerManager viewContainerManager;
    [SerializeField] AlienViewCanvasManager canvasManager;

    public override void Init(ViewPassThroughData data)
    {
        AlienPassThroughData alienData = data as AlienPassThroughData;

        viewContainerManager.Setup(alienData.alien);
        canvasManager.Setup(alienData.alien);
    }
}
