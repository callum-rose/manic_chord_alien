using UnityEngine;
using System;

[System.Serializable]
public struct Coordinate : IEquatable<Coordinate>
{
    [SerializeField] public double latitude, longitude, altitude;

    public Coordinate (double latitude, double longitude)
    {
        this.latitude = latitude;
        this.longitude = longitude;
        this.altitude = 0;
    }

    public Coordinate(double latitude, double longitude, double altitude)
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

    public static Coordinate operator +(Coordinate coordinate1, Coordinate coordinate2)
    {
        return new Coordinate(coordinate1.latitude + coordinate2.latitude, coordinate1.longitude + coordinate2.longitude);
    }

    public static Coordinate operator -(Coordinate coordinate1, Coordinate coordinate2)
    {
        return new Coordinate(coordinate1.latitude - coordinate2.latitude, coordinate1.longitude - coordinate2.longitude);
    }

    public static Coordinate Lerp(Coordinate left, Coordinate right, double t)
    {
        double lerpedLat = (1 - t) * left.latitude + t * right.latitude;
        double lerpedLon = (1 - t) * left.longitude + t * right.longitude;

        return new Coordinate(lerpedLat, lerpedLon);
    }

    public override string ToString()
    {
        return string.Format("{0}, {1}", latitude, longitude);
    }
}
