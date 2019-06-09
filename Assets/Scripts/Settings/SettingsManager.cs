using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;

public class SettingsManager : MonoBehaviour, IInitialisable
{
    public delegate void SettingsEvent();
    public static event SettingsEvent OnSettingChange;
    public bool Initialised { get; set; }

    public static bool DoSpoofLocation
    {
        get => false; // m_spoofLocation;
        set
        {
            if (value != m_spoofLocation)
            {
                m_spoofLocation = value;
                PlayerPrefs.SetInt(m_setting2KeyDict[Setting.SPOOF_LOCATION], value ? 1 : 0);

                //OnSettingChange?.Invoke();

                ResetManager.ResetApp();
            }
        }
    }

    public static Coordinate SpoofCoordinate
    {
        get => m_spoofCoordinate;
        set
        {
            if (value != m_spoofCoordinate)
            {
                m_spoofCoordinate = value;

                PlayerPrefs.SetString(m_setting2KeyDict[Setting.SPOOF_LATITUDE], value.latitude.ToString());
                PlayerPrefs.SetString(m_setting2KeyDict[Setting.SPOOF_LONGITUDE], value.longitude.ToString());

                OnSettingChange?.Invoke();
            }
        }
    }

    private static bool m_spoofLocation;
    private static Coordinate m_spoofCoordinate;

    private static Dictionary<Setting, string> m_setting2KeyDict = new Dictionary<Setting, string>
    {
        { Setting.SPOOF_LOCATION, "SpoofLocation" },
        { Setting.SPOOF_LATITUDE, "SpoofLatitude" },
        { Setting.SPOOF_LONGITUDE, "SpoofLongitude" }
    };

    public void Init()
    {
        Load();

        LogUtil.Write("Settings loaded");

        Initialised = true;
    }

    private void Load()
    {
        m_spoofLocation = PlayerPrefs.GetInt(m_setting2KeyDict[Setting.SPOOF_LOCATION], 0) == 1;

        PlayerPrefs.SetString(m_setting2KeyDict[Setting.SPOOF_LATITUDE], "53.810614");
        PlayerPrefs.SetString(m_setting2KeyDict[Setting.SPOOF_LONGITUDE], "-1.561274");

        string latString = PlayerPrefs.GetString(m_setting2KeyDict[Setting.SPOOF_LATITUDE], "53.810614");
        string lonString = PlayerPrefs.GetString(m_setting2KeyDict[Setting.SPOOF_LONGITUDE], "-1.561274");

        double lat = double.Parse(latString);
        double lon = double.Parse(lonString);

        m_spoofCoordinate = new Coordinate(lat, lon);
    }

    private enum Setting
    {
        SPOOF_LOCATION, SPOOF_LATITUDE, SPOOF_LONGITUDE
    }
}
