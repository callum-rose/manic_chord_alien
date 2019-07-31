using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Utils;

[Serializable]
public struct Alien : IJsonable, IEquatable<Alien>
{
    public int Id;
    public string Name;
    public DateTime AppearTime ;
    public DateTime DisappearTime ;
    public Planet Planet;
    public InventoryItem FavouriteItem;

    public int ColourId => Id;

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
        return AppearTime <= DateTime.Now && DateTime.Now <= DisappearTime;
    }

    public override bool Equals(object obj)
    {
        return obj is Alien && Equals((Alien)obj);
    }

    public bool Equals(Alien other)
    {
        return Id == other.Id;
    }

    public override string ToString()
    {
        return string.Format("Alien ID {2} -> Name: {0}, Planet: {1}", Name, Planet, Id);
    }

    public override int GetHashCode()
    {
        return 1118838623 + 1000 * Id;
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

public enum Planet
{
    EGG = 0, 
    SLUG = 1,
    WHISKERS = 2,
    EYES = 3
}