using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienColourHelper : Singleton<AlienColourHelper>
{
    [SerializeField] List<Color> colours;

    public Color GetProceeduralColour(int seed)
    {
        return colours[seed % colours.Count];
    }
}
