using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using DG.Tweening;
using CustomExtensions;

public class GameCameraManager : MonoBehaviour
{
    [SerializeField] CinemachineFreeLook mainCam;
    [SerializeField] CinemachineVirtualCameraBase preGamePanCam;

    private readonly float touchRotateFactor = 360f / Screen.width;
    private readonly float touchZoomFactor = 2f / Screen.height;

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

    private void Update()
    {
        if (Input.touchCount == 0)
        {
            mainCam.m_Heading.m_Bias += (Input.compass.trueHeading - mainCam.m_Heading.m_Bias) / 10;
            //mainCam.m_YAxis.m_InputAxisValue = 0;
            return;
        }

        //float swipeAngle = Mathf.PI / 4;
        //if (Input.touches[0].deltaPosition.magnitude > 10)
        //    swipeAngle = Mathf.Atan(Input.touches[0].deltaPosition.y / Input.touches[0].deltaPosition.x);

        //if (swipeAngle < Mathf.PI * 0.4f)
            mainCam.m_Heading.m_Bias += Input.touches[0].deltaPosition.x * touchRotateFactor;
        //if (swipeAngle > Mathf.PI * 0.1f)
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
