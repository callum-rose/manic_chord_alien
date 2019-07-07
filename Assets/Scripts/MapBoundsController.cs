using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;

public class MapBoundsController : MonoBehaviour, IInitialisable {

    [SerializeField] Camera camera;
    [SerializeField] MapManager mapManager;
    [Space]
    [SerializeField] Vector2 preGameSize = new Vector2(20, 20);
    [SerializeField] Vector2 inGameSize = new Vector2(15, 15);

    public bool Initialised { get; set; }

    private Vector2 m_usingSize;

    private bool m_shouldRun;

    private CenterIntRect m_lastBounds;

    private Plane m_roundPlane = new Plane(Vector3.up, Vector3.zero);

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (GameStateManager.Instance == null)
            return;

        GameStateManager_OnStateChange(GameStateManager.Instance.CurrentState, GameState.NONE);
    }
#endif

    private void OnEnable()
    {
        GameStateManager.OnStateChange += GameStateManager_OnStateChange;
    }

    private void OnDisable()
    {
        GameStateManager.OnStateChange -= GameStateManager_OnStateChange;
    }

    private void OnDestroy()
    {
        GameStateManager.OnStateChange -= GameStateManager_OnStateChange;
    }

    public void Init()
    {
        m_shouldRun = true;

        Initialised = true;
    }

    private void Update()
    {
        if (m_shouldRun)
        {
            Ray ray = new Ray(camera.transform.position, camera.transform.forward);
            float distToPlane;
            if (m_roundPlane.Raycast(ray, out distToPlane))
            {
                Vector3 hitPoint = ray.GetPoint(distToPlane);
                UpdateShownMapBounds(hitPoint.XZ2XY());
            }
        }
    }

    private void UpdateShownMapBounds(Vector2 position)
    {
        Vector2Int intPos = mapManager.ConvertWorld2GridPos(position);

        CenterIntRect bounds = new CenterIntRect
        {
            centerX = intPos.x,
            centerY = intPos.y,
            width = Mathf.RoundToInt(m_usingSize.x),
            height = Mathf.RoundToInt(m_usingSize.y)
        };

        if (m_lastBounds == bounds)
            return;

        mapManager.ShowTerrainInBounds(bounds);

        m_lastBounds = bounds;
    }


    private void GameStateManager_OnStateChange(GameState state, GameState lastState)
    {
        switch (state)
        {
            case GameState.PRE_GAME_WAITING_FOR_NETWORK:
            case GameState.PRE_GAME_GOT_NETWORK:
                m_usingSize = preGameSize;
                break;

            case GameState.IN_GAME:
                m_usingSize = inGameSize;
                break;

            default:
                // do nothing
                break;
        }
    }
}
