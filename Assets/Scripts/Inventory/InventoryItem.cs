using UnityEngine;
using System.Collections;

[System.Serializable]
public struct InventoryItem
{
    public InventoryItemType type;
    public string name;

    public const int points = 50;

    public override bool Equals(object obj)
    {
        if (!(obj is InventoryItem))
        {
            return false;
        }

        var item = (InventoryItem)obj;
        return type == item.type;
    }
}

public enum InventoryItemType
{
    ITEM0,
    ITEM1
}