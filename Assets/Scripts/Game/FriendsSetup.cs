using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendsSetup : SceneSetup
{
    [SerializeField] FriendsUIManager friendsUIManager;

    public override void Init(ViewPassThroughData data)
    {
        friendsUIManager.Init();
    }
}
