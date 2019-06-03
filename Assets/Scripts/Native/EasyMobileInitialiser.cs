using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EasyMobile;

public class EasyMobileInitialiser : MonoBehaviour, IInitialisable {

    public void Init()
    {
        if (!RuntimeManager.IsInitialized())
            RuntimeManager.Init();
    }
}
