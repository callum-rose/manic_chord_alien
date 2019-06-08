using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Utils;

public class ProceduralAlienGenerator : Singleton<ProceduralAlienGenerator>, IInitialisable
{
    public delegate void AlienEvent(Alien alien);
    public event AlienEvent OnNewAlien;

    public bool Initialised { get; set; }

    private List<string> m_alienNamesList;

    private DateTime m_eventStartTime;

    private readonly float m_generateAlienEveryXSeconds = 30;
    private readonly TimeSpan m_alienLifeSpan = new TimeSpan(2, 0, 0);

    private int m_lastId;

    private void Awake()
    {
        string text;
        if (FileUtil.ReadTextFromResouces(@"SaveData/alien_names", out text))
        {
            m_alienNamesList = text
                .Split(new char[] { '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Distinct()
                .ToList();
        }
        else
        {
            LogUtil.WriteError("No names");
        }
    }

    public void Init()
    {
        m_eventStartTime = ScheduleManager.Instance.GetScheduledEvents().Min(e => e.StartTime).AddDays(-1);

        float aliensOverLastLifeSpan = (float)m_alienLifeSpan.TotalSeconds / m_generateAlienEveryXSeconds;

        DateTime now = DateTime.Now;
        for (int i = 0; i <= aliensOverLastLifeSpan; i++)
        {
            TimeSpan backSpan = new TimeSpan(0, 0, Mathf.FloorToInt(m_generateAlienEveryXSeconds * i));
            DateTime backTime = now - backSpan;

            if (backTime < m_eventStartTime)
                break;

            int alienId = GetId(backTime);
            Alien newAlien = Generate(alienId);
            //print(newAlien);

            OnNewAlien?.Invoke(newAlien);
        }

        m_lastId = GetId(now);

        StartCoroutine(GenerateAlienRoutine());

        Initialised = true;
    }

    private IEnumerator GenerateAlienRoutine()
    {
        while (true)
        {
            DateTime now = DateTime.Now;
            int newId = GetId(now);
            if (newId > m_lastId)
            {
                // is time for next id
                int alienId = GetId(now);
                Alien newAlien = Generate(alienId);

                print(newAlien);

                OnNewAlien?.Invoke(newAlien);

                m_lastId = newId;
            }

            yield return new WaitForSeconds(10);
        }
    }

    private Alien Generate(int id)
    {
        string alienName = m_alienNamesList[id % m_alienNamesList.Count];
        Color alienColour = new HSBColor((float)id / 10 - id / 10, 0.8f, 1).ToColor();

        Planet[] races = (Planet[])Enum.GetValues(typeof(Planet));
        Planet alienRace = races[id % races.Length];

        InventoryItem[] items = (InventoryItem[])Enum.GetValues(typeof(InventoryItem));
        InventoryItem alienItem = items[id % items.Length];

        return new Alien
        {
            Id = id,
            Name = alienName,
            AppearTime = GetTimeFromId(id),
            DisappearTime = GetTimeFromId(id) + m_alienLifeSpan,
            Colour = alienColour,
            Planet = alienRace,
            FavouriteItem = alienItem
        };
    }

    private int GetId(DateTime time)
    {
        TimeSpan timeSinceEventStart = time - m_eventStartTime;

        // the ID of the alien essentially
        // base all the alien data off this
        return Mathf.FloorToInt((float)timeSinceEventStart.TotalSeconds / m_generateAlienEveryXSeconds);
    }

    private DateTime GetTimeFromId(int id)
    {
        int secondsSinceStart = id * (int)m_generateAlienEveryXSeconds;
        return m_eventStartTime + new TimeSpan(0, 0, secondsSinceStart);
    }
}