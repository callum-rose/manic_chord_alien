using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class InventoryItemCard : MonoBehaviour, IDataObject<InventoryItem>
{
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] Image image;

    public InventoryItem DataObject { get; set; }

    public void Setup(InventoryItem dataObj)
    {
        DataObject = dataObj;

        nameText.text = DataObject.name;
        image.sprite = InventoryManager.Instance.GetSpriteForItem(DataObject);
    }
}
