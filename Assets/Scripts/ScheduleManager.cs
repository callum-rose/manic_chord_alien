
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using Utils;
using Newtonsoft.Json;

public class ScheduleManager : Singleton<ScheduleManager> {

    private List<FestEvent> m_festEvents;

    private List<FestEvent> m_eventsToUpdate = new List<FestEvent>();

    private const string m_savedEventsFile = "events";

    public void Start()
    {
        m_festEvents = FileUtil.LoadFromPersistantData<List<FestEvent>>(m_savedEventsFile);
        
        if (m_festEvents == null || m_festEvents.Count == 0)
        {
            // first time so populate with this hard coded data for now
            m_festEvents = FileUtil.LoadJsonFromResources<List<FestEvent>>("SaveData/events_data");
            LogUtil.Write("Create event data from resrouces");
        }

        LoadScheduleFromServer();
    }

    public List<FestEvent> GetScheduledEvents()
    {
        // return new list so original cant be editted outside this class
        return new List<FestEvent>(m_festEvents);
    }

    public void QueueEditEvent(FestEvent e)
    {
        m_eventsToUpdate.Add(e);
    }

    public void UserHasSeenEventWithName(string eventName)
    {
        PlayerPrefs.SetInt(eventName, 1);

        UpdateNotifications();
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
        MyEventDataServerClient.GetEventsFromServer(OnScheduleServerData, forceGet);
    }

    private void OnScheduleServerData(bool success, List<FestEvent> events)
    {
        if (!success)
        {
            // try again
            LogUtil.WriteError("Request failed");
            StartCoroutine(WaitForNextEventsRequestRoutine());
            return;
        }

        if (events == null || events.Count == 0)
        {
            LogUtil.Write("No new data");
            // no new data
        }
        else
        {
            LogUtil.Write("There is new data");

            m_festEvents = events.ToList();

            // write to file
            FileUtil.SaveAsJsonToPersistantData(m_savedEventsFile, events);

            UpdateNotifications();
        }
    }

    private IEnumerator WaitForNextEventsRequestRoutine()
    {
        yield return new WaitForSeconds(10);

        LoadScheduleFromServer();
    }

    private void UpdateNotifications()
    {
        NotificationsManager.Instance?.ClearAllScheduled();

        foreach (FestEvent f in m_festEvents)
        {
            if (PlayerPrefs.GetInt(f.Name, 0) == 1)
            {
                // event already been seen so don't notify
                continue;
            }

            if (f.StartTime > DateTime.Now)
            {
                if (string.IsNullOrEmpty(f.Location) || f.Location == "Test Location")
                {
                    NotificationsManager.Instance?.ScheduleEventNotification(
                        "An SFS Show Starts Soon!",
                        string.Format("{0} by Manic Chord Theatre starts at {1:HH:mm} today!", f.Name, f.StartTime),
                        f.Name,
                        f.StartTime - new TimeSpan(1, 0, 0)
                    );
                }
                else
                {
                    NotificationsManager.Instance?.ScheduleEventNotification(
                        "An SFS Show Starts Soon!",
                        string.Format("{0} by Manic Chord Theatre starts at {1:HH:mm} today! Location is: {2}", f.Name, f.StartTime, f.Location),
                        f.Name,
                        f.StartTime - new TimeSpan(1, 0, 0)
                    );
                }
            }
        }

        LogUtil.Write("Updating all notifications");
    }
}
