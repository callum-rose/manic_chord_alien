using UnityEngine;
using System.Collections;

public class InventoryItemObj : MonoBehaviour, IDataObject<InventoryItem>
{
    public InventoryItem DataObject { get; set; }

    public void Setup(InventoryItem dataObj)
    {
        DataObject = dataObj;
    }
}
