using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : Singleton<GameStateManager>
{
    public GameState m_currentState;

    public delegate void GameStateEvent(GameState state);
    public event GameStateEvent OnStateChange;

    public readonly Dictionary<GameState, View> m_gameStateAssociatedViewDict = new Dictionary<GameState, View>
    {
        { GameState.PRE_GAME, View.GAME },
        { GameState.MAIN, View.GAME },
        { GameState.MET_ALIEN, View.ALIEN },
        { GameState.GOT_ITEM, View.INVENTORY },
        { GameState.VIEWING_FRIENDS, View.FRIENDS },
        { GameState.VIEWING_ALIEN, View.ALIEN },
        { GameState.VIEWING_INVENTORY, View.INVENTORY },
        { GameState.VIEWING_SCHEDULE, View.SCHEDULE },
    };

    private ViewPassThroughData m_toViewData;

    private void Start()
    {
        SetState(GameState.PRE_GAME);
    }

    private void OnEnable()
    {
        DeviceLocationManager.OnLocationServices += DeviceLocationManager_OnLocationServices;
        AlienMeetManager.OnMetAlien += OnMetAlien;
        InventoryManager.OnGotItem += OnGotItem;
        AlienCard.OnCardPress += OnAlienCardPressed;
        GameUIManager.OnViewButton += OnGameUIButtonPressed;
    }

    private void OnDisable()
    {
        DeviceLocationManager.OnLocationServices -= DeviceLocationManager_OnLocationServices;
        AlienMeetManager.OnMetAlien -= OnMetAlien;
        InventoryManager.OnGotItem -= OnGotItem;
        AlienCard.OnCardPress -= OnAlienCardPressed;
        GameUIManager.OnViewButton -= OnGameUIButtonPressed;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        DeviceLocationManager.OnLocationServices -= DeviceLocationManager_OnLocationServices;
        AlienMeetManager.OnMetAlien -= OnMetAlien;
        InventoryManager.OnGotItem -= OnGotItem;
        AlienCard.OnCardPress -= OnAlienCardPressed;
        GameUIManager.OnViewButton -= OnGameUIButtonPressed;
    }

    private void DeviceLocationManager_OnLocationServices(bool enabled)
    {
        if (enabled)
            SetState(GameState.MAIN);
        else
            SetState(GameState.PRE_GAME);
    }

    //private void OnValidate()
    //{
    //    if (Application.isPlaying)
    //        SetState(m_currentState);
    //}

    private void SetState(GameState newState)
    {
        void Action()
        {
            m_currentState = newState;

            OnStateChange?.Invoke(m_currentState);

            View requiredView = m_gameStateAssociatedViewDict[newState];
            if (ViewManager.Instance.CurrentView == requiredView)
                // no view change required
                return;

            ViewManager.Instance.ShowView(requiredView, m_toViewData);
        }

        TransitionManager.Instance.Go(Action);
    }

    private void OnMetAlien(Alien alien)
    {
        m_toViewData = new AlienPassThroughData
        {
            alien = alien,
            viewEnteredFrom = ViewManager.Instance.CurrentView
        };

        SetState(GameState.MET_ALIEN);
    }

    private void OnGotItem(Item item)
    {
        m_toViewData = new InventoryPassThroughData
        {
            item = item
        };

        SetState(GameState.GOT_ITEM);
    }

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
        }
    }

}

public enum GameState
{
    PRE_GAME, MAIN,
    MET_ALIEN, GOT_ITEM,
    VIEWING_FRIENDS, VIEWING_ALIEN,
    VIEWING_INVENTORY,
    VIEWING_SCHEDULE
}
