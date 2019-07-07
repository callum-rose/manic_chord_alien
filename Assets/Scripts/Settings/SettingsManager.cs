using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;

public class SettingsManager : MonoBehaviour, IInitialisable {

    [SerializeField] Coordinate spoofCoord;

    public delegate void SettingsEvent();
    public static event SettingsEvent OnSettingChange;

    public bool Initialised { get; set; }

    public static bool DoSpoofLocation
    {
        get =>
#if !UNITY_EDITOR
            false;
#else
        true; // m_spoofLocation;
#endif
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

    public static bool InAdminMode
    {
        get =>
#if !UNITY_EDITOR
            m_inAdminMode;
#else
        true;
#endif
        set
        {
            if (value != m_inAdminMode)
            {
                m_inAdminMode = value;
                PlayerPrefs.SetInt(m_setting2KeyDict[Setting.ADMIN_MODE], value ? 1 : 0);

                ResetManager.ResetApp();
            }
        }
    }

    public static bool UseCompassView
    {
        get => m_useCompassView;
        set
        {
            if (value != m_useCompassView)
            {
                m_useCompassView = value;
                PlayerPrefs.SetInt(m_setting2KeyDict[Setting.USE_COMPASS_VIEW], value ? 1 : 0);

                OnSettingChange?.Invoke();
            }
        }
    }
    private static bool m_spoofLocation;
    private static Coordinate m_spoofCoordinate;
    private static bool m_inAdminMode;
    private static bool m_useCompassView;

    private static Dictionary<Setting, string> m_setting2KeyDict = new Dictionary<Setting, string>
    {
        { Setting.SPOOF_LOCATION, "SpoofLocation" },
        { Setting.SPOOF_LATITUDE, "SpoofLatitude" },
        { Setting.SPOOF_LONGITUDE, "SpoofLongitude" },
        { Setting.ADMIN_MODE, "InAdminMode" },
        { Setting.USE_COMPASS_VIEW, "UseCompassView" },
    };

    public void Init()
    {
        Load();

        LogUtil.Write("Settings loaded");

        spoofCoord = SpoofCoordinate;

        Initialised = true;
    }

    private void OnValidate()
    {
        if (Time.time > 1)
        {
            SpoofCoordinate = spoofCoord;
        }
    }

    private void Load()
    {
        //
        m_spoofLocation = PlayerPrefs.GetInt(m_setting2KeyDict[Setting.SPOOF_LOCATION], 0) == 1;

        //
        string latString = PlayerPrefs.GetString(m_setting2KeyDict[Setting.SPOOF_LATITUDE], "53.810614");
        string lonString = PlayerPrefs.GetString(m_setting2KeyDict[Setting.SPOOF_LONGITUDE], "-1.561274");

        double lat = double.Parse(latString);
        double lon = double.Parse(lonString);

        m_spoofCoordinate = new Coordinate(lat, lon);

        //
        m_inAdminMode = PlayerPrefs.GetInt(m_setting2KeyDict[Setting.ADMIN_MODE], 0) == 1;

        //
        m_useCompassView = PlayerPrefs.GetInt(m_setting2KeyDict[Setting.USE_COMPASS_VIEW], 0) == 1;
    }

    private enum Setting
    {
        SPOOF_LOCATION, SPOOF_LATITUDE, SPOOF_LONGITUDE,
        ADMIN_MODE,
        USE_COMPASS_VIEW
    }
}
