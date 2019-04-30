using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ScheduleManager : Singleton<ScheduleManager> {

    [SerializeField] List<FestEvent> festEvents;

    private void Start()
    {
        festEvents = new List<FestEvent>();
        festEvents.Add(
            new FestEvent("1", DateTime.Now, new TimeSpan(2, 0, 0), 1, "meh")
        );
        festEvents.Add(
            new FestEvent("2", DateTime.Now + new TimeSpan(2, 0, 0), new TimeSpan(2, 0, 0), 1, "meh")
        );

        festEvents.Add(
            new FestEvent("1", DateTime.Now + new TimeSpan(1, 0, 0, 0), new TimeSpan(2, 0, 0), 1, "meh")
        );
        festEvents.Add(
            new FestEvent("2", DateTime.Now + new TimeSpan(1, 2, 0, 0), new TimeSpan(2, 0, 0), 1, "meh")
        );
    }

    public void Init()
    {

    }

    public List<FestEvent> GetScheduledEvents()
    {
        // return new list so original cant be editted outside this class
        return new List<FestEvent>(festEvents);
    }
}
