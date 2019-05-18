using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NavBarManager : MonoBehaviour
{
    [SerializeField] TextButton backButton;
    [SerializeField] TextButton nextButton;
    [SerializeField] TextMeshProUGUI titleText;

    private void OnEnable()
    {
        backButton.OnClick += OnBackButton;
        nextButton.OnClick += OnNextButton;
    }

    private void OnDisable()
    {
        backButton.OnClick -= OnBackButton;
        nextButton.OnClick -= OnNextButton;
    }

    private void OnDestroy()
    {
        backButton.OnClick -= OnBackButton;
        nextButton.OnClick -= OnNextButton;
    }

    public void SetTitle(string title)
    {
        titleText.text = title;
    }

    private void OnBackButton()
    {
        ViewManager.Instance.BackView();
    }

    private void OnNextButton()
    {
        ViewManager.Instance.BackView();
    }
}
