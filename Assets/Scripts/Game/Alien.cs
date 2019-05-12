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
    public Color Colour ;
    public AlienRace Race;

    //public HexTile Tile { get; set; }

    //public Vector2 Position => MercatorUtil.FromGlobeToXY(coordinate);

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
        return string.Format("Alien {0}, Race {1}, Col {2}", Name, Race, Colour);
    }

    public override int GetHashCode()
    {
        var hashCode = 1404011459;
        hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name);
        hashCode = hashCode * -1521134295 + EqualityComparer<Color>.Default.GetHashCode(Colour);
        hashCode = hashCode * -1521134295 + Race.GetHashCode();
        return hashCode;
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
    EGG = 0, 
    SLUG = 1
}