using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;
using TMPro;

public class InventoryCanvasManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI noItemsText;
    [SerializeField] RectTransform scrollViewTrans;
    [SerializeField] RectTransform itemsContainer;
    [SerializeField] InventoryItemCard itemCardPrefab;

    public void Init()
    {
        itemsContainer.DestroyAllChildren();

        if (InventoryManager.Instance.GetItemCount() == 0)
        {
            noItemsText.gameObject.SetActive(true);
            scrollViewTrans.gameObject.SetActive(false);
            return;
        }

        List<InventoryItem> items = InventoryManager.Instance.GetAllOwnedItems();
        
        foreach (InventoryItem i in items)
        {
            InventoryItemCard newCard = Instantiate(itemCardPrefab, itemsContainer);
            InventoryItemAsset asset = ItemObjectManager.Instance.GetAssetForItem(i);
            newCard.Setup(asset);
        }
    }
}
