using UnityEngine;
using CustomExtensions;
using Utils;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;

public class PlayerLocation : MonoBehaviour 
{
    [SerializeField] Transform playerTransform;
    [SerializeField] LayerMask terrainMask;

    Vector2 Location => playerTransform.position.XZ2XY();

    public delegate void PlayerLocationEvent(Vector2 position);
    public static event PlayerLocationEvent OnPlayerTargetPosChangeEvent;

    private Vector2 m_prevTargetPosition;

    private void Start()
    {
        OnPlayerTargetPosChangeEvent?.Invoke(Vector2.zero);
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
        if (m_prevTargetPosition == position)
            return;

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

            float mapY;
            if (MapManager.Instance.GetHeightAt(position + offset, out mapY))
                terrainYAroundCircle.Add(mapY);
        }

        Vector3 positionXYZ = position.XY2XZ();
        positionXYZ.y = (terrainYAroundCircle.Count > 0 ? terrainYAroundCircle.Max() : 0) + 0.5f;

        if (SettingsManager.DoSpoofLocation)
            playerTransform.position = positionXYZ;
        else
            playerTransform.DOMove(positionXYZ, 1f).SetEase(Ease.InOutSine);

        m_prevTargetPosition = position;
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
