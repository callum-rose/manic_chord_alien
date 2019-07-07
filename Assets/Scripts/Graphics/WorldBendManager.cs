using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VacuumShaders.CurvedWorld;

[RequireComponent(typeof(CurvedWorld_Controller))]
public class WorldBendManager : Singleton<WorldBendManager> 
{
    [SerializeField] Transform mainCamTransform;
    [SerializeField] Transform playerTransform;
    [SerializeField] AnimationCurve worldBendForCamYCurve;

    private CurvedWorld_Controller m_curvedWorldController;

    private Transform m_fakeTrans;

    private void Awake()
    {
        m_curvedWorldController = GetComponent<CurvedWorld_Controller>();
    }

    private void OnEnable()
    {
        GameStateManager.OnStateChange += OnGameStateChange;
        GameCameraManager.Instance.OnCameraY += GameCamManager_OnCameraY;
    }

    private void OnDisable()
    {
        GameStateManager.OnStateChange -= OnGameStateChange;
        GameCameraManager.Instance.OnCameraY -= GameCamManager_OnCameraY;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        GameStateManager.OnStateChange -= OnGameStateChange;
        GameCameraManager.Instance.OnCameraY -= GameCamManager_OnCameraY;
    }

    private void OnGameStateChange(GameState state, GameState prevState)
    {
        switch (state)
        {
            case GameState.PRE_GAME_WAITING_FOR_NETWORK:
            case GameState.PRE_GAME_GOT_NETWORK:
                m_curvedWorldController.curvatureSize = 40;
                m_curvedWorldController.pivotPoint = mainCamTransform;
                m_curvedWorldController.curvatureOffset = 0;
                break;

            case GameState.MET_ALIEN:
            case GameState.VIEWING_ALIEN:
                m_curvedWorldController.curvatureSize = 25;
                m_curvedWorldController.pivotPoint = null;
                m_curvedWorldController.curvatureOffset = 1;
                break;

            case GameState.VIEWING_FRIENDS:
            case GameState.VIEWING_INVENTORY:
            case GameState.VIEWING_SCHEDULE:
                m_curvedWorldController.curvatureSize = 0;
                m_curvedWorldController.curvatureOffset = 0;
                break;

            case GameState.IN_GAME:
            default:
                m_curvedWorldController.curvatureSize = worldBendForCamYCurve.Evaluate(0.5f);
                m_curvedWorldController.pivotPoint = playerTransform;
                m_curvedWorldController.curvatureOffset = 0;
                break;
        }
    }

    private void GameCamManager_OnCameraY(float y)
    {
        if (GameStateManager.Instance.CurrentState != GameState.IN_GAME)
            return;

        m_curvedWorldController.curvatureSize = worldBendForCamYCurve.Evaluate(y);
    }
}
