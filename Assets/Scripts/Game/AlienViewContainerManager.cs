using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienViewContainerManager : MonoBehaviour, IDataObject<Alien>
{
    public Alien DataObject { get; set; }

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        AlienObj alienObject = AlienObjectManager.Instance.CreateAlienGameObject(DataObject, true);

        alienObject.transform.SetParent(transform);
        alienObject.transform.localPosition = Vector3.zero;
    }

    public void ShowItem()
    {
        InventoryItemAsset asset = ItemObjectManager.Instance.GetAssetForItem(DataObject.FavouriteItem);
        InventoryItemObj itemObj = ItemObjectManager.Instance.CreateItemGameObject(asset.GetItem(), false);

        itemObj.transform.SetParent(transform);
        itemObj.transform.localPosition = Vector3.up * 5;
        itemObj.transform.localScale = Vector3.one * 0.5f;
    }
}
