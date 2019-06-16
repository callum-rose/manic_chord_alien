using UnityEngine;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public struct FestEvent : IEquatable<FestEvent>
{
    // jsonable ones
    public string Name { get; private set; }
    public string Location { get; private set; }
    public string Description { get; private set; }
    public DateTime StartTime { get; private set; }
    public TimeSpan Duration { get; private set; }
    // used for editting events
    public int Id { get; set; }

    private static readonly DateTime m_newYear19 = new DateTime(2019, 1, 1);

    [JsonConstructor]
    public FestEvent(string Name, DateTime StartTime, TimeSpan Duration, string Location, string Description, int Id)
    {
        this.Name = Name;
        this.StartTime = StartTime;
        this.Duration = Duration;
        this.Location = Location;
        this.Description = Description;
        this.Id = Id;
    }

    public override bool Equals(object obj)
    {
        return obj is FestEvent && Equals((FestEvent)obj);
    }

    public bool Equals(FestEvent other)
    {
        return Name == other.Name &&
               StartTime == other.StartTime &&
               Location == other.Location;
    }

    public override string ToString()
    {
        return string.Format("Event {0} at {1} on {2}", Name, StartTime, Location);
    }

    public override int GetHashCode()
    {
        return Id;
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