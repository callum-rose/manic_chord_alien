using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Utils;

public class InventoryManager : Singleton<InventoryManager>, IInitialisable
{
    public delegate void InventoryEvent(Item item);
    public static event InventoryEvent OnGotItem;

    public bool Initialised { get; set; }

    public int TotalItemsCollected { get; private set; }

    private const string m_itemsCollectsPrefKey = "Total Items Collected";

    private List<Item> m_ownedItems;

    public void Init()
    {
        Load();

        Initialised = true;
    }

    private void Awake()
    {
        InventoryItemObj.OnPlayerInteract += OnCollectItem;

        TotalItemsCollected = PlayerPrefs.GetInt(m_itemsCollectsPrefKey, 0);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        InventoryItemObj.OnPlayerInteract -= OnCollectItem;
    }

    public int GetItemCount()
    {
        return m_ownedItems.Count;
    }

    public List<Item> GetAllOwnedItems()
    {
        return new List<Item>(m_ownedItems);
    }

    public bool OwnsItemNonExact(InventoryItem item)
    {
        return m_ownedItems.Exists(i => i.item == item);
    }

    public bool OwnsItemExact(Item item)
    {
        return m_ownedItems.Exists(i => i == item);
    }

    public void AddItem(Item item)
    {
        m_ownedItems.Add(item);

        Save();
    }

    public bool RemoveItem(Item item)
    {
        Item firstItemInList = m_ownedItems.FirstOrDefault(i => i.item == item.item);

        if (firstItemInList == default)
            return false;

        m_ownedItems.Remove(firstItemInList);

        Save();

        return true;
    }

    private void OnCollectItem(InventoryItemObj itemObj)
    {
        AddItem(itemObj.DataObject);

        LogUtil.Write("Got item " + itemObj.DataObject.item);

        if (TotalItemsCollected == 0)
        {
            // first item
            MessageManager.Instance.Show(
                "Cool! You collected your first item. An alien you've met might like as a present!", 
                "Exciting!"
            );
        }

        TotalItemsCollected++;
        PlayerPrefs.SetInt(m_itemsCollectsPrefKey, TotalItemsCollected);

        OnGotItem?.Invoke(itemObj.DataObject);
    }

    private void Save()
    {
        if (m_ownedItems == null)
            return;

        Inventory inventory = new Inventory(m_ownedItems.Select(i => i.Id).ToList());

        FileUtil.SaveAsJsonToPersistantData("inventory", inventory);
    }

    private void Load()
    {
        Inventory inventory = FileUtil.LoadFromPersistantData<Inventory>("inventory");

        if (inventory.items == null || inventory.items.Count == 0)
        {
            m_ownedItems = new List<Item>();
            return;
        }

        m_ownedItems = inventory.items.Select(i => ProceduralItemGenerator.Instance.GenerateFromId(i)).ToList();
;    }

    public struct Inventory
    {
        public List<int> items;

        public Inventory(List<int> itemIds)
        {
            this.items = itemIds;
        }
    }
}