using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelMapManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI levelNameText;

    private void Start()
    {
        levelNameText.text = StatsManager.Instance.CurrentLevel.Name;
    }
}
