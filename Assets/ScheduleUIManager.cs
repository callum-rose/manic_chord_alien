using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;
using CustomExtensions;

public class ScheduleUIManager : MonoBehaviour {

    [SerializeField] TextMeshProUGUI headerUIPrefab;
    [SerializeField] FestEventUIElement eventUIPrefab;
    [SerializeField] RectTransform eventsContainer;
    [SerializeField] Button exitButton;

    private List<FestEvent> m_scheduledEvents;

    public void Start()
    {
        eventsContainer.DestroyAllChildren();

        // TODO
        m_scheduledEvents = ScheduleManager.Instance.GetScheduledEvents();

        var orderedEvents = m_scheduledEvents
            .OrderBy(e => e.StartTime)
            .GroupBy(e => e.StartTime.DayOfYear)
            .Select(g => g.ToList())
            .ToList();

        foreach (List<FestEvent> festEvents in orderedEvents)
        {
            // events for a day

            // add new header
            TextMeshProUGUI newHeader = Instantiate(headerUIPrefab, eventsContainer);
            newHeader.text = festEvents[0].StartTime.DayOfWeek.ToString();

            foreach (FestEvent f in festEvents)
            {
                FestEventUIElement newEventElement = Instantiate(eventUIPrefab, eventsContainer);
                newEventElement.Setup(f);
            }
        }

        //exitButton.onClick.AddListener(OnExitButton);
    }

    public void OnExitButton()
    {
        ViewManager.Instance.BackView();
    }
}
