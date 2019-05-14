using UnityEngine;
using System.Collections;
using UnityEditor;
using System;

[System.Serializable]
[CreateAssetMenu(fileName = "InventoryItem")]
public class InventoryItemAsset : ScriptableObject
{
    public InventoryItem item;
    public new string name;
    public GameObject prefab;
    public Sprite image;
    public int points = 50;

    public Item GetItem()
    {
        return new Item
        {
            item = item,
            name = name,
            image = image,
            points = points
        };
    }
}