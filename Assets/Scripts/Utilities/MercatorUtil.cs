using UnityEngine;
using System;

namespace Utils
{
    public static class MercatorUtil
    {
        /// <summary>
        /// Projects from globe coordinates to mercator projection XY.
        /// </summary>
        /// <param name="latitude">Latitude in degrees.</param>
        /// <param name="longitude">Longitude in degrees.</param>
        public static Vector2Double FromGlobeToXY(double latitude, double longitude)
        {
            // convert to radians
            latitude = latitude * Mathf.PI / 180;
            longitude = longitude * Mathf.PI / 180;

            // in meters
            const double worldRadius = 6367000.0;
            // the reference meridian in radians i.e. Greenwich
            const double longitude0 = 0;
            const double a = Mathf.PI / 4;

            // mercator projection formula
            double x = worldRadius * (longitude - longitude0);
            double y = worldRadius * Math.Log(Math.Tan(a + latitude / 2));

            return new Vector2Double(x, y);
        }

        /// <summary>
        /// Projects from globe coordinates to mercator projection XY.
        /// </summary>
        /// <param name="latitude">Latitude in degrees.</param>
        /// <param name="longitude">Longitude in degrees.</param>
        public static Vector2Double FromGlobeToXY(Coordinate coordinate)
        {
            return FromGlobeToXY(coordinate.latitude, coordinate.longitude);
        }
    }

    [Serializable]
    public struct Vector2Double
    {
        public double x, y;

        public Vector2Double(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public static Vector2Double operator +(Vector2Double vec0, Vector2Double vec1)
        {
            return new Vector2Double(vec0.x + vec1.x, vec0.y + vec1.y);
        }

        public static Vector2Double operator -(Vector2Double vec0, Vector2Double vec1)
        {
            return new Vector2Double(vec0.x - vec1.x, vec0.y - vec1.y);
        }
    }
}