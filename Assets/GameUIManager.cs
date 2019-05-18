using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class GameUIManager : MonoBehaviour {

    [SerializeField] MyButton playOrHomeButton, statsButton, scheduleButton;

    [SerializeField] Animator animator;

    public delegate void GameUIEvent(View view);
    public static event GameUIEvent OnViewButton;

    private void Awake()
    {
        playOrHomeButton.OnClick += GoGameOrHome;
        statsButton.OnClick += GoToStatsView;
        scheduleButton.OnClick += GoToScheduleView;
    }

    private void OnEnable()
    {
        DeviceLocationManager.OnLocationServices += OnLocationServiceUpdate;
    }

    private void OnDisable()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServiceUpdate;
    }

    private void OnDestroy()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServiceUpdate;
    }

    private void OnLocationServiceUpdate(bool enabled)
    {
        animator.SetBool("Show Game UI", enabled);
    }

    private void GoGameOrHome()
    {
        OnViewButton?.Invoke(View.INVENTORY);
    }

    private void GoToStatsView()
    {
        OnViewButton?.Invoke(View.FRIENDS);
    }

    private void GoToScheduleView()
    {
        OnViewButton?.Invoke(View.SCHEDULE);
    }
}
