using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class ProceduralAlienGenerator : Singleton<ProceduralAlienGenerator>, IInitialisable
{
    public delegate void AlienEvent(Alien alien);
    public event AlienEvent OnNewAlien;

    // TODO
    private List<string> m_alienNamesList = new List<string>
    {
        "1",
        "2",
        "3",
        "4",
        "5",
        "6",
        "1a",
        "2a",
        "3a",
        "4a",
        "5a",
        "6a",
    };

    private DateTime m_eventStartTime;

    private readonly float m_generateAlienEveryXMins = 5;
    private readonly TimeSpan m_alienLifeSpan = new TimeSpan(2, 0, 0);

    private int m_lastId;

    public void Init()
    {
        m_eventStartTime = ScheduleManager.Instance.GetScheduledEvents().Min(e => e.StartTime).AddDays(-1);

        float aliensOverLastLifeSpan = (float)m_alienLifeSpan.TotalMinutes / m_generateAlienEveryXMins;

        DateTime now = DateTime.Now;
        for (int i = 0; i <= aliensOverLastLifeSpan; i++)
        {
            TimeSpan backSpan = new TimeSpan(0, Mathf.FloorToInt(m_generateAlienEveryXMins * i), 0);
            DateTime backTime = now - backSpan;

            if (backTime < m_eventStartTime)
                break;

            Alien newAlien = Generate(backTime);
            print(newAlien);

            OnNewAlien?.Invoke(newAlien);
        }

        m_lastId = GetId(now);

        StartCoroutine(GenerateAlienRoutine());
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
                Alien newAlien = Generate(now);

                print(newAlien);

                OnNewAlien?.Invoke(newAlien);

                m_lastId = newId;
            }

            yield return new WaitForSeconds(10);
        }
    }

    private Alien Generate(DateTime time)
    {
        int alienId = GetId(time);

        string alienName = m_alienNamesList[alienId % m_alienNamesList.Count];
        Color alienColour = new HSBColor((float)alienId / 10 - alienId / 10, 0.8f, 1).ToColor();

        Planet[] races = (Planet[])Enum.GetValues(typeof(Planet));
        Planet alienRace = races[alienId % races.Length];

        InventoryItem[] items = (InventoryItem[])Enum.GetValues(typeof(InventoryItem));
        InventoryItem alienItem = items[alienId % items.Length];

        return new Alien
        {
            Id = alienId,
            Name = alienName,
            AppearTime = time,
            DisappearTime = time + m_alienLifeSpan,
            Colour = alienColour,
            Planet = alienRace,
            FavouriteItem = alienItem
        };
    }

    private int GetId(DateTime time)
    {
        TimeSpan timeSinceEventStart = time - m_eventStartTime;

        float minutesSinceStart = (float)timeSinceEventStart.TotalMinutes;

        // the ID of the alien essentially
        // base all the alien data off this
        return Mathf.FloorToInt(minutesSinceStart / m_generateAlienEveryXMins);
    }
}