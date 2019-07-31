using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Utils;

public class ItemObjectManager : Singleton<ItemObjectManager>
{
    [SerializeField] Transform shadowPrefab;

    private Dictionary<InventoryItem, InventoryItemAsset> m_item2AssetDict;

    private void Awake()
    {
        InventoryItemAsset[] items = Resources.LoadAll<InventoryItemAsset>("Items");

        // remove potential duplicate race entries
        // then put into a dictionary for fast lookup
        m_item2AssetDict = items
            .GroupBy(i => i.item)
            .Select(g => g.First())
            .ToDictionary(i => i.item, i => i);
    }

    public InventoryItemAsset GetAssetForItem(InventoryItem item)
    {
        if (!m_item2AssetDict.ContainsKey(item))
        {
            LogUtil.WriteError("No asset avaiable for this item :/");
            return null;
        }

        return m_item2AssetDict[item];
    }

    public InventoryItemObj CreateItemGameObject(Item item, bool withShadow)
    {
        if (!m_item2AssetDict.ContainsKey(item.item))
        {
            LogUtil.WriteError($"No asset avaiable for this item :/ {item.name}");
            return null;
        }

        InventoryItemAsset asset = m_item2AssetDict[item.item];

        // add in info
        item.name = asset.name;
        item.image = asset.image;
        item.points = asset.points;

        // forgot to put this component on in the editor
        InventoryItemObj newItem = Instantiate(asset.prefab).AddComponent<InventoryItemObj>();
        newItem.Setup(item);

        if (withShadow)
            Instantiate(shadowPrefab, newItem.transform);

        return newItem;
    }
}
