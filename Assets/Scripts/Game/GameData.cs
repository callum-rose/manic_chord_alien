using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class GameData
{
    public float alienInteractableWithinRadius = 12;

    public int generateAlienEveryXSeconds = 120;
    public int generateItemEveryXSeconds = 120;

    public int alienLifeSpan = 120;
    public int itemLifeSpan = 120;

    public float locationServicesAccuracy = 1;
    public float locationServicesUpdateDistance = 1;

    public string festivalName = "Deer Shed";

    public float compassLowPassFilter = 0.5f;
    public float compassRotationChangeThreshold = 0;

    public float locationLowPassFilter = 0.5f;
}