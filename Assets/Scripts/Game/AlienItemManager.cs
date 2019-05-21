using UnityEngine;
using System.Collections.Generic;
using Utils;

class AlienItemManager : Singleton<AlienItemManager>
{
    public delegate void AlienGotItemEvent(Alien alien);
    public static event AlienGotItemEvent OnAlienGotItem;

    private const string m_aliensMetFileName = "alien_items";

    private List<Alien> m_aliensWithItems;

    public void Awake()
    {
        Load();
    }

    public void AlienGivenItem(Alien alien)
    {
        m_aliensWithItems.Add(alien);

        Save();

        OnAlienGotItem?.Invoke(alien);
    }

    public bool HasAlienBeenGivenItem(Alien alien)
    {
        return m_aliensWithItems.Exists(a => a.Id == alien.Id);
    }

    private void Save()
    {
        AlienItemStore store = new AlienItemStore
        {
            aliensWithItems = m_aliensWithItems
        };

        FileUtil.SaveAsJsonToPersistantData(m_aliensMetFileName, store);
    }

    private void Load()
    {
        m_aliensWithItems = FileUtil.LoadFromPersistantData<AlienItemStore>(m_aliensMetFileName).aliensWithItems;

        if (m_aliensWithItems == null)
            m_aliensWithItems = new List<Alien>();
    }

    [System.Serializable]
    private struct AlienItemStore
    {
        public List<Alien> aliensWithItems;
    }
}
