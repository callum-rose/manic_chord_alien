using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienViewContainerManager : MonoBehaviour, IDataObject<Alien>
{
    public Alien DataObject { get; set; }

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        AlienObj alienObject = AlienObjectManager.Instance.CreateAlienGameObject(DataObject);
        alienObject.Setup(DataObject);

        alienObject.transform.SetParent(transform);
        alienObject.transform.localPosition = Vector3.zero;
    }
}
