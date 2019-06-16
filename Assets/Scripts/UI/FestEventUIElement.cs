using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FestEventUIElement : MonoBehaviour, IDataObject<FestEvent> {

    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI locationText;
    [SerializeField] TextMeshProUGUI descriptionText;

    public static readonly float pixelsPerHour = 240;

    public FestEvent DataObject { get; set; }

    public void Setup(FestEvent dataObj)
    {
        DataObject = dataObj;

        nameText.text = DataObject.Name;
        timeText.text = string.Format(
            "{0} {1:HH:mm} - {2:HH:mm}",
            DataObject.StartTime.DayOfWeek,
            DataObject.StartTime,
            DataObject.StartTime + dataObj.Duration 
        );
        locationText.text = DataObject.Location;
        descriptionText.text = DataObject.Description;

        (transform as RectTransform).sizeDelta = new Vector3(DataObject.Duration.Hours * pixelsPerHour, 0);
    }
}
