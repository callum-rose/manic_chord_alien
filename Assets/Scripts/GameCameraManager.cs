using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using DG.Tweening;
using CustomExtensions;
using Cinemachine;
using System.Linq;

public class GameCameraManager : Singleton<GameCameraManager>, IInitialisable
{
    [SerializeField] CinemachineFreeLook mainCam;
    [SerializeField] CinemachineVirtualCameraBase preGamePanCam;
    [SerializeField] CinemachineSmoothPath preGameDollyTrack;
    [SerializeField] Transform playerTrans;

    public delegate void CameraYEvent(float y);
    public event CameraYEvent OnCameraY;

    public bool Initialised { get; set; }

    private Transform lookTrans;

    //private readonly float m_touchRotateFactor = 360f / Screen.width;
    //private readonly float m_touchZoomFactor = 2f / Screen.height;

    private float m_lastCompassReading;

    public void Init()
    {
        lookTrans = new GameObject().transform;
        lookTrans.position = playerTrans.position;
        lookTrans.forward = playerTrans.forward;

        mainCam.Follow = lookTrans;
        mainCam.m_Heading.m_Definition = CinemachineOrbitalTransposer.Heading.HeadingDefinition.TargetForward;

        if (MapDataManager.Instance.Data.PreGameDollyTrackWaypoints != null && MapDataManager.Instance.Data.PreGameDollyTrackWaypoints.Length != 0)
        {
            preGameDollyTrack.m_Waypoints = MapDataManager.Instance.Data.PreGameDollyTrackWaypoints.Select(
                v => new CinemachineSmoothPath.Waypoint { position = new Vector3(v.x, v.y, v.z), roll = 0 }
            ).ToArray();
            preGameDollyTrack.m_Resolution--;
        }

        StartCoroutine(SpinPreGameCam());

        Initialised = true;
    }

    private void OnEnable()
    {
        GameStateManager.OnStateChange += OnGameStateChange;
        DeviceOrientationManager.OnCompassUpdateEvent += DeviceOrientationManager_OnCompassUpdateEvent;
    }

    private void OnDisable()
    {
        GameStateManager.OnStateChange -= OnGameStateChange;
        DeviceOrientationManager.OnCompassUpdateEvent -= DeviceOrientationManager_OnCompassUpdateEvent;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        GameStateManager.OnStateChange -= OnGameStateChange;
        DeviceOrientationManager.OnCompassUpdateEvent -= DeviceOrientationManager_OnCompassUpdateEvent;
    }

    private void LateUpdate()
    {
        if (!Initialised)
            return;

        lookTrans.position = playerTrans.position;

        bool touchesExist = Input.touchCount > 0;
        mainCam.m_RecenterToTargetHeading.m_enabled = !touchesExist && SettingsManager.UseCompassView;
        
        if (touchesExist)
        {
            mainCam.m_XAxis.m_InputAxisValue = Input.touches[0].deltaPosition.x * 0.05f;
            mainCam.m_YAxis.m_InputAxisValue = Input.touches[0].deltaPosition.y * 0.05f;

            mainCam.m_YAxisRecentering.m_enabled = false;

            OnCameraY?.Invoke(mainCam.m_YAxis.Value);
        }
        else
        {
            mainCam.m_XAxis.m_InputAxisValue = 0;
            mainCam.m_YAxis.m_InputAxisValue = 0;

            // check need to recenter Y
            mainCam.m_YAxisRecentering.m_enabled = mainCam.m_YAxis.Value > 0.51f || mainCam.m_YAxis.Value < 0.49f;

            if (mainCam.m_YAxisRecentering.m_enabled)
                OnCameraY?.Invoke(mainCam.m_YAxis.Value);
        }
    }

    private void OnGameStateChange(GameState state, GameState prevState)
    {
        switch (state)
        {
            case GameState.PRE_GAME_WAITING_FOR_NETWORK:
            case GameState.PRE_GAME_GOT_NETWORK:
                mainCam.gameObject.SetActive(false);
                preGamePanCam.gameObject.SetActive(true);
                break;

            case GameState.IN_GAME:
            default:
                mainCam.gameObject.SetActive(true);
                preGamePanCam.gameObject.SetActive(false);

                OnCameraY?.Invoke(mainCam.m_YAxis.Value);

                break;
        }
    }

    private IEnumerator SpinPreGameCam()
    {
        while (true)
        {
            preGamePanCam.transform.Rotate(0, 0.1f, 0, Space.World);

            yield return null;
        }
    }

    private void DeviceOrientationManager_OnCompassUpdateEvent(float yAngle)
    {
        if (!SettingsManager.UseCompassView)
            return;

        mainCam.m_Heading.m_Bias = yAngle;
    }
}
