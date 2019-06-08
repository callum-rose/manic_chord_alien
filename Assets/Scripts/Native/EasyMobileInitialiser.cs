using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EasyMobile;

public class EasyMobileInitialiser : MonoBehaviour, IInitialisable {

    public bool Initialised { get; set; }

    public void Init()
    {
        if (!RuntimeManager.IsInitialized())
            RuntimeManager.Init();

        Initialised = true;
    }
}
