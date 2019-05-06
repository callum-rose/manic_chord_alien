using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class ProgressBar : MonoBehaviour
{
    [Range(0, 1)] public float progress;

    [Space]

    [SerializeField] RectTransform progressBar;

    public void SetProgress(float progress)
    {
        this.progress = progress;

        UpdateBar();
    }

    public void SetProgress(float progress, float lowerBound, float upperBound)
    {
        SetProgress((progress - lowerBound) / (upperBound - lowerBound));
    }

    private void OnValidate()
    {
        UpdateBar();
    }

    private void UpdateBar()
    {
        progressBar.localScale = new Vector3(progress, 1);
    }
}
