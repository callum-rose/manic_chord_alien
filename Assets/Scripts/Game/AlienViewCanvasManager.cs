using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AlienViewCanvasManager : MonoBehaviour, IDataObject<Alien>
{
    [SerializeField] NavBarManager navBarManager;

    public Alien DataObject { get; set; }

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        navBarManager.SetTitle(DataObject.Name);
    }
}
