using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using CustomExtensions;

public class ClickShield : MonoBehaviour
{
    [SerializeField] Image raycastImage;

    public void Show()
    {
        gameObject.SetActive(true);
        raycastImage.DOColor(Color.black.SetAlpha(0.1f), 0.25f);
    }

    public void Hide()
    {
        raycastImage.DOColor(Color.black.SetAlpha(0f), 0.25f)
            .OnComplete(() => gameObject.SetActive(false));
    }
}
