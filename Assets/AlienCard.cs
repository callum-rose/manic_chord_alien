using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class AlienCard : MyButton, IDataObject<Alien> {

    [SerializeField] Image image;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI raceText;

    public Alien DataObject { get; set; }

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        // TODO image
        nameText.text = DataObject.Name;
        raceText.text = DataObject.Race.ToString();
    }

    // ***********************
    // Methods
    // ***********************

    private void ShowAlienView()
    {
        ViewManager.Instance.ShowView(
            View.ALIEN,
            new AlienPassThroughData
            {
                alien = DataObject
            }
        );
    }
}
