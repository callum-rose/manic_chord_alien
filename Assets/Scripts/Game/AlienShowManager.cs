using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using CustomExtensions;
using Utils;
using DG.Tweening;

public class AlienShowManager : MonoBehaviour, IInitialisable {

    [SerializeField] GameObject newAlienParticleEffectPrefab;

    private List<Alien> m_allCurrentAliens = new List<Alien>();

    private List<AlienObj> m_existingAlienObjs = new List<AlienObj>();

    private Dictionary<Alien, GameObject> m_alien2ParticleEffectDict = new Dictionary<Alien, GameObject>();

    //private List<HexTile> m_shownTiles;

    private void OnEnable()
    {
        ProceduralAlienGenerator.Instance.OnNewAlien += OnNewAlien;
        //MapManager.Instance.OnTilesShowingUpdate += OnNewHexTilesShown;
    }

    private void OnDisable()
    {
        ProceduralAlienGenerator.Instance.OnNewAlien -= OnNewAlien;
        //MapManager.Instance.OnTilesShowingUpdate -= OnNewHexTilesShown;
    }

    private void OnDestroy()
    {
        if (ProceduralAlienGenerator.Instance != null)
            ProceduralAlienGenerator.Instance.OnNewAlien -= OnNewAlien;

        //if (MapManager.Instance != null)
        //    MapManager.Instance.OnTilesShowingUpdate -= OnNewHexTilesShown;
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

            // check for alien references that have been destroyed
            m_existingAlienObjs = m_existingAlienObjs
                .Where(a => a != null)
                .ToList();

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

            // hide particle effects that are not needed
            List<Alien> keys = new List<Alien>(m_alien2ParticleEffectDict.Keys);
            foreach (Alien key in keys)
            {
                if (AlienMeetManager.Instance.HasMetAlien(key))
                {
                    // no longer need
                    Destroy(m_alien2ParticleEffectDict[key]);
                    m_alien2ParticleEffectDict.Remove(key);
                }
            }

            yield return new WaitForSeconds(1);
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
        while (spawnableHexTile.Obj.HasAlienOrItem && loopCount < loopLimit);

        if (loopCount >= loopLimit)
        {
            LogUtil.WriteError("No available hex tile was found to spawn an alien");
            return;
        }

        // check if alien is brand new
        if (!AlienMeetManager.Instance.HasMetAlien(alien))
        {
            if (!m_alien2ParticleEffectDict.ContainsKey(alien))
            {
                // add particle effect too
                GameObject newParticles = Instantiate(newAlienParticleEffectPrefab, spawnableHexTile.Obj.AlienContainer);
                newParticles.transform.localPosition = Vector3.zero;

                m_alien2ParticleEffectDict.Add(alien, newParticles);
            }
        }

        // remove scenery in hex
        spawnableHexTile.Obj.SceneryContainer.DestroyAllChildren();

        AlienObj newAlienObj = AlienObjectManager.Instance.CreateAlienGameObject(alien, true);

        newAlienObj.transform.SetParent(spawnableHexTile.Obj.AlienContainer, true);
        newAlienObj.transform.localPosition = Vector3.zero;
        newAlienObj.transform.rotation = Quaternion.Euler(0, UnityEngine.Random.Range(0, 360), 0);

        newAlienObj.transform.DOScale(0, 0.25f).From();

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

    //private void OnNewHexTilesShown(List<HexTile> hexTiles)
    //{
    //    m_shownTiles = hexTiles;
    //}

    //private void OnDrawGizmos()
    //{
    //    foreach (Alien alien in allAliens)
    //    {
    //        Gizmos.color = alien.Colour;
    //        Gizmos.DrawSphere(alien.Position.XY2XZ(), 3);
    //    }
    //}
}
