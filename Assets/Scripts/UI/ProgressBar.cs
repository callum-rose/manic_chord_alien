using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[ExecuteInEditMode]
public class ProgressBar : MonoBehaviour
{
    [Range(0, 1)] public float progress;

    [Space]

    [SerializeField] RectTransform progressBar;

    public void SetProgress(float progress)
    {
        this.progress = progress;

        progressBar.localScale = new Vector3(progress, 1);
    }

    public void SetProgress(float progress, float lowerBound, float upperBound)
    {
        SetProgress((progress - lowerBound) / (upperBound - lowerBound));
    }

    public void SetProgress(float progress, float duration)
    {
        this.progress = progress;

        progressBar.DOScaleX(progress, duration);
    }

    public void SetProgress(float progress, float lowerBound, float upperBound, float duration)
    {
        SetProgress((progress - lowerBound) / (upperBound - lowerBound), duration);
    }
}
