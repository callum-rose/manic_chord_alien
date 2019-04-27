using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class GameUIManager : MonoBehaviour {

    [SerializeField] Button button0, button1, button2;

    [SerializeField] Animator animator;

    private void Awake()
    {
        button0.onClick.AddListener(() => UIManager.Instance.ShowView(
            View.EVENT_INFO,
            new EventInfoPassThroughData
            {
                festEvent = new FestEvent(
                    "Test",
                    DateTime.Now,
                    new TimeSpan(2, 0, 0),
                    2,
                    "Blah",
                    "http://test.com"
                )
            }
        ));

        button1.onClick.AddListener(() => UIManager.Instance.ShowView(View.FRIENDS));
        button2.onClick.AddListener(() => UIManager.Instance.ShowView(View.SCHEDULE));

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
}
