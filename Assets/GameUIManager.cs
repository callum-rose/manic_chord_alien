using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class GameUIManager : MonoBehaviour {

    [SerializeField] MyButton playOrHomeButton, statsButton, scheduleButton;

    [SerializeField] Animator animator;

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
        ViewManager.Instance.ShowView(View.INVENTORY);
    }

    private void GoToStatsView()
    {
        ViewManager.Instance.ShowView(View.FRIENDS);
    }

    private void GoToScheduleView()
    {
        ViewManager.Instance.ShowView(View.SCHEDULE);
    }
}
