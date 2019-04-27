using System;
using UnityEngine;

public struct Vector2Int : IEquatable<Vector2Int>
{
    public int x, y;

    public Vector2Int(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public Vector2Int(Vector2 vector)
    {
        this.x = Mathf.FloorToInt(vector.x);
        this.y = Mathf.FloorToInt(vector.y);
    }

    public override bool Equals(object obj)
    {
        return obj is Vector2Int && Equals((Vector2Int)obj);
    }

    public bool Equals(Vector2Int other)
    {
        return x == other.x &&
               y == other.y;
    }

    public static bool operator ==(Vector2Int int1, Vector2Int int2)
    {
        return int1.Equals(int2);
    }

    public static bool operator !=(Vector2Int int1, Vector2Int int2)
    {
        return !(int1 == int2);
    }
}