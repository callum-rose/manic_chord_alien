using UnityEngine;
using System;

public struct FestEvent : IEquatable<FestEvent>
{
    public string Name { get; private set; }
    public DateTime StartTime { get; private set; }
    public TimeSpan Duration { get; private set; }
    public int Stage { get; private set; }
    public string Description { get; private set; }
    public string URL { get; private set; }

    public FestEvent(string name, DateTime date, TimeSpan duration, int stage, string description, string url)
    {
        Name = name;
        StartTime = date;
        Duration = duration;
        Stage = stage;
        Description = description;
        URL = url;
    }

    public override bool Equals(object obj)
    {
        return obj is FestEvent && Equals((FestEvent)obj);
    }

    public bool Equals(FestEvent other)
    {
        return Name == other.Name &&
               StartTime == other.StartTime &&
               Stage == other.Stage;
    }

    public override string ToString()
    {
        return string.Format("Event {0} at {1} on stage {2}", Name, StartTime, Stage);
    }

    public static bool operator ==(FestEvent event1, FestEvent event2)
    {
        return event1.Equals(event2);
    }

    public static bool operator !=(FestEvent event1, FestEvent event2)
    {
        return !(event1 == event2);
    }
}