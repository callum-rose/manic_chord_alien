using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using CustomExtensions;
using Utils;

public class AlienShowManager : MonoBehaviour, IInitialisable {
    
    public delegate void AlienEvent(AlienObj alien);
    public static AlienEvent OnNearAlien;

    private List<Alien> m_allCurrentAliens = new List<Alien>();

    private List<AlienObj> m_existingAlienObjs = new List<AlienObj>();

    private List<HexTile> m_shownTiles;

    private void OnEnable()
    {
        PlayerLocation.OnPlayerTargetPosChangeEvent += CheckPlayerLocation;
        ProceduralAlienGenerator.Instance.OnNewAlien += OnNewAlien;
        MapManager.Instance.OnTilesShowingUpdate += OnNewHexTilesShown;
    }

    private void OnDisable()
    {
        PlayerLocation.OnPlayerTargetPosChangeEvent -= CheckPlayerLocation;
        ProceduralAlienGenerator.Instance.OnNewAlien -= OnNewAlien;
        MapManager.Instance.OnTilesShowingUpdate -= OnNewHexTilesShown;
    }

    private void OnDestroy()
    {
        PlayerLocation.OnPlayerTargetPosChangeEvent -= CheckPlayerLocation;
        if (ProceduralAlienGenerator.Instance != null)
            ProceduralAlienGenerator.Instance.OnNewAlien -= OnNewAlien;
        if (MapManager.Instance != null)
            MapManager.Instance.OnTilesShowingUpdate -= OnNewHexTilesShown;
    }

    public void Init()
    {
        StopAllCoroutines();
        StartCoroutine(ManageAliensRoutine());
    }

    private IEnumerator ManageAliensRoutine()
    {
        while (true)
        {
            // check if aliens should be on map
            foreach (Alien alien in m_allCurrentAliens)
            {
                HexTile alienTile = AlienPositionManager.Instance.GetProceeduralHexTileForAlien(alien);

                if (alienTile.Exists)
                    // tile is being shown
                    if (m_existingAlienObjs.Find(ao => ao.DataObject == alien) == null)
                        // alien not on map
                        ShowAlien(alien);
            }

            // check if they should not
            List<AlienObj> shouldNotExistAliens = new List<AlienObj>();
            foreach (AlienObj alienObj in m_existingAlienObjs)
            {
                HexTile alienTile = AlienPositionManager.Instance.GetProceeduralHexTileForAlien(alienObj.DataObject);

                if (!m_allCurrentAliens.Exists(a => a == alienObj.DataObject) || !alienTile.Exists)
                    // alien should not be here
                    shouldNotExistAliens.Add(alienObj);
            }

            shouldNotExistAliens.ForEach(HideAlien);

            yield return new WaitForSeconds(10);
        }
    }

    private void CheckPlayerLocation(Vector2 location)
    {
        const float dist = 3;
        foreach (AlienObj alienObj in m_existingAlienObjs)
        {
            if (Vector2.SqrMagnitude(location - alienObj.Position) < dist * dist)
            {
                // X meters from alien
                OnNearAlien?.Invoke(alienObj);
            }
        }
    }

    private void ShowAlien(Alien alien)
    {
        HexTile spawnableHexTile;

        int seedOffset = 0;
        const int loopLimit = 100;
        int loopCount = 0;
        do
        {
            spawnableHexTile = AlienPositionManager.Instance.GetProceeduralHexTileForAlien(alien);

            if (!spawnableHexTile.Exists)
                // tile not in view so just don't bother with this one yet
                return;

            seedOffset++;
            loopCount++;
        }
        while (spawnableHexTile.Obj.HasAlien && loopCount < loopLimit);

        if (loopCount >= loopLimit)
        {
            LogUtil.WriteError("No available hex tile was found to spawn an alien");
            return;
        }

        AlienObj newAlienObj = AlienObjectManager.Instance.CreateAlienGameObject(alien);

        newAlienObj.transform.position = spawnableHexTile.Obj.transform.position;
        newAlienObj.transform.rotation = Quaternion.Euler(0, UnityEngine.Random.Range(0, 360), 0);

        m_existingAlienObjs.Add(newAlienObj);
    }

    private void HideAlien(AlienObj alienObj)
    {
        m_existingAlienObjs.Remove(alienObj);

        if (!alienObj.DataObject.ShouldBeShownNow())
            // alien has expired so remove from being shown again
            m_allCurrentAliens.Remove(alienObj.DataObject);

        Destroy(alienObj.gameObject);
    }


    private void OnNewAlien(Alien alien)
    {
        m_allCurrentAliens.Add(alien);
    }

    private void OnNewHexTilesShown(List<HexTile> hexTiles)
    {
        m_shownTiles = hexTiles;
    }

    //private void OnDrawGizmos()
    //{
    //    foreach (Alien alien in allAliens)
    //    {
    //        Gizmos.color = alien.Colour;
    //        Gizmos.DrawSphere(alien.Position.XY2XZ(), 3);
    //    }
    //}
}
