using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PlanetHelper
{
    private static readonly Dictionary<Planet, string> m_planet2NameDict = new Dictionary<Planet, string>
    {
        { Planet.EGG, "P-Pod" },
        { Planet.SLUG, "Slyma" },
        { Planet.WHISKERS, "Salamandor" },
        { Planet.EYES, "Octon" },
    };

    public static string GetNameForPlanet(Planet planet)
    {
        return m_planet2NameDict[planet];
    }
}
