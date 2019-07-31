using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] bool forceTutorial;
#endif

    public bool HasCompletedTutorial { get; private set; }

    private const string m_completedTutorialPrefKey = "Has Completed Tutorial";

    private void Awake()
    {
        HasCompletedTutorial = PlayerPrefs.GetInt(m_completedTutorialPrefKey, 0) == 1;
    }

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
            $"Welcome alien trackers to this SFS extra-terrestrial finder! Your world is full of hidden aliens, and many have gathered here at {GameDataManager.Instance.Data.festivalName}!", 
            "Interesting!", 
            firstButtonAction: Tutorial_1
        );
    }

    private void Tutorial_1()
    {
        MessageManager.Instance.Show(
            "The more alien's you befriend the more points you receive!",
            "Neat!",
            firstButtonAction: Tutorial_2
        );
    }

    private void Tutorial_2()
    {
        MessageManager.Instance.Show(
            "You start your journey as an 'Amateur Ufologist', but with sharp eyes and careful creeping you are sure to quickly advance!",
            "Woo!",
            firstButtonAction: Tutorial_3
        );
    }

    private void Tutorial_3()
    {
        MessageManager.Instance.Show(
            "Watch out for random objects which can be kept in your gift store and offered to aliens in return for extra points!",
            "So Generous!",
            firstButtonAction: Tutorial_4
        );
    }

    private void Tutorial_4()
    {
        MessageManager.Instance.Show(
            "We can't guarantee aliens won't appear in places that you human shouldn't be! Will you make sure to mind your surroundings?",
            "I will! Let's go!",
            firstButtonAction: () =>
            {
                Destroy(gameObject);
                HasCompletedTutorial = true;
                PlayerPrefs.SetInt(m_completedTutorialPrefKey, 1);
            }
        );
    }

    private void Tutorial_5()
    {
        MessageManager.Instance.Show(
            "Well what are you waiting for? Off you go and see what you can discover!",
            "Let's Go!",
            firstButtonAction: () =>
            {
                Destroy(gameObject);
                HasCompletedTutorial = true;
                PlayerPrefs.SetInt(m_completedTutorialPrefKey, 1);
            }
        );
    }
}
