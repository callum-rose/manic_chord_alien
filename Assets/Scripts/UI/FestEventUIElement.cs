using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FestEventUIElement : DataObj<FestEvent> {

    [SerializeField] TextMeshProUGUI labelText;

    public static readonly float pixelsPerHour = 240;

    public override void Setup(FestEvent dataObj)
    {
        base.Setup(dataObj);

        labelText.text = DataObject.Name;

        (transform as RectTransform).sizeDelta = new Vector3(DataObject.Duration.Hours * pixelsPerHour, 0);
    }
}
