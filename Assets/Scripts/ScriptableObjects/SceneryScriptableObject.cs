using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Scenery")]
public class SceneryScriptableObject : ScriptableObject
{
    public GameObject prefab;
    public SceneryType type;
    public SizeType size;
    public Vector2 scaleRange;
}

public enum SizeType
{
    BIG, SMALL
}

public enum SceneryType
{
    PLANT, ROCK
}