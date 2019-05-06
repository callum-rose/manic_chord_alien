using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

public class ScheduleManager : Singleton<ScheduleManager> {

    private List<FestEvent> m_festEvents;

    public void Start()
    {
        FestEventScriptableObject[] festEventScriptableObjects = Resources.LoadAll<FestEventScriptableObject>("FestEventScriptableObjects");

        m_festEvents = festEventScriptableObjects
            .Select(fs => fs.GetEvent())
            .Where(fs => fs != default)
            .OrderBy(fs => fs.StartTime)
            .ToList();

        UpdateNotifications();
    }

    public List<FestEvent> GetScheduledEvents()
    {
        // return new list so original cant be editted outside this class
        return new List<FestEvent>(m_festEvents);
    }

    private void UpdateNotifications()
    {
        NotificationsManager.Instance.ClearAllScheduled();

        foreach (FestEvent f in m_festEvents)
        {
            NotificationsManager.Instance.ScheduleEventNotification(
                "A Manic Chord Event Starts Soon!",
                string.Format("{0} starts in an hour", f.Name),
                f.StartTime - new TimeSpan(1, 0, 0)
            );
        }
    }
}
