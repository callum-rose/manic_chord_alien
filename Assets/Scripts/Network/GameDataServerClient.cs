using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;
using Utils;
using System.Net;
using CustomExtensions;
using Newtonsoft.Json;
using System.IO;

public static class GameDataServerClient
{
    private const string m_url = @"http://balsamicbits.ddns.net/game_data.php";
    private const string m_lastUpdatePrefsKeys = "LastGameDataUpdate";
    private const string m_contentType = "plain/text";

    public static async void GetDataFromServer(Action<bool, GameData> callback, bool forceGet)
    {
        LogUtil.Write("Trying to get new game data");

        // create request

        string lastUpdatedTimedStr = PlayerPrefs.GetString(m_lastUpdatePrefsKeys, new DateTime(0).ToString());
        DateTime lastUpdatedTime = DateTime.Parse(lastUpdatedTimedStr);

        HttpWebRequest request = WebRequest.Create(m_url + "?date=" + lastUpdatedTime.ConvertToUnixTime()) as HttpWebRequest;
        request.ContentType = m_contentType;
        request.Timeout = 1000;
        request.Method = "GET";

        WebResponse response;
        try
        {
            // asynchronously get response
            response = await request.GetResponseAsync();
        }
        catch (WebException e)
        {
            callback?.Invoke(false, default);
            LogUtil.WriteException(e);
            return;
        }

        LogUtil.Write("Game data request came back!");

        StreamReader reader;
        string dataString;
        try
        {
            // read response
            reader = new StreamReader(response.GetResponseStream());
            dataString = await reader.ReadToEndAsync();
            reader.Close();
        }
        catch (IOException e)
        {
            callback?.Invoke(false, default);
            LogUtil.WriteException(e);
            return;
        }

        response.Close();

        if (dataString == "Up to date")
        {
            // no new data
            LogUtil.Write("Game data is up to date");
            callback?.Invoke(true, default);
            return;
        }

        string decompressedData;
        try
        {
            decompressedData = ZipUtil.Decompress(dataString);
        }
        catch (Exception e)
        {
            LogUtil.WriteError("Could not decompress string \"" + dataString.Substring(0, Mathf.Min(dataString.Length, 200)) + "\"");
            callback?.Invoke(false, default);
            return;
        }

        GameData gameData;
        try
        {
            // deserialize into database resource object
            gameData = JsonConvert.DeserializeObject<GameData>(decompressedData);

        }
        catch (Exception e)
        {
            LogUtil.Write(e.Message);

            LogUtil.WriteException(e);
            callback?.Invoke(true, default);
            return;
        }

        callback?.Invoke(true, gameData);

        // save updated time
        PlayerPrefs.SetString(m_lastUpdatePrefsKeys, DateTime.Now.ToString());

        LogUtil.Write("Got new game data");
    }
}
