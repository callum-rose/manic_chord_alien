using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;
using TMPro;

public class GameUIManager : MonoBehaviour {

    [SerializeField] MyButton aliensButton, inventoryButton, scheduleButton, settingsButton;
    [SerializeField] TextMeshProUGUI levelText;

    [SerializeField] Animator animator;

    public delegate void GameUIEvent(View view);
    public static event GameUIEvent OnViewButton;

    private void Awake()
    {
        aliensButton.OnClick += GoToFriends;
        inventoryButton.OnClick += GoToInventory;
        scheduleButton.OnClick += GoToScheduleView;
        settingsButton.OnClick += SettingsButton_OnClick;
    }

    private void OnEnable()
    {
        DeviceLocationManager.OnLocationServices += OnLocationServiceUpdate;
        GameStateManager.OnStateChange += OnStateChange;
        StatsManager.OnLevelChange += OnLevelChange;
        InventoryManager.OnGotItem += OnGotItem;

        levelText.text = StatsManager.Instance?.CurrentLevel.Number.ToString() ?? "X";
    }

    private void OnDisable()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServiceUpdate;
        GameStateManager.OnStateChange -= OnStateChange;
        StatsManager.OnLevelChange -= OnLevelChange;
        InventoryManager.OnGotItem -= OnGotItem;
    }

    private void OnDestroy()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServiceUpdate;
        GameStateManager.OnStateChange -= OnStateChange;
        StatsManager.OnLevelChange -= OnLevelChange;
        InventoryManager.OnGotItem -= OnGotItem;
    }

    private void OnLocationServiceUpdate(bool enabled)
    {
        animator.SetBool("in_game", enabled);
    }

    private void GoToInventory()
    {
        OnViewButton?.Invoke(View.INVENTORY);
    }

    private void GoToFriends()
    {
        OnViewButton?.Invoke(View.FRIENDS);
    }

    private void GoToScheduleView()
    {
        OnViewButton?.Invoke(View.SCHEDULE);
    }

    private void SettingsButton_OnClick()
    {
        OnViewButton?.Invoke(View.SETTINGS);
    }

    private void OnStateChange(GameState state, GameState lastState)
    {
        switch (lastState)
        {
            case GameState.VIEWING_FRIENDS:
                aliensButton.transform.localScale = Vector3.one * 1.2f;
                aliensButton.transform.DOScale(1, 0.25f).From();
                break;

            case GameState.VIEWING_INVENTORY:
                inventoryButton.transform.localScale = Vector3.one * 1.2f;
                inventoryButton.transform.DOScale(1, 0.25f).From();
                break;

            case GameState.VIEWING_SCHEDULE:
                scheduleButton.transform.localScale = Vector3.one * 1.2f;
                scheduleButton.transform.DOScale(1, 0.25f).From();
                break;
        }
    }

    private void OnLevelChange(Level level)
    {
        levelText.text = level.Number.ToString();
    }

    private void OnGotItem(Item item)
    {
        inventoryButton.transform.DOPunchScale(Vector3.one * 0.5f, 1);
    }
}
