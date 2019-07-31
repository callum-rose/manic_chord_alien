using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Utils;
using Newtonsoft.Json;

public class GameDataManager : Singleton<GameDataManager>, IInitialisable
{
    public bool Initialised { get; set; }

    public GameData Data { get; private set; }

    private Action m_callback;

    private bool m_receivedNewData;

    private bool m_usingHardCodedData;

    private const string m_filePath = @"game_data";

    public void Init()
    {
        Data = FileUtil.LoadFromPersistantData<GameData>(m_filePath);

        if (Data == null)
        {
            // no data saved in persstent
            Data = new GameData();
            LogUtil.Write("Created game data from hard coded data.");
            m_usingHardCodedData = true;
        }

        StartCoroutine(GetDataFromServerRoutine());

        Initialised = true;
    }

    public void WaitForData(Action callback)
    {
        m_callback = callback;
    }

    private IEnumerator GetDataFromServerRoutine()
    {
        while (!m_receivedNewData)
        {
            GameDataServerClient.GetDataFromServer(OnGotData, m_usingHardCodedData);

            yield return new WaitForSeconds(5);
        }
    }

    private void OnGotData(bool success, GameData data)
    {
        if (!success)
        {
            LogUtil.WriteError("Failed to get game data");
            return;
        }

        m_receivedNewData = true;

        if (data == default)
        {
            // no new data
            LogUtil.Write("No new game data, use cached");
            m_callback?.Invoke();
            return;
        }

        // new data
        LogUtil.Write("New game data");
        Data = data;
        m_callback?.Invoke();
        m_callback = null;

        // save new data
        FileUtil.SaveAsJsonToPersistantData(m_filePath, Data);
    }
}
