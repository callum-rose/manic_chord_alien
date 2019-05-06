using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Utils;
using System;

public class StatsManager : Singleton<StatsManager>
{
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
        { PointsEvent.MET_ALIEN, 100 }
    };

    private readonly List<Level> m_levels = new List<Level>
    {
        new Level { Name = "NONE", Points = 0 },
        new Level { Name = "Level 1", Points = 100 },
        new Level { Name = "Level 2", Points = 300 },
        new Level { Name = "Level 3", Points = 700 },
        new Level { Name = "Level 4", Points = 1200 },
    }.OrderBy(l => l.Points).ToList();

    public Level CurrentLevel => m_levels.LastOrDefault(l => l.Points <= TotalPoints);

    public Level NextLevel => m_levels.FirstOrDefault(l => l.Points > TotalPoints);

    public int CurrentLevelNum => m_levels.FindIndex(l => l == CurrentLevel);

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
    }

    private void OnDisable()
    {
        AlienMeetManager.OnMetAlien -= OnMetAlien;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        AlienMeetManager.OnMetAlien -= OnMetAlien;
    }

    private void OnMetAlien(Alien alien)
    {
        OnPointsEvent(PointsEvent.MET_ALIEN);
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

            LogUtil.Write("Gone up to level: " + CurrentLevel.Name);
        }
    }
}

public struct Level : IEquatable<Level>
{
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
    MET_ALIEN
}