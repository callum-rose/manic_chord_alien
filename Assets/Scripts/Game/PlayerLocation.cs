using UnityEngine;
using CustomExtensions;
using Utils;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using System;

public class PlayerLocation : MonoBehaviour 
{
    [SerializeField] Transform playerTransform;
    [SerializeField] LayerMask terrainMask;

    Vector2 Location => playerTransform.position.XZ2XY();

    public delegate void PlayerLocationEvent(Vector2 position);
    public static event PlayerLocationEvent OnPlayerTargetPosChangeEvent;

    private Vector2 m_prevTargetPosition;
    private Vector3 m_velocity;

    private bool m_outOfBoundsNotificationOnScreen;
    private DateTime m_lastOutOfBoundsNotificationTime = new DateTime(0);

    private void Start()
    {
    }

    private void OnEnable()
    {
        DeviceLocationManager.OnLocationUpdateEvent += OnLocationUpdate;
        GameStateManager.OnStateChange += OnGameStateChange;
    }

    private void OnDisable()
    {
        DeviceLocationManager.OnLocationUpdateEvent -= OnLocationUpdate;
        GameStateManager.OnStateChange -= OnGameStateChange;
    }

    private void OnDestroy()
    {
        DeviceLocationManager.OnLocationUpdateEvent -= OnLocationUpdate;
        GameStateManager.OnStateChange -= OnGameStateChange;
    }

    private void Move(Vector2 position)
    {
        if (!CheckPlayerIsOnMap(position))
        {
            // player is outside map
            // put player somewhere not too far away to cause the glitchy thing
            playerTransform.position = new Vector3(-100, 0, -100);

            if (!m_outOfBoundsNotificationOnScreen && (DateTime.Now - m_lastOutOfBoundsNotificationTime).TotalMinutes > 1)
            {
                if (GameStateManager.Instance.CurrentState == GameState.IN_GAME || 
                    GameStateManager.Instance.CurrentState == GameState.PRE_GAME_GOT_NETWORK)
                {
                    m_outOfBoundsNotificationOnScreen = true;
                    MessageManager.Instance.Show(
                        $"You appear to be outside the {GameDataManager.Instance.Data.festivalName} area! You'll need to head there to find any aliens!",
                        "Got it!",
                        () =>
                        {
                            m_lastOutOfBoundsNotificationTime = DateTime.Now;
                            m_outOfBoundsNotificationOnScreen = false;
                        }
                    );
                }
            }

            return;
        }

        if (m_prevTargetPosition == position)
        {
            return;
        }

        //print(string.Format("{0}, {1}", MapManager.Instance.ConvertWorld2GridPos(position).x, MapManager.Instance.ConvertWorld2GridPos(position).y));
            
        OnPlayerTargetPosChangeEvent?.Invoke(position);

        // test terrain height at new position
        const int numTests = 4;
        List<float> terrainYAroundCircle = new List<float>(numTests);
        float radius = 1f / Mathf.Sqrt(2);
        for (int c = 0; c < numTests; c++)
        {
            float angle = Mathf.PI * 2 * (c + 0.5f) / numTests;
            Vector2 offset = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;

            if (MapManager.Instance.GetHeightAt(position + offset, out float mapY))
            {
                terrainYAroundCircle.Add(mapY);
            }
        }

        Vector3 positionXYZ = position.XY2XZ();
        positionXYZ.y = (terrainYAroundCircle.Count > 0 ? terrainYAroundCircle.Max() : 0) + 0.5f;

        playerTransform.position = positionXYZ; // Vector3.SmoothDamp(playerTransform.position, positionXYZ, ref m_velocity, 5);

        m_prevTargetPosition = position;
    }

    private bool CheckPlayerIsOnMap(Vector2 playerPos)
    {
        Vector2Int playerGridPos = MapManager.Instance.ConvertWorld2GridPos(playerPos);
        // player is on map if nearest than 5 cells to nearest hex
        return MapManager.Instance.GetPlayerTileDistToNearestLand(playerGridPos) < 5;
    }

    private void OnLocationUpdate(Coordinate coordinate)
    {
        Vector2 mapPos = MapManager.Instance.GetPosOnMapFromCoordinate(coordinate);

        Move(mapPos);
    }

    private void OnGameStateChange(GameState state, GameState prevState)
    {
        switch (state)
        {
            case GameState.IN_GAME:
                // jump to pos
                playerTransform.position = m_prevTargetPosition.XY2XZ();
                break;
        }
    }
}
