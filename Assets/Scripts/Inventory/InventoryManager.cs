using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Utils;

public class InventoryManager : Singleton<InventoryManager>
{
    private List<InventoryItem> m_ownedItems;

    private void Awake()
    {
        Load();
    }

    private void OnEnable()
    {
        InventoryItemObj.OnPlayerInteract += OnNearItem;
    }

    private void OnDisable()
    {
        InventoryItemObj.OnPlayerInteract -= OnNearItem;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        InventoryItemObj.OnPlayerInteract -= OnNearItem;
    }

    public int GetItemCount()
    {
        return m_ownedItems.Count;
    }

    public List<InventoryItem> GetAllOwnedItems()
    {
        return new List<InventoryItem>(m_ownedItems);
    }

    public bool OwnsItem(InventoryItem item)
    {
        return m_ownedItems.Exists(i => i == item);
    }

    public void AddItem(InventoryItem item)
    {
        m_ownedItems.Add(item);

        Save();
    }

    public bool RemoveItem(InventoryItem item)
    {
        bool success = m_ownedItems.Remove(item);

        Save();

        return success;
    }

    private void OnNearItem(InventoryItemObj itemObj)
    {
        AddItem(itemObj.DataObject.item);

        LogUtil.Write("Got item " + itemObj.DataObject.item);

        ViewManager.Instance.ShowView(View.INVENTORY);
    }

    private void Save()
    {
        if (m_ownedItems == null)
            return;

        Inventory inventory = new Inventory(m_ownedItems);

        FileUtil.SaveAsJsonToPersistantData("inventory", inventory);
    }

    private void Load()
    {
        m_ownedItems = FileUtil.LoadFromPersistantData<Inventory>("inventory").items;

        if (m_ownedItems == null)
            m_ownedItems = new List<InventoryItem>();
    }

    public struct Inventory
    {
        public List<InventoryItem> items;

        public Inventory(List<InventoryItem> items)
        {
            this.items = items;
        }
    }
}