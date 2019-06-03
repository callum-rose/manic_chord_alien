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

        // add model
        InventoryItemObj itemObj = ItemObjectManager.Instance.CreateItemGameObject(DataObject.GetItem(), false);
        itemObj.transform.SetParent(transform);
        itemObj.transform.localPosition = new Vector3(0, 20, -200);
        itemObj.transform.localRotation = Quaternion.Euler(40, 0, 0);
        itemObj.transform.localScale = Vector3.one * 45;
    }
}
