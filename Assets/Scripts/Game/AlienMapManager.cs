using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using CustomExtensions;
using Utils;

public class AlienMapManager : MonoBehaviour, IInitialisable {

    [SerializeField] List<Alien> allAliens;
    
    public delegate void AlienEvent(AlienObj alien);
    public static AlienEvent OnNearAlien;

    private List<AlienObj> m_existingAlienObjs = new List<AlienObj>();

    private void OnEnable()
    {
        PlayerLocation.OnPlayerTargetPosChangeEvent += CheckPlayerLocation;
    }

    private void OnDisable()
    {
        PlayerLocation.OnPlayerTargetPosChangeEvent -= CheckPlayerLocation;
    }

    private void OnDestroy()
    {
        PlayerLocation.OnPlayerTargetPosChangeEvent -= CheckPlayerLocation;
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
            List<Alien> shouldExistAliens = allAliens
                .Where(a => a.ShouldBeShownNow())
                .ToList();

            foreach (Alien alien in shouldExistAliens)
                if (m_existingAlienObjs.Find(ao => ao.DataObject == alien) == null)
                    // alien not on map
                    ShowAlien(alien);

            // check if they should not
            List<AlienObj> shouldNotExistAliens = new List<AlienObj>();
            foreach (AlienObj alienObj in m_existingAlienObjs)
                if (!alienObj.DataObject.ShouldBeShownNow())
                    // alien time expired
                    shouldNotExistAliens.Add(alienObj);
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
        AlienObj newAlienObj = AlienObjectManager.Instance.CreateAlienGameObject(alien);

        if (MapManager.Instance.GetHeightAt(alien.Position, out float mapY))
        {
            // round position to nearest hex
            newAlienObj.Position = MapManager.Instance.GetHexPosAt(newAlienObj.Position);
            newAlienObj.transform.position = newAlienObj.Position.XY2XZ().SetY(mapY);
        }
        else
            LogUtil.WriteError("Alien spawned over a void.");

        m_existingAlienObjs.Add(newAlienObj);
    }

    private void HideAlien(AlienObj alienObj)
    {
        m_existingAlienObjs.Remove(alienObj);
        Destroy(alienObj.gameObject);
    }

    private void OnDrawGizmos()
    {
        foreach (Alien alien in allAliens)
        {
            Gizmos.color = alien.Colour;
            Gizmos.DrawSphere(alien.Position.XY2XZ(), 3);
        }
    }
}
