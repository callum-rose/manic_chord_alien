using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;
using System.Linq;


public class AlienMeetManager : Singleton<AlienMeetManager>, IInitialisable {

    public delegate void MetAlienEvent(AlienObj alien);
    public static event MetAlienEvent OnMetAlien;

    private const string m_aliensMetFileName = "aliens_met";

    private List<Alien> m_aliensMet;

    public bool Initialised { get; set; }

    private void OnEnable()
    {
        AlienObj.OnPlayerInteract += OnNearAlien;
    }

    private void OnDisable()
    {
        AlienObj.OnPlayerInteract -= OnNearAlien;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        AlienObj.OnPlayerInteract -= OnNearAlien;
    }

    public void Init()
    {
        Utils.LogUtil.Write();

        m_aliensMet = FileUtil.LoadAppendedJsonsFromResources<Alien>(m_aliensMetFileName);

        if (m_aliensMet == null)
            m_aliensMet = new List<Alien>();

        Initialised = true;
    }

    public List<Alien> GetAllAliensMet()
    {
        return new List<Alien>(m_aliensMet);
    }

    public bool HasMetAlien(Alien alien)
    {
        return m_aliensMet.Exists(a => a == alien);
    }

    private List<string> ProcessText(string text)
    {
        const string tag = "<json>";

        return text.Split(new string[] { tag }, System.StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    private void OnNearAlien(AlienObj alienObj)
    {
        if (HasMetAlien(alienObj.DataObject))
            return;

        FileUtil.AppendJsonToResources(m_aliensMetFileName, alienObj.DataObject);

        OnMetAlien?.Invoke(alienObj);

        m_aliensMet.Add(alienObj.DataObject);

        LogUtil.Write("Met " + alienObj.DataObject);

        //AlienPassThroughData data = new AlienPassThroughData
        //{
        //    alien = alienObj.DataObject
        //};
        //ViewManager.Instance.ShowView(View.ALIEN, data);
    }
}