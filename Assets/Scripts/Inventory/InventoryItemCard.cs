using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class InventoryItemCard : MonoBehaviour, IDataObject<InventoryItemAsset>
{
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] Image image;

    public InventoryItemAsset DataObject { get; set; }

    public void Setup(InventoryItemAsset dataObj)
    {
        DataObject = dataObj;

        nameText.text = DataObject.name;
        //image.sprite = DataObject.image;
    }
}
