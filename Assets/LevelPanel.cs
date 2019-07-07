using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI currentLevelText;
    [SerializeField] TextMeshProUGUI currentLevelNumText;
    [SerializeField] TextMeshProUGUI pointsToText;
    [SerializeField] ProgressBar progressBar;

    public void OnEnable()
    {
        progressBar.SetProgress(0);
    }

    public void Init()
    {
        currentLevelText.text = StatsManager.Instance.CurrentLevel.Name;

        currentLevelNumText.text = string.Format("<size=100>Lvl </size>{0}",
            StatsManager.Instance.CurrentLevelNum
        );

        if (StatsManager.Instance.IsAtMaxLevel)
        {
            pointsToText.text = "You're at the highest possible level! Congrats!";
        }
        else
        {
            pointsToText.text = string.Format(
                "You need {0} points to be a {1}",
                StatsManager.Instance.GetPointsToNextLevel(),
                StatsManager.Instance.NextLevel.Name
            );
        }

        if (StatsManager.Instance.IsAtMaxLevel)
        {
            progressBar.gameObject.SetActive(false);
            return;
        }

        progressBar.SetProgress(
            StatsManager.Instance.TotalPoints,
            StatsManager.Instance.CurrentLevel.Points,
            StatsManager.Instance.NextLevel.Points,
            1
        );
    }
}
