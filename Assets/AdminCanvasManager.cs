using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdminCanvasManager : MonoBehaviour
{
    [SerializeField] DPad dPad;

    private void Awake()
    {
        dPad.OnPress += DPad_OnPress;
    }

    private void OnEnable()
    {
        GameStateManager.OnStateChange += GameStateManager_OnStateChange;
        DeviceOrientationManager.OnCompassUpdateEvent += DeviceOrientationManager_OnCompassUpdateEvent;
    }

    private void OnDisable()
    {
        GameStateManager.OnStateChange -= GameStateManager_OnStateChange;
        DeviceOrientationManager.OnCompassUpdateEvent -= DeviceOrientationManager_OnCompassUpdateEvent;
    }

    private void OnDestroy()
    {
        GameStateManager.OnStateChange -= GameStateManager_OnStateChange;
        DeviceOrientationManager.OnCompassUpdateEvent -= DeviceOrientationManager_OnCompassUpdateEvent;
    }

    private void GameStateManager_OnStateChange(GameState state, GameState lastState)
    {
        if (state == GameState.PRE_GAME_WAITING_FOR_NETWORK)
            dPad.gameObject.SetActive(false);
        else
            dPad.gameObject.SetActive(true);
    }

    private void DPad_OnPress(Vector2 delta)
    {
        const double factor = 0.000001;

        Coordinate velCoord = new Coordinate(delta.x * factor / 2, -delta.y * factor);
        SettingsManager.SpoofCoordinate += velCoord;
    }

    private void DeviceOrientationManager_OnCompassUpdateEvent(float yAngle)
    {
        
    }
}
