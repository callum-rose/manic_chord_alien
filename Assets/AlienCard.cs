using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class AlienCard : DataObj<Alien>, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler {

    [SerializeField] Image image;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI raceText;

    public override void Setup(Alien dataObj)
    {
        base.Setup(dataObj);

        // TODO image
        nameText.text = DataObject.Name;
        raceText.text = DataObject.Race.ToString();
    }

    // ***********************
    // Methods
    // ***********************

    private void ShowAlienView()
    {
        UIManager.Instance.ShowView(
            View.ALIEN,
            new AlienPassThroughData
            {
                alien = DataObject
            }
        );
    }

    // ***********************
    // Interfaces
    // ***********************

    public void OnPointerClick(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }
}
