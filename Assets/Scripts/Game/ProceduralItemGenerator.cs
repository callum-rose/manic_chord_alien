using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class ProceduralItemGenerator : Singleton<ProceduralItemGenerator>, IInitialisable
{
    public delegate void ItemEvent(Item item);
    public event ItemEvent OnNewItem;

    private DateTime m_eventStartTime;

    private readonly float m_generateItemEveryXMins = 5;
    private readonly TimeSpan m_itemLifeSpan = new TimeSpan(2, 0, 0);

    private readonly InventoryItem[] m_allItems = (InventoryItem[])Enum.GetValues(typeof(InventoryItem));

    private int m_lastId;

    public void Init()
    {
        m_eventStartTime = ScheduleManager.Instance.GetScheduledEvents().Min(e => e.StartTime).AddDays(-1);

        float itemsOverLastLifeSpan = (float)m_itemLifeSpan.TotalMinutes / m_generateItemEveryXMins;

        DateTime now = DateTime.Now;
        for (int i = 0; i <= itemsOverLastLifeSpan; i++)
        {
            TimeSpan backSpan = new TimeSpan(0, Mathf.FloorToInt(m_generateItemEveryXMins * i), 0);
            DateTime backTime = now - backSpan;

            if (backTime < m_eventStartTime)
                break;

            Item newItem = Generate(backTime);
            print(newItem);

            OnNewItem?.Invoke(newItem);
        }

        m_lastId = GetId(now);

        StartCoroutine(GenerateItemRoutine());
    }

    private IEnumerator GenerateItemRoutine()
    {
        while (true)
        {
            DateTime now = DateTime.Now;
            int newId = GetId(now);
            if (newId > m_lastId)
            {
                // is time for next id
                Item newItem = Generate(now);

                print(newItem);

                OnNewItem?.Invoke(newItem);

                m_lastId = newId;
            }

            yield return new WaitForSeconds(10);
        }
    }

    private Item Generate(DateTime time)
    {
        int itemId = GetId(time);

        return new Item
        {
            Id = itemId,
            item = m_allItems[itemId % m_allItems.Length]
        };
    }

    private int GetId(DateTime time)
    {
        TimeSpan timeSinceEventStart = time - m_eventStartTime;

        float minutesSinceStart = (float)timeSinceEventStart.TotalMinutes;

        // the ID of the alien essentially
        // base all the alien data off this
        return Mathf.FloorToInt(minutesSinceStart / m_generateItemEveryXMins);
    }
}