using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Utils;

public class AlienObjectManager : Singleton<AlienObjectManager>
{
    private Dictionary<Planet, AlienObj> race2PrefabDict;

    private void Awake()
    {
        AlienScriptableObject[] aliens = Resources.LoadAll<AlienScriptableObject>("AlienScriptableObjects");

        // remove potential duplicate race entries
        // then put into a dictionary for fast lookup
        race2PrefabDict = aliens
            .GroupBy(a => a.planet)
            .Select(g => g.First())
            .ToDictionary(a => a.planet, a => a.alienPrefab);
    }

    public AlienObj CreateAlienGameObject(Alien alien)
    {
        if (!race2PrefabDict.ContainsKey(alien.Planet))
        {
            LogUtil.WriteError("No prefab avaiable for this race :/");
            return null;
        }

        AlienObj newAlien = Instantiate(race2PrefabDict[alien.Planet]);
        newAlien.Setup(alien);

        return newAlien;
    }
}
