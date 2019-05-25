using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PointsEventObj : MonoBehaviour, IDataObject<PointEvent>
{
    [SerializeField] TextMeshProUGUI pointsText;
    [SerializeField] TextMeshProUGUI eventText;

    private static readonly Dictionary<PointEvent, string> m_pointsEvent2MessageDict = new Dictionary<PointEvent, string>
    {
        { PointEvent.GOT_ITEM, "For picking up an item!" },
        { PointEvent.MET_ALIEN, "For meeting an alien!" },
        { PointEvent.GAVE_ALIEN_ITEM, "For giving a present!" }
    };

    public PointEvent DataObject { get; set; }

    public void Setup(PointEvent dataObj)
    {
        DataObject = dataObj;

        pointsText.text = StatsManager.Instance.GetPointsForEvent(DataObject).ToString();
        eventText.text = m_pointsEvent2MessageDict[DataObject];
    }
}
