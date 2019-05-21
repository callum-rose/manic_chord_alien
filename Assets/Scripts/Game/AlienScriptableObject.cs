using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Alien")]
public class AlienScriptableObject : ScriptableObject
{
    public AlienObj alienPrefab;
    public Planet planet;
    public float rotationOffset;
}
