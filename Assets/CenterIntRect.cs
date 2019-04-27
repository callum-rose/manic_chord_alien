using System;

public struct CenterIntRect : IEquatable<CenterIntRect>
{
    public int centerX, centerY;
    public int width, height;

    public int LowerX => centerX - width / 2;
    public int UpperX => centerX + width / 2;
    public int LowerY => centerY - height / 2;
    public int UpperY => centerY + height / 2;

    public CenterIntRect(int centerX, int centerY, int width, int height)
    {
        this.width = width;
        this.height = height;
        this.centerX = centerX;
        this.centerY = centerY;
    }

    public override bool Equals(object obj)
    {
        if (!(obj is CenterIntRect))
            return false;

        return Equals((CenterIntRect)obj);
    }

    public bool Equals(CenterIntRect other)
    {
        return centerX == other.centerX &&
               centerY == other.centerY &&
               width == other.width &&
               height == other.height;
    }

    public static bool operator ==(CenterIntRect rect1, CenterIntRect rect2)
    {
        return rect1.Equals(rect2);
    }

    public static bool operator !=(CenterIntRect rect1, CenterIntRect rect2)
    {
        return !(rect1 == rect2);
    }
}