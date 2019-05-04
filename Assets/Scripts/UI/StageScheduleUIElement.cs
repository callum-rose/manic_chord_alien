using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using CustomExtensions;

public class StageScheduleUIElement : MonoBehaviour, IDataObject<StageSchedule>
{
    [SerializeField] FestEventUIElement eventUIElementPrefab;
    [SerializeField] TextMeshProUGUI labelText;
    [SerializeField] RectTransform eventsContainer;

    public StageSchedule DataObject { get; set; }

    public void Setup(StageSchedule dataObj)  
    {
        DataObject = dataObj;

        (transform as RectTransform).sizeDelta = (transform as RectTransform).sizeDelta.SetX(200 + FestEventUIElement.pixelsPerHour * 24);

        labelText.text = DataObject.StageName;

        List<FestEvent> orderedEvents = DataObject.Events.OrderBy(e => e.StartTime).ToList();
        foreach (FestEvent e in orderedEvents)
        {
            FestEventUIElement newEventUIE = Instantiate(eventUIElementPrefab, eventsContainer);
            newEventUIE.Setup(e);
        }
    }
}
