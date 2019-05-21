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

    private Level m_storedCurrentLevel;

    private readonly Dictionary<PointsEvent, int> m_event2PointsDict = new Dictionary<PointsEvent, int>
    {
        { PointsEvent.MET_ALIEN, 100 },
        { PointsEvent.GOT_ITEM, 50 }
    };

    private readonly List<Level> m_levels = new List<Level>
    {
        new Level { Number = 1, Name = "Amateur UFOlogist", Points = 0 },
        new Level { Number = 2, Name = "Martian Enthusiast", Points = 100 },
        new Level { Number = 3, Name = "Alien Authority", Points = 300 },
        new Level { Number = 4, Name = "‘Out Of This World’ Whizz-Kid", Points = 700 },
        new Level { Number = 5, Name = "Space Specialist", Points = 1200 },
        new Level { Number = 6, Name = "Extraterrestrial Expert", Points = 1800 }
    };

    public Level CurrentLevel => m_levels.LastOrDefault(l => l.Points <= TotalPoints);

    public Level NextLevel => m_levels.FirstOrDefault(l => l.Points > TotalPoints);

    public int CurrentLevelNum => CurrentLevel.Number;

    public int GetPointsToNextLevel()
    {
        return NextLevel.Points - TotalPoints;
    }

    private void Awake()
    {
        TotalPoints = PlayerPrefs.GetInt("Points", 0);
        m_storedCurrentLevel = CurrentLevel;
    }

    private void OnEnable()
    {
        AlienMeetManager.OnMetAlien += OnMetAlien;
        InventoryManager.OnGotItem += OnGotItem;
        GameStateManager.OnGameStateLoaded += OnGameStateLoad;
    }

    private void OnDisable()
    {
        AlienMeetManager.OnMetAlien -= OnMetAlien;
        InventoryManager.OnGotItem -= OnGotItem;
        GameStateManager.OnGameStateLoaded -= OnGameStateLoad;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        AlienMeetManager.OnMetAlien -= OnMetAlien;
        InventoryManager.OnGotItem -= OnGotItem;
        GameStateManager.OnGameStateLoaded -= OnGameStateLoad;
    }

    private void OnMetAlien(AlienObj alien)
    {
        OnPointsEvent(PointsEvent.MET_ALIEN);

        ScoreData data = new ScoreData
        {
            pointsEvent = PointsEvent.MET_ALIEN,
            transformPos = alien.transform.position
        };

        m_pointsToAnimateQueue.Enqueue(data);
    }

    private void OnGotItem(Item item)
    {
        OnPointsEvent(PointsEvent.GOT_ITEM);
    }

    private void OnPointsEvent(PointsEvent e)
    {
        TotalPoints += m_event2PointsDict[e];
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

            MessageManager.Instance.Show(
                string.Format("You've gone up a level to {0}", CurrentLevel.Name),
                "Awesome!"
            );

            OnLevelChange?.Invoke(CurrentLevel);

            LogUtil.Write("Gone up to level: " + CurrentLevel.Name);
        }
    }

    private void OnGameStateLoad(GameState state)
    {
        if (state != GameState.MAIN)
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
        public PointsEvent pointsEvent;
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

public enum PointsEvent
{
    MET_ALIEN, GOT_ITEM
}