using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Plant")]
public class PlantScriptableObject : ScriptableObject
{
    public GameObject prefab;
    public float scaleFactorLower, scaleFactorUpper;
    public PlantType type;
}

public enum PlantType
{
    BIG, SMALL
}