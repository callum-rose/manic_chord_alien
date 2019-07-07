using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;
using TMPro;
using CustomExtensions;

public class GameUIManager : MonoBehaviour {

    [SerializeField] MyButton aliensButton, inventoryButton, scheduleButton, settingsButton;
    [SerializeField] TextButton startButton;
    [SerializeField] TextMeshProUGUI levelText;

    [SerializeField] Animator animator;

    public delegate void GameUIEvent(View view);
    public static event GameUIEvent OnViewButton;

    public bool m_cachedAnimatorInGame, m_cachedAnimatorShowStartButton;

    private void Awake()
    {
        aliensButton.OnClick += GoToFriends;
        inventoryButton.OnClick += GoToInventory;
        scheduleButton.OnClick += GoToScheduleView;
        settingsButton.OnClick += SettingsButton_OnClick;

        startButton.OnClick += StartGame;

        // events
        GameStateManager.OnStateChange += OnStateChange;
        StatsManager.OnLevelChange += OnLevelChange;
        InventoryManager.OnGotItem += OnGotItem;
    }

    private void Start()
    {
        (startButton.transform as RectTransform).anchoredPosition = (startButton.transform as RectTransform).anchoredPosition.SetX(-Screen.width);
    }

    private void OnEnable()
    {
        levelText.text = StatsManager.Instance?.CurrentLevel.Number.ToString() ?? "X";

        animator.SetBool("In Game", m_cachedAnimatorInGame);
        animator.SetBool("Show Start Button", m_cachedAnimatorShowStartButton);
    }

    private void OnDisable()
    {

    }

    private void OnDestroy()
    {
        GameStateManager.OnStateChange -= OnStateChange;
        StatsManager.OnLevelChange -= OnLevelChange;
        InventoryManager.OnGotItem -= OnGotItem;
    }

    private void OnLocationServiceUpdate(bool enabled)
    {
    }

    private void StartGame()
    {
        OnViewButton?.Invoke(View.GAME);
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
        switch(state)
        {
            case GameState.PRE_GAME_GOT_NETWORK:
                animator.SetBool("Show Start Button", true);
                break;

            default:
                animator.SetBool("Show Start Button", false);
                break;
        }

        switch (state)
        {
            case GameState.PRE_GAME_GOT_NETWORK:
            case GameState.PRE_GAME_WAITING_FOR_NETWORK:
                animator.SetBool("In Game", false);
                break;

            default:
                animator.SetBool("In Game", true);
                break;
        }

        // wobble ui buttons
        switch (lastState)
        {
            case GameState.VIEWING_FRIENDS:
                aliensButton.transform.DOPunchScale(Vector3.one * 0.25f, 1);
                break;

            case GameState.VIEWING_INVENTORY:
                inventoryButton.transform.DOPunchScale(Vector3.one * 0.25f, 1);
                break;

            case GameState.VIEWING_SCHEDULE:
                scheduleButton.transform.DOPunchScale(Vector3.one * 0.25f, 1);
                break;
        }
    }

    private void OnLevelChange(Level level)
    {
        levelText.text = level.Number.ToString();
    }

    private void OnGotItem(Item item)
    {
        inventoryButton.transform.DOPunchScale(Vector3.one * 0.25f, 1);
    }
}
