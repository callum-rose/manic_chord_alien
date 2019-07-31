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

    public bool Initialised { get; set; }

    private DateTime m_eventStartTime;

    private int m_generateItemEveryXSeconds;
    private TimeSpan m_itemLifeSpan;

    private static readonly InventoryItem[] m_allItems = (InventoryItem[])Enum.GetValues(typeof(InventoryItem));

    private int m_lastId;

    public void Init()
    {
        m_eventStartTime = new DateTime(2019, 6, 16);
        m_generateItemEveryXSeconds = GameDataManager.Instance.Data.generateItemEveryXSeconds;
        m_itemLifeSpan = new TimeSpan(0, GameDataManager.Instance.Data.itemLifeSpan, 0);

        float itemsOverLastLifeSpan = (float)m_itemLifeSpan.TotalSeconds / m_generateItemEveryXSeconds;

        DateTime now = DateTime.Now;
        for (int i = 0; i <= itemsOverLastLifeSpan; i++)
        {
            TimeSpan backSpan = new TimeSpan(0, 0, Mathf.FloorToInt(m_generateItemEveryXSeconds * i));
            DateTime backTime = now - backSpan;

            if (backTime < m_eventStartTime)
                break;

            int id = GetId(backTime);
            Item newItem = GenerateFromId(id);
            //print(newItem);

            OnNewItem?.Invoke(newItem);
        }

        m_lastId = GetId(now);

        StartCoroutine(GenerateItemRoutine());

        Initialised = true;
    }

    public Item GenerateFromTime(DateTime time)
    {
        int id = GetId(time);
        return GenerateFromId(id);
    }

    public Item GenerateFromId(int id)
    {
        return new Item
        {
            Id = id,
            item = m_allItems[id % m_allItems.Length],
            AppearTime = GetTimeFromId(id),
            DisappearTime = GetTimeFromId(id) + m_itemLifeSpan
        };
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
                int id = GetId(now);
                Item newItem = GenerateFromId(id);

                //print(newItem);

                OnNewItem?.Invoke(newItem);

                m_lastId = newId;
            }

            yield return new WaitForSeconds(10);
        }
    }

    private int GetId(DateTime time)
    {
        TimeSpan timeSinceEventStart = time - m_eventStartTime;
        return Mathf.FloorToInt((float)timeSinceEventStart.TotalSeconds / m_generateItemEveryXSeconds);
    }

    private DateTime GetTimeFromId(int id)
    {
        int secondsSinceStart = id * (int)m_generateItemEveryXSeconds;
        return m_eventStartTime + new TimeSpan(0, 0, secondsSinceStart);
    }
}