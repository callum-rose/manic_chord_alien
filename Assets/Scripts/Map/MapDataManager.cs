using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Utils;
using Newtonsoft.Json;

public class MapDataManager : Singleton<MapDataManager>, IInitialisable
{
    public bool Initialised { get; set; }

    public MapData Data { get; private set; }

    private Action m_callback;

    private bool m_receivedNewData;

    private bool m_usingHardCodedData;

    private const string m_filePath = @"map_data";

    public void Init()
    {
        Data = FileUtil.LoadFromPersistantData<MapData>(m_filePath);

        if (Data == default)
        {
            // no data saved in persstent
            Data = FileUtil.LoadJsonFromResources<MapData>("SaveData/map_data");
            LogUtil.Write("Create map data from resources");
            m_usingHardCodedData = true;
        }
        else
        {
            LogUtil.Write("map data from persistent");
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
            MapDataServerClient.GetMapFromServer(OnGotData, m_usingHardCodedData);

            yield return new WaitForSeconds(5);
        }
    }

    private void OnGotData(bool success, MapData data)
    {
        if (!success)
        {
            LogUtil.WriteError("Failed to get map data");
            return;
        }

        m_receivedNewData = true;

        if (data == default)
        {
            // no new data
            LogUtil.Write("No new map data, use cached");
            m_callback?.Invoke();
            return;
        }

        // new data
        LogUtil.Write("New map data");
        Data = data;
        m_callback?.Invoke();

        // save new data
        FileUtil.SaveAsJsonToPersistantData(m_filePath, Data);
        LogUtil.Write("Cached new data");
    }
}
