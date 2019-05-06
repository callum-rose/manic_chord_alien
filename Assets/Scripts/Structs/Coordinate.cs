using UnityEngine;
using System;

[System.Serializable]
public struct Coordinate : IEquatable<Coordinate>
{
    [SerializeField] public float latitude, longitude, altitude;

    public Coordinate (float latitude, float longitude)
    {
        this.latitude = latitude;
        this.longitude = longitude;
        this.altitude = 0;
    }

    public Coordinate(float latitude, float longitude, float altitude)
    {
        this.latitude = latitude;
        this.longitude = longitude;
        this.altitude = altitude;
    }

    public override bool Equals(object obj)
    {
        return obj is Coordinate && Equals((Coordinate)obj);
    }

    public bool Equals(Coordinate other)
    {
        return latitude == other.latitude &&
               longitude == other.longitude &&
               altitude == other.altitude;
    }

    public static bool operator ==(Coordinate coordinate1, Coordinate coordinate2)
    {
        return coordinate1.Equals(coordinate2);
    }

    public static bool operator !=(Coordinate coordinate1, Coordinate coordinate2)
    {
        return !(coordinate1 == coordinate2);
    }

    public override string ToString()
    {
        return string.Format("{0}, {1}", latitude, longitude);
    }
}
