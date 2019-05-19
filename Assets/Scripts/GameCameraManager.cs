using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class GameCameraManager : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCameraBase mainCam;
    [SerializeField] CinemachineVirtualCameraBase preGamePanCam;

    private void OnEnable()
    {
        GameStateManager.OnStateChange += OnGameStateChange;
    }

    private void OnDisable()
    {
        GameStateManager.OnStateChange -= OnGameStateChange;
    }

    private void OnDestroy()
    {
        GameStateManager.OnStateChange -= OnGameStateChange;
    }

    private void OnGameStateChange(GameState state, GameState prevState)
    {
        switch (state)
        {
            case GameState.PRE_GAME:
                mainCam.gameObject.SetActive(false);
                preGamePanCam.gameObject.SetActive(true);
                break;

            case GameState.MAIN:
            default:
                mainCam.gameObject.SetActive(true);
                preGamePanCam.gameObject.SetActive(false);
                break;
        }
    }
}
