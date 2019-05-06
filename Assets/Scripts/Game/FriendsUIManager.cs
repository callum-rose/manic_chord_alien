using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;
using TMPro;

public class FriendsUIManager : MonoBehaviour
{
    [Header("Level")]

    [SerializeField] TextMeshProUGUI currentLevelText;
    [SerializeField] TextMeshProUGUI currentLevelNumText;
    [SerializeField] TextMeshProUGUI pointsToText;
    [SerializeField] ProgressBar progressBar;

    [Header("Aliens Met")]

    [SerializeField] AlienCard alienCardPrefab;
    [SerializeField] RectTransform alienCardContainer;
    [SerializeField] TextMeshProUGUI noFriendsText;

    public void Init()
    {
        SetupLevel();

        SetupMetAliens();
    }

    private void SetupLevel()
    {
        currentLevelText.text = StatsManager.Instance.CurrentLevel.Name;

        currentLevelNumText.text = StatsManager.Instance.CurrentLevelNum.ToString();

        pointsToText.text = string.Format(
            "You need {0} points to be a {1}",
            StatsManager.Instance.GetPointsToNextLevel(),
            StatsManager.Instance.NextLevel.Name
        );

        progressBar.SetProgress(
            StatsManager.Instance.TotalPoints,
            StatsManager.Instance.CurrentLevel.Points,
            StatsManager.Instance.NextLevel.Points
        );
    }

    private void SetupMetAliens()
    {
        alienCardContainer.DestroyAllChildren();

        List<Alien> aliens = AlienMeetManager.Instance.GetAllAliensMet();

        if (aliens.Count == 0)
        {
            noFriendsText.gameObject.SetActive(true);
            alienCardContainer.gameObject.SetActive(false);
            return;
        }

        foreach (Alien a in aliens)
        {
            AlienCard newCard = Instantiate(alienCardPrefab, alienCardContainer);
            newCard.Setup(a);
        }
    }
}
