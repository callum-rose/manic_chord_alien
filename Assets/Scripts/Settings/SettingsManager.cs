using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;

public class SettingsManager : MonoBehaviour, IInitialisable
{
    public static bool SpoofLocation
    {
        get => m_spoofLocation;
        set
        {
            m_spoofLocation = value;
            PlayerPrefs.SetInt(m_setting2KeyDict[Setting.SPOOF_LOCATION], value ? 1 : 0);
        }
    }

    public static float SpoofLatitude
    {
        get => m_spoofLatitude;
        set
        {
            m_spoofLatitude = value;
            PlayerPrefs.SetFloat(m_setting2KeyDict[Setting.SPOOF_LATITUDE], value);
        }
    }

    public static float SpoofLongitude
    {
        get => m_spoofLongitude;
        set
        {
            m_spoofLongitude = value;
            PlayerPrefs.SetFloat(m_setting2KeyDict[Setting.SPOOF_LONGITUDE], value);
        }
    }

    private static bool m_spoofLocation;
    private static float m_spoofLatitude = 53.810614f;
    private static float m_spoofLongitude = -1.561274f;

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
    }

    private void Load()
    {
        m_spoofLocation = PlayerPrefs.GetInt(m_setting2KeyDict[Setting.SPOOF_LOCATION], 0) == 1;

        m_spoofLatitude = PlayerPrefs.GetFloat(m_setting2KeyDict[Setting.SPOOF_LATITUDE], 0f);
        m_spoofLongitude = PlayerPrefs.GetFloat(m_setting2KeyDict[Setting.SPOOF_LONGITUDE], 0f);
    }

    private enum Setting
    {
        SPOOF_LOCATION, SPOOF_LATITUDE, SPOOF_LONGITUDE
    }
}
