using System;
using Utils;
using UnityEngine;

[Serializable]
public struct Item : IJsonable, IEquatable<Item>
{
    public int Id;
    public InventoryItem item;
    public string name;
    public Sprite image;
    public int points;

    public DateTime AppearTime { get; set; }
    public DateTime DisappearTime { get; set; }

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

    public override string ToString()
    {
        return string.Format("Item ID {1} -> {0}", item, Id);
    }

    public override bool Equals(object obj)
    {
        return obj is Item && Equals((Item)obj);
    }

    public bool Equals(Item other)
    {
        return Id == other.Id;
    }

    public override int GetHashCode()
    {
        return 2108858624 + Id.GetHashCode();
    }

    public static bool operator ==(Item item1, Item item2)
    {
        return item1.Equals(item2);
    }

    public static bool operator !=(Item item1, Item item2)
    {
        return !(item1 == item2);
    }
}

[System.Serializable]
public enum InventoryItem
{
    BANANA,
    BATTERY,
    BOOK,
    BOOT,
    BREAD,
    BRICK,
    BULB,
    CAKE,
    CANDLE,
    BOX,
    CARROT,
    FLOWER,
    FOOTBALL,
    GAMEPAD,
    HAT,
    LAMP,
    RACKET,
    RUGBY_BALL,
    SPANNER,
    TV,
    WATERMELON,
    CRATE
}