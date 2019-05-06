using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Utils;

public class StatsManager : Singleton<StatsManager>
{
#if UNITY_EDITOR
    [SerializeField] int fakeScore;

    private void OnValidate()
    {
        m_totalPoints = fakeScore;
        SavePoints();
    }
#endif

    private int m_totalPoints;

    private LevelType m_storedCurrentLevel;

    private readonly Dictionary<PointsEvent, int> m_event2PointsDict = new Dictionary<PointsEvent, int>
    {
        { PointsEvent.MET_ALIEN, 100 }
    };

    private readonly Dictionary<LevelType, int> m_pointsForLevelDict = new Dictionary<LevelType, int>
    {
        { LevelType.NONE, 0 },
        { LevelType.LEVEL0, 100 },
        { LevelType.LEVEL1, 200 },
        { LevelType.LEVEL2, 500 }
    };

    private readonly Dictionary<LevelType, string> m_levelNameDict = new Dictionary<LevelType, string>
    {
        { LevelType.NONE, "Lvl 0"},
        { LevelType.LEVEL0, "Lvl 1"},
        { LevelType.LEVEL1, "Lvl 2"},
        { LevelType.LEVEL2, "Lvl 3"}
    };

    public LevelType CurrentLevel
    {
        get 
        { 
            return m_pointsForLevelDict.LastOrDefault(kv => kv.Value <= m_totalPoints).Key; 
        }
    }

    private void Awake()
    {
        m_totalPoints = PlayerPrefs.GetInt("Points", 0);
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
        m_totalPoints += m_event2PointsDict[e];
        SavePoints();

        CheckLevel();
    }

    private void SavePoints()
    {
        PlayerPrefs.SetInt("Points", m_totalPoints);
    }

    private void CheckLevel()
    {
        if (m_storedCurrentLevel != CurrentLevel)
        {
            // gone up a level
            m_storedCurrentLevel = CurrentLevel;

            MessageManager.Instance.Show(
                string.Format("You've gone up a level to {0}", m_levelNameDict[m_storedCurrentLevel]),
                "Awesome!"
            );

            LogUtil.Write("Gone up to level: " + m_levelNameDict[m_storedCurrentLevel]);
        }
    }
}

public enum PointsEvent
{
    MET_ALIEN
}

public enum LevelType
{
    NONE,
    LEVEL0,
    LEVEL1,
    LEVEL2
}