using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Utils;

public class InventoryManager : Singleton<InventoryManager>
{
    private List<InventoryItem> m_items;

    private InventoryItemScriptableObject[] m_allItemAssets;

    private void Awake()
    {
        m_allItemAssets = Resources.LoadAll<InventoryItemScriptableObject>("InventoryItemScriptableObjects");
        
        Load();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            AddItem(
                new InventoryItem
                {
                    name = "Banana",
                    type = InventoryItemType.ITEM0
                }
            );
        }
    }

    public int GetItemCount()
    {
        return m_items.Count;
    }

    public List<InventoryItem> GetAllItems()
    {
        return new List<InventoryItem>(m_items);
    }

    public void AddItem(InventoryItem item)
    {
        m_items.Add(item);

        Save();
    }

    public bool RemoveItem(InventoryItem item)
    {
        bool success = m_items.Remove(item);

        Save();

        return success;
    }

    public GameObject GetPrefabForItem(InventoryItem item)
    {
        InventoryItemScriptableObject o = m_allItemAssets.FirstOrDefault(i => i.item.type == item.type);

        if (o == default)
        {
            LogUtil.WriteError("There is no asset for item of type " + item.type);
            return null;
        }

        return o.prefab;
    }

    public Sprite GetSpriteForItem(InventoryItem item)
    {
        InventoryItemScriptableObject o = m_allItemAssets.FirstOrDefault(i => i.item.type == item.type);

        if (o == default)
        {
            LogUtil.WriteError("There is no asset for item of type " + item.type);
            return null;
        }

        return o.image;
    }

    private void Save()
    {
        FileUtil.SaveAsJsonToPersistantData("Inventory", m_items);
    }

    private void Load()
    {
        m_items = FileUtil.LoadJsonFromResources<List<InventoryItem>>("Inventory");

        if (m_items == null)
            m_items = new List<InventoryItem>();
    }
}