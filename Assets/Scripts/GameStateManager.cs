using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class GameStateManager : Singleton<GameStateManager>
{
    public delegate void GameStateChangeEvent(GameState state, GameState lastState);
    public static event GameStateChangeEvent OnStateChange;

    public delegate void GameStateLoadedEvent(GameState state);
    public static event GameStateLoadedEvent OnGameStateLoaded;

    public GameState CurrentState => m_prevStates.Count > 0 ? m_prevStates.Peek() : GameState.NONE;

    private Stack<GameState> m_prevStates = new Stack<GameState>();

    private GameState m_loadingGameState;

    public readonly Dictionary<GameState, View> m_gameStateAssociatedViewDict = new Dictionary<GameState, View>
    {
        { GameState.PRE_GAME_WAITING_FOR_NETWORK, View.GAME },
        { GameState.PRE_GAME_GOT_NETWORK, View.GAME },
        { GameState.IN_GAME, View.GAME },
        { GameState.MET_ALIEN, View.ALIEN },
        { GameState.GOT_ITEM, View.GAME },
        { GameState.VIEWING_FRIENDS, View.FRIENDS },
        { GameState.VIEWING_ALIEN, View.ALIEN },
        { GameState.VIEWING_INVENTORY, View.INVENTORY },
        { GameState.VIEWING_SCHEDULE, View.SCHEDULE },
        { GameState.IN_SETTINGS, View.SETTINGS }
    };

    private ViewPassThroughData m_toViewData;

    private void Start()
    {
        SetState(GameState.PRE_GAME_WAITING_FOR_NETWORK);
    }

    private void OnEnable()
    {
        DeviceLocationManager.OnLocationServices += DeviceLocationManager_OnLocationServices;
        AlienMeetManager.OnMetAlien += OnMetAlien;
        //InventoryManager.OnGotItem += OnGotItem;
        AlienCard.OnCardPress += OnAlienCardPressed;
        GameUIManager.OnViewButton += OnGameUIButtonPressed;
        ViewManager.OnViewLoaded += OnViewLoaded;
    }

    private void OnDisable()
    {
        DeviceLocationManager.OnLocationServices -= DeviceLocationManager_OnLocationServices;
        AlienMeetManager.OnMetAlien -= OnMetAlien;
        //InventoryManager.OnGotItem -= OnGotItem;
        AlienCard.OnCardPress -= OnAlienCardPressed;
        GameUIManager.OnViewButton -= OnGameUIButtonPressed;
        ViewManager.OnViewLoaded -= OnViewLoaded;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        DeviceLocationManager.OnLocationServices -= DeviceLocationManager_OnLocationServices;
        AlienMeetManager.OnMetAlien -= OnMetAlien;
        //InventoryManager.OnGotItem -= OnGotItem;
        AlienCard.OnCardPress -= OnAlienCardPressed;
        GameUIManager.OnViewButton -= OnGameUIButtonPressed;
        ViewManager.OnViewLoaded -= OnViewLoaded;
    }

//    private void Update()
//    {
//#if UNITY_ANDROID
//        if (Input.GetKeyDown(KeyCode.Escape))
//            BackState();
//#endif
//    }

    private void DeviceLocationManager_OnLocationServices(bool enabled)
    {
        if (enabled)
            SetState(GameState.PRE_GAME_GOT_NETWORK);
        else
            SetState(GameState.PRE_GAME_WAITING_FOR_NETWORK);
    }

    public void SetState(GameState newState)
    {
        GameState prevState = GameState.NONE;
        if (m_prevStates.Count > 0)
            prevState = m_prevStates.Peek();

        m_prevStates.Push(newState);

        m_loadingGameState = newState;

        Action action = () =>
        {
            OnStateChange?.Invoke(newState, prevState);

            View requiredView = m_gameStateAssociatedViewDict[newState];
            if (ViewManager.Instance.CurrentView == requiredView)
            {
                // no view change required
                OnGameStateLoaded(m_prevStates.Peek());
                return;
            }

            ViewManager.Instance.ShowView(requiredView, m_toViewData);
        };

        TransitionManager.Instance?.Go(action);
    }

    public void BackState()
    {
        if (m_prevStates.Count <= 1)
            return;

        // remove current state
        GameState prevState = m_prevStates.Pop();
        GameState toState = m_prevStates.Peek();

        m_loadingGameState = toState;

        Action action = () =>
        {
            OnStateChange?.Invoke(toState, prevState);

            View requiredView = m_gameStateAssociatedViewDict[toState];
            if (ViewManager.Instance.CurrentView == requiredView)
            {
                // no view change required
                OnGameStateLoaded(m_prevStates.Peek());
                return;
            }

            ViewManager.Instance.BackView();
        };

        TransitionManager.Instance.Go(action);
    }

    private void OnMetAlien(AlienObj alien)
    {
        m_toViewData = new AlienPassThroughData
        {
            alien = alien.DataObject,
            viewEnteredFrom = ViewManager.Instance.CurrentView
        };

        SetState(GameState.MET_ALIEN);
    }

    //private void OnGotItem(Item item)
    //{
    //    m_toViewData = new InventoryPassThroughData
    //    {
    //        item = item
    //    };

    //    SetState(GameState.GOT_ITEM);
    //}

    private void OnAlienCardPressed(Alien alien)
    {
        m_toViewData = new AlienPassThroughData
        {
            alien = alien,
            viewEnteredFrom = ViewManager.Instance.CurrentView
        };

        SetState(GameState.VIEWING_ALIEN);
    }

    private void OnGameUIButtonPressed(View view)
    {
        switch (view)
        {
            case View.FRIENDS:
                SetState(GameState.VIEWING_FRIENDS);
                return;
            case View.INVENTORY:
                SetState(GameState.VIEWING_INVENTORY);
                return;
            case View.SCHEDULE:
                SetState(GameState.VIEWING_SCHEDULE);
                return;
            case View.SETTINGS:
                SetState(GameState.IN_SETTINGS);
                return;
            case View.GAME:
                SetState(GameState.IN_GAME);
                return;
        }
    }

    private void OnViewLoaded(View view)
    {
        OnGameStateLoaded(m_prevStates.Peek());
    }
}

public enum GameState
{
    NONE,
    PRE_GAME_WAITING_FOR_NETWORK, PRE_GAME_GOT_NETWORK, IN_GAME,
    MET_ALIEN, GOT_ITEM,
    VIEWING_FRIENDS, VIEWING_ALIEN,
    VIEWING_INVENTORY,
    VIEWING_SCHEDULE,
    IN_SETTINGS
}
