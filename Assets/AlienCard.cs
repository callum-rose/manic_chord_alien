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

    protected override void OnEnable()
    {
        base.OnEnable();

        OnClick += ShowAlienView;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        OnClick -= ShowAlienView;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        OnClick -= ShowAlienView;
    }

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        // TODO image
        nameText.text = DataObject.Name;
        raceText.text = DataObject.Planet.ToString();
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
                alien = DataObject,
                viewEnteredFrom = View.FRIENDS
            }
        );
    }
}
