using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Utils;
using System;

public class StatsManager : Singleton<StatsManager>
{
    public delegate void LevelEvent(Level level);
    public static LevelEvent OnLevelChange;

    public delegate void PointsEvent(PointEvent e);
    public static PointsEvent OnGotPoints;

    private Queue<ScoreData> m_pointsToAnimateQueue = new Queue<ScoreData>();

#if UNITY_EDITOR
    [SerializeField] int fakeScore;

    private void OnValidate()
    {
        if (fakeScore > -1)
        {
            TotalPoints = fakeScore;
            SavePoints();
        }
    }
#endif

    public int TotalPoints { get; private set; }

    public int PlayCount { get; private set; }

    private Level m_storedCurrentLevel;

    private readonly Dictionary<PointEvent, int> m_event2PointsDict = new Dictionary<PointEvent, int>
    {
        { PointEvent.MET_ALIEN, 100 },
        { PointEvent.GOT_ITEM, 50 },
        { PointEvent.GAVE_ALIEN_ITEM, 50 }
    };

    private readonly List<Level> m_levels = new List<Level>
    {
        new Level { Number = 0, Name = "Rookie", Points = 0 },
        new Level { Number = 1, Name = "Amateur UFOlogist", Points = 100 },
        new Level { Number = 2, Name = "Martian Enthusiast", Points = 300 },
        new Level { Number = 3, Name = "Alien Authority", Points = 600 },
        new Level { Number = 4, Name = "‘Out Of This World’ Whizz-Kid", Points = 1000 },
        new Level { Number = 5, Name = "Space Specialist", Points = 1500 },
        new Level { Number = 6, Name = "Extraterrestrial Expert", Points = 2100 }
    };

    public Level CurrentLevel => m_levels.LastOrDefault(l => l.Points <= TotalPoints);

    public Level NextLevel => m_levels.FirstOrDefault(l => l.Points > TotalPoints);

    public int CurrentLevelNum => CurrentLevel.Number;

    public bool IsAtMaxLevel => TotalPoints >= m_levels.Last().Points;

    public int GetPointsToNextLevel()
    {
        return NextLevel.Points - TotalPoints;
    }

    private void Awake()
    {
        TotalPoints = PlayerPrefs.GetInt("Points", 0);
        m_storedCurrentLevel = CurrentLevel;

        PlayCount = PlayerPrefs.GetInt("Play Count", 0) + 1;
        PlayerPrefs.SetInt("Play Count", PlayCount);
    }

    private void OnEnable()
    {
        AlienMeetManager.OnMetAlien += OnMetAlien;
        AlienItemManager.OnAlienGotItem += OnAlienGotItem;
        InventoryManager.OnGotItem += OnGotItem;
        GameStateManager.OnGameStateLoaded += OnGameStateLoad;
    }

    private void OnDisable()
    {
        AlienMeetManager.OnMetAlien -= OnMetAlien;
        AlienItemManager.OnAlienGotItem -= OnAlienGotItem;
        InventoryManager.OnGotItem -= OnGotItem;
        GameStateManager.OnGameStateLoaded -= OnGameStateLoad;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        AlienMeetManager.OnMetAlien -= OnMetAlien;
        AlienItemManager.OnAlienGotItem -= OnAlienGotItem;
        InventoryManager.OnGotItem -= OnGotItem;
        GameStateManager.OnGameStateLoaded -= OnGameStateLoad;
    }

    public int GetPointsForEvent(PointEvent e)
    {
        return m_event2PointsDict[e];
    }

    private void OnMetAlien(AlienObj alien)
    {
        OnPointsEvent(PointEvent.MET_ALIEN);

        //ScoreData data = new ScoreData
        //{
        //    pointsEvent = PointsEvent.MET_ALIEN,
        //    transformPos = alien.transform.position
        //};

        //m_pointsToAnimateQueue.Enqueue(data);
    }

    private void OnAlienGotItem(Alien alien)
    {
        OnPointsEvent(PointEvent.GAVE_ALIEN_ITEM);
    }

    private void OnGotItem(Item item)
    {
        OnPointsEvent(PointEvent.GOT_ITEM);
    }

    private void OnPointsEvent(PointEvent e)
    {
        TotalPoints += m_event2PointsDict[e];

        OnGotPoints?.Invoke(e);

        SavePoints();

        CheckLevel();
    }

    private void SavePoints()
    {
        PlayerPrefs.SetInt("Points", TotalPoints);
    }

    private void CheckLevel()
    {
        if (m_storedCurrentLevel != CurrentLevel)
        {
            // gone up a level
            m_storedCurrentLevel = CurrentLevel;

            OnLevelChange?.Invoke(CurrentLevel);

            LogUtil.Write("Gone up to level: " + CurrentLevel.Name);
        }
    }

    private void OnGameStateLoad(GameState state)
    {
        if (state != GameState.IN_GAME)
            return;

        StartCoroutine(AnimateQueuedScoresRoutine());
    }

    private IEnumerator AnimateQueuedScoresRoutine()
    {
        while (m_pointsToAnimateQueue.Count > 0)
        {
            ScoreData score = m_pointsToAnimateQueue.Dequeue();

            PointsCanvas.Instance.ShowScore(
                m_event2PointsDict[score.pointsEvent],
                score.transformPos
            );

            yield return new WaitForSeconds(1);
        }
    }

    private struct ScoreData
    {
        public PointEvent pointsEvent;
        public Vector3 transformPos;
    }
}

public struct Level : IEquatable<Level>
{
    public int Number { get; set; }
    public string Name { get; set; }
    public int Points { get; set; }

    public override bool Equals(object obj)
    {
        return obj is Level && Equals((Level)obj);
    }

    public bool Equals(Level other)
    {
        return Name == other.Name &&
               Points == other.Points;
    }

    public static bool operator ==(Level level1, Level level2)
    {
        return level1.Equals(level2);
    }

    public static bool operator !=(Level level1, Level level2)
    {
        return !(level1 == level2);
    }
}

public enum PointEvent
{
    MET_ALIEN, GOT_ITEM, GAVE_ALIEN_ITEM
}