using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using CustomExtensions;
using Utils;

public class ItemShowManager : MonoBehaviour, IInitialisable {
    
    private List<Item> m_allCurrentItems = new List<Item>();

    private List<InventoryItemObj> m_existingItemObjs = new List<InventoryItemObj>();

    //private List<HexTile> m_shownTiles;

    private void OnEnable()
    {
        ProceduralItemGenerator.Instance.OnNewItem += OnNewItem;
        //MapManager.Instance.OnTilesShowingUpdate += OnNewHexTilesShown;
    }

    private void OnDisable()
    {
        ProceduralItemGenerator.Instance.OnNewItem -= OnNewItem;
        //MapManager.Instance.OnTilesShowingUpdate -= OnNewHexTilesShown;
    }

    private void OnDestroy()
    {
        if (ProceduralItemGenerator.Instance != null)
            ProceduralItemGenerator.Instance.OnNewItem -= OnNewItem;

        //if (MapManager.Instance != null)
        //    MapManager.Instance.OnTilesShowingUpdate -= OnNewHexTilesShown;
    }

    public void Init()
    {
        StopAllCoroutines();
        StartCoroutine(ManageItemsRoutine());
    }

    private IEnumerator ManageItemsRoutine()
    {
        while (true)
        {
            // filter out items that have already been collected
            m_allCurrentItems = m_allCurrentItems
                .Where(i => !InventoryManager.Instance.OwnsItemExact(i))
                .ToList();

            // check if items should be on map
            foreach (Item item in m_allCurrentItems)
            {
                HexTile itemTile = ItemPositionManager.Instance.GetProceeduralHexTileForItem(item);

                if (itemTile.Exists)
                    // tile is being shown
                    if (m_existingItemObjs.Find(io => io.DataObject.Id == item.Id) == null)
                        // alien not on map
                        ShowItem(item);
            }

            // filter destroyed ones
            m_existingItemObjs = m_existingItemObjs.Where(i => i != null).ToList();

            // check if they should not
            List<InventoryItemObj> shouldNotExistItems = new List<InventoryItemObj>();
            foreach (InventoryItemObj itemObj in m_existingItemObjs)
            {
                HexTile itemTile = ItemPositionManager.Instance.GetProceeduralHexTileForItem(itemObj.DataObject);

                if (!m_allCurrentItems.Exists(a => a == itemObj.DataObject) || !itemTile.Exists)
                    // item should not be here
                    shouldNotExistItems.Add(itemObj);
            }

            shouldNotExistItems.ForEach(HideItem);

            yield return new WaitForSeconds(1);
        }
    }

    private void ShowItem(Item item)
    {
        HexTile spawnableHexTile;

        int seedOffset = 0;
        const int loopLimit = 100;
        int loopCount = 0;
        do
        {
            spawnableHexTile = ItemPositionManager.Instance.GetProceeduralHexTileForItem(item);

            if (!spawnableHexTile.Exists)
                // tile not in view so just don't bother with this one yet
                return;

            seedOffset++;
            loopCount++;
        }
        while (spawnableHexTile.Obj.HasAlienOrItem && loopCount < loopLimit);

        if (loopCount >= loopLimit)
        {
            LogUtil.WriteError("No available hex tile was found to spawn an item");
            return;
        }

        InventoryItemObj newItemObj = ItemObjectManager.Instance.CreateItemGameObject(item, true);

        newItemObj.transform.SetParent(spawnableHexTile.Obj.AlienContainer);
        newItemObj.transform.position = Vector3.up * 2;
        newItemObj.transform.localScale = Vector3.one * 0.6f;

        m_existingItemObjs.Add(newItemObj);
    }

    private void HideItem(InventoryItemObj itemObj)
    {
        m_existingItemObjs.Remove(itemObj);

        if (!itemObj.DataObject.ShouldBeShownNow())
            // item has expired so remove from being shown again
            m_allCurrentItems.Remove(itemObj.DataObject);

        Destroy(itemObj.gameObject);
    }


    private void OnNewItem(Item item)
    {
        m_allCurrentItems.Add(item);
    }

    //private void OnNewHexTilesShown(List<HexTile> hexTiles)
    //{
    //    m_shownTiles = hexTiles;
    //}

    //private void OnDrawGizmos()
    //{
    //    foreach (Alien alien in allAliens)
    //    {
    //        Gizmos.color = alien.Colour;
    //        Gizmos.DrawSphere(alien.Position.XY2XZ(), 3);
    //    }
    //}
}
