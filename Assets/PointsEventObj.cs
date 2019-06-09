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
        { PointEvent.GOT_ITEM, "picking up an item!" },
        { PointEvent.MET_ALIEN, "Meeting an alien!" },
        { PointEvent.GAVE_ALIEN_ITEM, "Giving a present!" }
    };

    public PointEvent DataObject { get; set; }

    public void Setup(PointEvent dataObj)
    {
        DataObject = dataObj;

        pointsText.text = StatsManager.Instance.GetPointsForEvent(DataObject).ToString();
        eventText.text = m_pointsEvent2MessageDict[DataObject];
    }
}
