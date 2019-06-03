using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using DG.Tweening;
using CustomExtensions;

public class GameCameraManager : MonoBehaviour, IInitialisable
{
    [SerializeField] CinemachineFreeLook mainCam;
    [SerializeField] CinemachineVirtualCameraBase preGamePanCam;
    [SerializeField] Transform playerTrans;

    private Transform lookTrans;

    private readonly float touchRotateFactor = 360f / Screen.width;
    private readonly float touchZoomFactor = 2f / Screen.height;

    public void Init()
    {
        lookTrans = new GameObject().transform;
        lookTrans.position = playerTrans.position;
        lookTrans.forward = playerTrans.forward;

        mainCam.Follow = lookTrans;
        mainCam.m_Heading.m_Definition = CinemachineOrbitalTransposer.Heading.HeadingDefinition.TargetForward;
    }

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

    private void LateUpdate()
    {
        lookTrans.position = playerTrans.position;

        if (Input.touchCount == 0)
        {
            lookTrans.forward = playerTrans.forward;

            mainCam.m_Heading.m_Bias += (Input.compass.trueHeading - mainCam.m_Heading.m_Bias) / 10;

            return;
        }

        mainCam.m_Heading.m_Bias += Input.touches[0].deltaPosition.x * touchRotateFactor;
        mainCam.m_YAxis.Value += Input.touches[0].deltaPosition.y * touchZoomFactor;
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
