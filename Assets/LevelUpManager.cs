using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class LevelUpManager : MonoBehaviour
{
    [SerializeField] LevelCanvasManager levelCanvasManagerPrefab;

    private Queue<Action> m_actionQueue = new Queue<Action>();

    private Queue<PointEvent> m_undisplayedPointsEvents = new Queue<PointEvent>();

    private void OnEnable()
    {
        //GameStateManager.OnStateChange += OnGameStateLoaded;
        ViewManager.OnViewActivated += OnViewActivated;
        StatsManager.OnLevelChange += OnLevelChange;
        StatsManager.OnGotPoints += OnGotPoints;
    }

    private void OnDisable()
    {
        //GameStateManager.OnStateChange -= OnGameStateLoaded;
        ViewManager.OnViewActivated -= OnViewActivated;
        StatsManager.OnLevelChange -= OnLevelChange;
        StatsManager.OnGotPoints -= OnGotPoints;
    }

    private void OnDestroy()
    {
        //GameStateManager.OnStateChange -= OnGameStateLoaded;
        ViewManager.OnViewActivated -= OnViewActivated;
        StatsManager.OnLevelChange -= OnLevelChange;
        StatsManager.OnGotPoints -= OnGotPoints;
    }

    private void OnGameStateLoaded(GameState toState, GameState lastState)
    {
        if (toState == GameState.IN_GAME)
            if (lastState == GameState.MET_ALIEN || lastState == GameState.GOT_ITEM)
                if (m_actionQueue.Count > 0)
                    m_actionQueue.Dequeue()();
    }

    private void OnViewActivated(View view)
    {
        if (view == View.GAME)
            if (m_actionQueue.Count > 0)
                m_actionQueue.Dequeue()();
    }

    private void OnLevelChange(Level level)
    {
        // queue pop up for returning to main screen
        m_actionQueue.Enqueue(
            () =>
            {
                LevelCanvasManager lcm = Instantiate(levelCanvasManagerPrefab);
                lcm.Setup(m_undisplayedPointsEvents);
                m_undisplayedPointsEvents.Clear();
            }
        );
    }

    private void OnGotPoints(PointEvent e)
    {
        // queue points event to be shown later 
        m_undisplayedPointsEvents.Enqueue(e);

        switch (e)
        {
            case PointEvent.MET_ALIEN:
            case PointEvent.GAVE_ALIEN_ITEM:
                m_actionQueue.Enqueue(ShowLevelUpPanel);
                break;

            case PointEvent.GOT_ITEM:
                ShowLevelUpPanel();
                break;
        }
    }

    private void ShowLevelUpPanel()
    {
        LevelCanvasManager lcm = Instantiate(levelCanvasManagerPrefab);
        lcm.Setup(m_undisplayedPointsEvents);
        m_undisplayedPointsEvents.Clear();
    }
}