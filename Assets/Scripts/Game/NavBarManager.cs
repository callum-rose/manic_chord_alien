using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NavBarManager : MonoBehaviour
{
    [SerializeField] TextButton backButton;
    [SerializeField] TextMeshProUGUI titleText;

    private void OnEnable()
    {
        backButton.OnClick += OnBackButton;
    }

    private void OnDisable()
    {
        backButton.OnClick -= OnBackButton;
    }

    private void OnDestroy()
    {
        backButton.OnClick -= OnBackButton;
    }

    public void SetTitle(string title)
    {
        titleText.text = title;
    }

    private void OnBackButton()
    {
        GameStateManager.Instance.BackState();
    }
}
