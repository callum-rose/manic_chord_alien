using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class AlienCard : MyButton, IDataObject<Alien> {

    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI raceText;

    public delegate void AlienCardEvent(Alien alien);
    public static event AlienCardEvent OnCardPress;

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

        nameText.text = DataObject.Name;
        raceText.text = DataObject.Planet.ToString();

        // make model
        AlienObj newAlienObj = AlienObjectManager.Instance.CreateAlienGameObject(DataObject);
        newAlienObj.transform.SetParent(transform);
        newAlienObj.transform.localPosition = Vector3.back * 50;
        newAlienObj.transform.localRotation = Quaternion.Euler(0, 90, 0);
        newAlienObj.transform.localScale = Vector3.one * 50;
    }

    // ***********************
    // Methods
    // ***********************

    private void ShowAlienView()
    {
        OnCardPress?.Invoke(DataObject);
    }
}
