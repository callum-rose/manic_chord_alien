using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Utils;

[Serializable]
public struct Alien : IJsonable, IEquatable<Alien>
{
    public string Name;
    public DateTime AppearTime ;
    public DateTime DisappearTime ;
    public Coordinate coordinate;
    public Color Colour ;
    public AlienRace Race;

    public Vector2 Position => MercatorUtil.FromGlobeToXY(coordinate);

    public bool CheckPropertiesValid()
    {
        if (AppearTime < DisappearTime)
            return false;
        return true;
    }

    public bool ShouldBeShownNow()
    {
        return true;
        return AppearTime <= DateTime.Now && DateTime.Now <= DisappearTime;
    }

    public override bool Equals(object obj)
    {
        return obj is Alien && Equals((Alien)obj);
    }

    public bool Equals(Alien other)
    {
        return Name == other.Name &&
               Colour.Equals(other.Colour) &&
               Race == other.Race;
    }

    public override string ToString()
    {
        return string.Format("Alien {0}, Race {1}", Name, Race);
    }

    public static bool operator ==(Alien alien1, Alien alien2)
    {
        return alien1.Equals(alien2);
    }

    public static bool operator !=(Alien alien1, Alien alien2)
    {
        return !(alien1 == alien2);
    }
}

public enum AlienRace
{
    BLAH = 0, 
    BLURGH = 1, 
    BLEE = 2
}