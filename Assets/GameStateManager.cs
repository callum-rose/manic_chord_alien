using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : Singleton<GameStateManager>
{
    public GameState m_currentState;

    public delegate void GameStateEvent(GameState state);
    public event GameStateEvent OnStateChange;

    private void OnEnable()
    {
        DeviceLocationManager.OnLocationServices += DeviceLocationManager_OnLocationServices;
    }

    private void OnDisable()
    {
        DeviceLocationManager.OnLocationServices -= DeviceLocationManager_OnLocationServices;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        DeviceLocationManager.OnLocationServices -= DeviceLocationManager_OnLocationServices;
    }

    private void DeviceLocationManager_OnLocationServices(bool enabled)
    {
        if (enabled)
            SetState(GameState.MAIN);
        else
            SetState(GameState.PRE_GAME);
    }

    private void OnValidate()
    {
        if (Application.isPlaying)
            SetState(m_currentState);
    }

    public void SetState(GameState newState)
    {
        m_currentState = newState;

        OnStateChange?.Invoke(m_currentState);

        TransitionManager.Instance.Go();
    }
}

public enum GameState
{
    PRE_GAME, MAIN
}
