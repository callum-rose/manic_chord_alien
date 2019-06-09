using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] bool forceTutorial;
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

    private void GameStateManager_OnStateChange(GameState state, GameState lastState)
    {
        if (state != GameState.IN_GAME)
            return;

#if UNITY_EDITOR
        if (!forceTutorial)
        {
#endif
            if (StatsManager.Instance.PlayCount > 1)
            {
                Destroy(gameObject);
                return;
            }
#if UNITY_EDITOR
        }
#endif

        // start tutorial
        Tutorial_0();
    }

    private void Tutorial_0()
    {
        MessageManager.Instance.Show(
            "Hi! And welcome! Your world is full of hidden aliens. Many have gathered here this weekend...", 
            "Interesting!", 
            firstButtonAction: Tutorial_1
        );
    }

    private void Tutorial_1()
    {
        MessageManager.Instance.Show(
            "This app will help you to see them! Walk around and you'll run into some!",
            "Neat!",
            firstButtonAction: Tutorial_2
        );
    }

    private void Tutorial_2()
    {
        MessageManager.Instance.Show(
            "We want these aliens to be our friends! Perhaps they will like us more if we give them presents!",
            "Woo!",
            firstButtonAction: Tutorial_3
        );
    }

    private void Tutorial_3()
    {
        MessageManager.Instance.Show(
            "We can't guarantee aliens won't appear in places that you human shouldn't be! Will you make sure to mind your surroundings?",
            "I will!",
            firstButtonAction: () => Destroy(gameObject)
        );
    }
}
