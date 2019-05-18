using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class GameCameraManager : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCamera mainCam;
    [SerializeField] CinemachineVirtualCamera preGamePanCam;

    private void OnEnable()
    {
        GameStateManager.Instance.OnStateChange += OnGameStateChange;
    }

    private void OnDisable()
    {
        GameStateManager.Instance.OnStateChange -= OnGameStateChange;
    }

    private void OnDestroy()
    {
        if (GameStateManager.Instance != null)
            GameStateManager.Instance.OnStateChange -= OnGameStateChange;
    }

    private void OnGameStateChange(GameState state)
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
