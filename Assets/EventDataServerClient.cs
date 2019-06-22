using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;
using Utils;
using CustomExtensions;
using Newtonsoft.Json;

public class EventDataServerClient : Singleton<EventDataServerClient>
{
    private const string m_url = @"http://balsamicbits.ddns.net/";
    private const string m_lastUpdatePrefsKeys = "LastEventsUpdate";

    public void GetEventsFromServer(Action<bool, StoredEventData> callback, bool forceGet = false)
    {
        StartCoroutine(GetEventsRoutine(callback, forceGet));
    }

    public void UploadEventsToServer(StoredEventData events, Action<bool> callback)
    {
        StartCoroutine(UploadEventsRoutine(events, callback));
    }

    private IEnumerator GetEventsRoutine(Action<bool, StoredEventData> callback, bool forceGet)
    {
        LogUtil.Write("Trying to get new event data");

        // get last update time
        DateTime lastUpdated;
        if (!forceGet)
        {
            string lastUpdatedString = PlayerPrefs.GetString(m_lastUpdatePrefsKeys, new DateTime(0).ToString());
            lastUpdated = DateTime.Parse(lastUpdatedString);
        }
        else
        {
            // this will make the server skip the update test and return events
            lastUpdated = new DateTime(0);
        }

        LogUtil.Write("Trying to get new event data 2");


        WWWForm form = new WWWForm();
        form.AddField("date", lastUpdated.ConvertToUnixTime().ToString());

        LogUtil.Write("Trying to get new event data 3");


        UnityWebRequest www = UnityWebRequest.Get(@"http://balsamicbits.ddns.net");

        LogUtil.Write("Trying to get new event data 4");


        yield return www.SendWebRequest();

        if (www.isNetworkError || www.isHttpError)
        {
            callback?.Invoke(false, default);
            LogUtil.WriteError(www.error);
            yield break;
        }

        // update time to now
        PlayerPrefs.SetString(m_lastUpdatePrefsKeys, DateTime.Now.ToString());

        // get downloaded data
        string data = www.downloadHandler.text;

        if (data == "")
        {
            // no new data
            callback?.Invoke(true, default);
            LogUtil.Write("No new event data");
            yield break;
        }

        string decompressedData = ZipUtil.Decompress(data);
        StoredEventData eventData = JsonConvert.DeserializeObject<StoredEventData>(decompressedData);

        callback?.Invoke(true, eventData);

        LogUtil.Write("Got new event data");
    }

    private IEnumerator UploadEventsRoutine(StoredEventData events, Action<bool> callback)
    {
        LogUtil.Write("Trying to upload new event data");

        string data = JsonConvert.SerializeObject(events);

        WWWForm form = new WWWForm();
        form.AddField("mode", "w");
        form.AddField("eventsJson", ZipUtil.CompressToString(data));

        UnityWebRequest www = UnityWebRequest.Post(m_url, form);
        yield return www.SendWebRequest();

        if (www.isNetworkError || www.isHttpError)
        {
            callback?.Invoke(false);
            LogUtil.WriteError(www.error);
            yield break;
        }

        string downloadedData = ZipUtil.Decompress(www.downloadHandler.text);

        if (data != downloadedData)
        {
            callback?.Invoke(false);
            LogUtil.WriteError("Error in uploading events, returned a string different to the one uploaded");
            yield break;
        }

        // success
        callback?.Invoke(true);

        LogUtil.Write("Successfully uploaded new event data");
    }
}
