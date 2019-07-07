using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class AlienCard : MyButton, IDataObject<Alien> {

    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI planetText;
    [SerializeField] TextMeshProUGUI itemText;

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
        itemText.text = PlanetHelper.GetNameForPlanet(DataObject.Planet);
        itemText.text = ItemObjectManager.Instance.GetAssetForItem(DataObject.FavouriteItem).name;

        // make model
        AlienObj newAlienObj = AlienObjectManager.Instance.CreateAlienGameObject(DataObject, false);
        newAlienObj.transform.SetParent(transform);
        newAlienObj.transform.localPosition = new Vector3(0, 30, -50);
        newAlienObj.transform.localRotation = Quaternion.Euler(0, 90, 0);
        newAlienObj.transform.localScale = Vector3.one * 60;
    }

    public void SetFavouriteItemState(bool doesHave)
    {
        itemText.fontStyle = doesHave ? FontStyles.Strikethrough : FontStyles.Normal;
    }

    // ***********************
    // Methods
    // ***********************

    private void ShowAlienView()
    {
        OnCardPress?.Invoke(DataObject);
    }
}
