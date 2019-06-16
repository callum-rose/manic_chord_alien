using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using Utils;

public class ScheduleManager : Singleton<ScheduleManager> {

    private List<FestEvent> m_festEvents;

    private List<FestEvent> m_eventsToUpdate = new List<FestEvent>();

    private const string m_savedEventsFile = "events";

    public void Start()
    {
        m_festEvents = FileUtil.LoadFromPersistantData<StoredEventData>(m_savedEventsFile).events;

        LoadScheduleFromServer();
    }

    public List<FestEvent> GetScheduledEvents()
    {
        // return new list so original cant be editted outside this class
        return new List<FestEvent>(m_festEvents);
    }

    public void UploadEvents()
    {
        EventDataServerClient.Instance.UploadEventsToServer(
            new StoredEventData { events = m_festEvents }, 
            success =>
            {
                if (success)
                    MessageManager.Instance.Show("Events successfully uploaded", "Tidy");
                else
                    MessageManager.Instance.Show("Event upload failed. Try again later and / or send the dev the logs from settings", "Can do");
            }
        );
    }

    public void QueueEditEvent(FestEvent e)
    {
        m_eventsToUpdate.Add(e);
    }

    private void ReplaceEdittedEvents()
    {
        if (m_eventsToUpdate.Count == 0)
            return;

        foreach (FestEvent e in m_eventsToUpdate)
        {
            m_festEvents = m_festEvents.Where(fe => fe.Id != e.Id).ToList();
            m_festEvents.Add(e);
        }

        m_festEvents = m_festEvents.OrderBy(fe => fe.StartTime).ToList();
    }

    private void LoadScheduleFromServer()
    {
        bool forceGet = m_festEvents == null || m_festEvents.Count == 0;
        EventDataServerClient.Instance.GetEventsFromServer(OnScheduleServerData, forceGet);
    }

    private void OnScheduleServerData(bool success, StoredEventData eventData)
    {
        if (!success)
        {
            // try again
            StartCoroutine(WaitForNextEventsRequestRoutine());
            return;
        }

        if (eventData.events == null || eventData.events.Count == 0)
        {
            // no new data
        }
        else
        {
            m_festEvents = eventData.events;

            // write to file
            FileUtil.SaveAsJsonToPersistantData(m_savedEventsFile, eventData);
        }

        UpdateNotifications();
    }

    private IEnumerator WaitForNextEventsRequestRoutine()
    {
        yield return new WaitForSeconds(30);

        LoadScheduleFromServer();
    }

    private void UpdateNotifications()
    {
        NotificationsManager.Instance?.ClearAllScheduled();

        foreach (FestEvent f in m_festEvents)
        {
            NotificationsManager.Instance?.ScheduleEventNotification(
                "A Manic Chord Event Starts Soon!",
                string.Format("{0} starts in an hour", f.Name),
                f.StartTime - new TimeSpan(1, 0, 0)
            );
        }
    }
}
