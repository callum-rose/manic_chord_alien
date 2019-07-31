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

    public bool Initialised { get; set; }

    private void OnEnable()
    {
        if (ProceduralAlienGenerator.Instance == null)
            return;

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

        Initialised = true;
    }

    private IEnumerator ManageAliensRoutine()
    {
        while (true)
        {
            if (ViewManager.Instance.CurrentView != View.GAME)
            {
                // if not on game view then don't bother
                yield return null;
                continue;
            }

            // check if aliens should be on map
            foreach (Alien alien in m_allCurrentAliens)
                if (m_existingAlienObjs.Find(ao => ao.DataObject == alien) == null)
                    // alien not on map
                    ShowAlien(alien);

            // check for alien references that have been destroyed
            m_existingAlienObjs = m_existingAlienObjs
                .Where(a => a != null)
                .ToList();

            // check if they should not
            List<AlienObj> shouldNotExistAliens = new List<AlienObj>();
            foreach (AlienObj alienObj in m_existingAlienObjs)
            {
                HexTile alienTile = AlienPositionManager.Instance.GetProceeduralHexTileForAlien(alienObj.DataObject);

                if (!m_allCurrentAliens.Exists(a => a == alienObj.DataObject) || !alienTile.Exists || AlienMeetManager.Instance.HasMetAlien(alienObj.DataObject))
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
        HexTile spawnableHexTile = AlienPositionManager.Instance.GetProceeduralHexTileForAlien(alien);

        if (!spawnableHexTile.Exists)
            // tile not in view so just don't bother with this one
            return;

        if (spawnableHexTile.Obj.HasAlienOrItem)
        {
            // hopefully this won't happen
            LogUtil.WriteError("Can't spawn this alien because the hex tile is already populated");
            return;
        }

        if (!AlienMeetManager.Instance.HasMetAlien(alien))
        {        
            // alien is brand new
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

        // create alien object
        AlienObj newAlienObj = AlienObjectManager.Instance.CreateAlienGameObject(alien, true);

        newAlienObj.transform.SetParent(spawnableHexTile.Obj.AlienContainer, true);
        newAlienObj.transform.localPosition = Vector3.zero;
        newAlienObj.transform.rotation = Quaternion.Euler(0, UnityEngine.Random.Range(0, 360), 0);

        // animate
        newAlienObj.transform.DOScale(0, 0.25f).From();

        // record
        m_existingAlienObjs.Add(newAlienObj);
    }

    private void HideAlien(AlienObj alienObj)
    {
        m_existingAlienObjs.Remove(alienObj);

        if (!alienObj.DataObject.ShouldBeShownNow() || AlienMeetManager.Instance.HasMetAlien(alienObj.DataObject))
            // alien has expired so remove from being shown again
            m_allCurrentAliens.Remove(alienObj.DataObject);

        Destroy(alienObj.gameObject);
    }

    private void OnNewAlien(Alien alien)
    {
        m_allCurrentAliens.Add(alien);
    }
}
