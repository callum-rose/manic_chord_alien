using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreGameMessageManager : MonoBehaviour
{
    private bool m_shown;

    private void Awake()
    {
        GameStateManager.OnStateChange += GameStateManager_OnStateChange;
    }

    private void GameStateManager_OnStateChange(GameState state, GameState lastState)
    {
        if (m_shown)
            return;

        if (state == GameState.IN_GAME)
        {
            if (StatsManager.Instance.PlayCount > 0)
            {
                MessageManager.Instance.Show("Remember to mind your surroundings as you walk around the festival!", "I will");
                m_shown = true;
            }
        }
    }
}
