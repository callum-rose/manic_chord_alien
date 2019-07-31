using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using DG.Tweening;

public class MessageCanvasManager : MonoBehaviour
{
    [SerializeField] RectTransform container;
    [SerializeField] TextMeshProUGUI messageText;
    [SerializeField] TextButton button0;
    [SerializeField] TextButton button1;
    [SerializeField] ClickShield clickShield;

    //public delegate void MessageEvent();
    //public event MessageEvent OnHidden;

    private void Awake()
    {
        container.anchoredPosition = new Vector2(0, -Screen.height);
    }

    public void SetupAndShow(string message, string button0Message, string button1Message, Action button1Action = null, Action button0Action = null)
    {
        messageText.text = message;

        button0.Text = button0Message;
        button1.Text = button1Message;

        button0.ClearClickListeners();
        button1.ClearClickListeners();

        button0.OnClick += () => button0Action?.Invoke();
        button1.OnClick += () => button1Action?.Invoke();

        // add default listeners
        button0.OnClick += Hide;
        button1.OnClick += Hide;

        // hide or show this button
        button1.gameObject.SetActive(!string.IsNullOrEmpty(button1Message));

        Show();
    }

    public void SetupAndShow(string message, string button0Message, Action button0Action = null)
    {
        messageText.text = message;

        button0.Text = button0Message;

        button0.ClearClickListeners();
        button1.ClearClickListeners();

        button0.OnClick += () => button0Action?.Invoke();

        // add default listeners
        button0.OnClick += Hide;
        button1.OnClick += Hide;

        // hide or show this button
        button1.gameObject.SetActive(false);

        Show();
    }

    public void SetupAndShow(string message)
    {
        SetupAndShow(message, "Okay");
    }

    public void Show()
    {
        clickShield.Show();

        container.DOAnchorPosY(0, 0.5f).SetEase(Ease.OutCubic);
    }

    public void Hide()
    {
        clickShield.Hide();

        container.DOAnchorPosY(Screen.height, 0.5f)
            .SetEase(Ease.InCubic)
            .OnComplete(() => Destroy(gameObject));
    }
}
