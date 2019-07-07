using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class GameCameraBoundsManager : MonoBehaviour
{
    [SerializeField] float preGameScale = 1.5f;
    [SerializeField] float inGameScale = 1;

    private float m_usingScale = 1;

    private Camera camera;

    private Matrix4x4 projection;
    private float fOV;

    private void Awake()
    {
        camera = GetComponent<Camera>();
    }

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

    private void OnPreCull()
    {
        fOV = camera.fieldOfView;

        camera.fieldOfView *= m_usingScale;
    }

    private void OnPreRender()
    {
        camera.fieldOfView = fOV;
    }

    private void GameStateManager_OnStateChange(GameState state, GameState lastState)
    {
        switch (state)
        {
            case GameState.PRE_GAME_WAITING_FOR_NETWORK:
                m_usingScale = preGameScale;
                break;

            case GameState.IN_GAME:
                m_usingScale = inGameScale;
                break;

            default:
                // do nothing
                break;
        }

    }
}
