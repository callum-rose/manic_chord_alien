using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VacuumShaders.CurvedWorld;

[RequireComponent(typeof(CurvedWorld_Controller))]
public class WorldBendManager : Singleton<WorldBendManager> 
{
    [SerializeField] Transform mainCamTransform;
    [SerializeField] Transform playerTransform;

    private CurvedWorld_Controller m_curvedWorldController;

    private void Awake()
    {
        m_curvedWorldController = GetComponent<CurvedWorld_Controller>();
    }

    private void OnEnable()
    {
        GameStateManager.Instance.OnStateChange += OnGameStateChange;
    }

    private void OnDisable()
    {
        GameStateManager.Instance.OnStateChange -= OnGameStateChange;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (GameStateManager.Instance != null)
            GameStateManager.Instance.OnStateChange -= OnGameStateChange;
    }

    private void OnGameStateChange(GameState state)
    {
        switch (state)
        {
            case GameState.PRE_GAME:
                m_curvedWorldController.curvatureSize = 40;
                m_curvedWorldController.pivotPoint = mainCamTransform;
                break;

            case GameState.MET_ALIEN:
            case GameState.VIEWING_ALIEN:
            case GameState.VIEWING_FRIENDS:
                m_curvedWorldController.curvatureSize = 0;
                break;

            case GameState.MAIN:
            default:
                m_curvedWorldController.curvatureSize = 10;
                m_curvedWorldController.pivotPoint = playerTransform;
                break;
        }
    }
}
