using UnityEngine;
using System.Collections;

[System.Serializable]
[CreateAssetMenu(fileName = "InventoryItem")]
public class InventoryItemScriptableObject : ScriptableObject
{
    public InventoryItem item;
    public GameObject prefab;
    public Sprite image;
}
