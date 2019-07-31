using System.Collections;
using UnityEngine;
using Utils;
using CustomExtensions;
using System;

public class DeviceLocationManager : MonoBehaviour, IInitialisable
{
    public delegate void LocationEvent(Coordinate coordinate);
    public static event LocationEvent OnLocationUpdateEvent;

    public delegate void LocationServicesEvent(bool enabled);
    public static event LocationServicesEvent OnLocationServices;

    private bool m_locationServiceActive;

    private bool m_locationRoutineRunning;

    public static bool m_spoofLocationRoutineRunning;

    private Coroutine m_locationAccuracyRoutine;

    public bool Initialised { get; set; }

    private void Awake()
    {
        PermissionsManager.Instance.OnPermissionAccepted += OnPermissionAccepted;
        PermissionsManager.Instance.OnPermissionAccepted += OnPermissionDeclined;
    }

    //private void OnEnable()
    //{
    //    SettingsManager.OnSettingChange += SettingsManager_OnSettingChange;
    //}

    //private void OnDisable()
    //{
    //    SettingsManager.OnSettingChange -= SettingsManager_OnSettingChange;
    //}

    //private void OnDestroy()
    //{
    //    SettingsManager.OnSettingChange -= SettingsManager_OnSettingChange;
    //}

    public void Init()
    {
        Utils.LogUtil.Write();


        if (SettingsManager.DoSpoofLocation)
        {
            StartCoroutine(UpdateSpoofLocationRoutine());
        }
        else if (Input.location.isEnabledByUser)
        {
            StartCoroutine(UpdateLocationRoutine());
        }
        else
        {
            LogUtil.Write("Location services are not enabled by the user.");

            RequestPermissions();
        }
    }

    private IEnumerator UpdateLocationRoutine()
    {
        if (m_locationRoutineRunning)
        {
            //LogUtil.WriteWarning("Update Location Routine already running");
            yield break;
        }
        m_locationRoutineRunning = true;

        // wait for location services to start
        yield return StartCoroutine(InitialiseLocationServiceRoutine());

        OnLocationServices?.Invoke(m_locationServiceActive && Input.location.isEnabledByUser);

        m_locationAccuracyRoutine = StartCoroutine(TestLocationAccuracyRoutine());

        Coordinate lastFilteredCoord = new Coordinate
        {
            latitude = Input.location.lastData.latitude,
            longitude = Input.location.lastData.longitude
        };

        while (m_locationServiceActive && Input.location.isEnabledByUser && !SettingsManager.DoSpoofLocation)
        {
            Coordinate coordinate = new Coordinate
            {
                latitude = Input.location.lastData.latitude,
                longitude = Input.location.lastData.longitude
            };

            lastFilteredCoord = Coordinate.Lerp(lastFilteredCoord, coordinate, GameDataManager.Instance.Data.locationLowPassFilter * Time.deltaTime);

            OnLocationUpdateEvent?.Invoke(lastFilteredCoord);

            yield return null;
        }

        OnLocationServices?.Invoke(false);

        Input.location.Stop();
        LogUtil.Write($"Stopping location service. m_locationServiceActive:{m_locationServiceActive}, Input.location.isEnabledByUser:{Input.location.isEnabledByUser}");

        m_locationRoutineRunning = false;

        if (m_locationAccuracyRoutine != null)
        {
            StopCoroutine(m_locationAccuracyRoutine);
        }

        Init();
    }

    private IEnumerator TestLocationAccuracyRoutine()
    {
        // don't test for the first few seconds while location adjusts
        yield return new WaitForSeconds(10);

        while (true)
        {
            float timeInaccurate = 0;

            while (timeInaccurate < 5)
            {
                if (Input.location.lastData.horizontalAccuracy > 30)
                {
                    timeInaccurate += Time.deltaTime;
                }
                else
                {
                    timeInaccurate = 0;
                }

                yield return null;
            }

            timeInaccurate = 0;

            // 5 mins since notification
            MessageManager.Instance.Show("Your phone's location data unfortunately isn't being to accurate right now. This might make your ship move strangely!", "Okie Dokey");

            yield return new WaitForSeconds(120);
        }
    }

    private IEnumerator UpdateSpoofLocationRoutine()
    {
        if (m_spoofLocationRoutineRunning)
        {
            //LogUtil.WriteWarning("Spoof Update Location Routine already running");
            yield break;
        }

        LogUtil.Write("Starting spoof location service");
        m_spoofLocationRoutineRunning = true;

        yield return new WaitForSeconds(2);

        OnLocationServices?.Invoke(true);

        StartCoroutine(UpdateSpoofValuesRoutine());

        Coordinate filteredCoord = SettingsManager.SpoofCoordinate;

        while (SettingsManager.DoSpoofLocation)
        {
            filteredCoord = Coordinate.Lerp(filteredCoord, SettingsManager.SpoofCoordinate, GameDataManager.Instance.Data.locationLowPassFilter * Time.deltaTime);

            OnLocationUpdateEvent?.Invoke(filteredCoord);

            yield return null;
        }

        OnLocationServices?.Invoke(false);

        LogUtil.Write("Stopping spoof location service");
        m_spoofLocationRoutineRunning = false;
    }

    private IEnumerator UpdateSpoofValuesRoutine()
    {
        while (SettingsManager.DoSpoofLocation)
        {
            Coordinate velCoord = new Coordinate();

            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                SettingsManager.SpoofCoordinate += new Coordinate(0, 0.0001f * 2 * Time.deltaTime);
            else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                SettingsManager.SpoofCoordinate -= new Coordinate(0, 0.0001f * 2 * Time.deltaTime);

            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
                SettingsManager.SpoofCoordinate += new Coordinate(0.0001f * Time.deltaTime, 0);
            else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
                SettingsManager.SpoofCoordinate -= new Coordinate(0.0001f * Time.deltaTime, 0);

            yield return null;
        }
    }

    private IEnumerator InitialiseLocationServiceRoutine()
    {
        LogUtil.Write("Initialising location service.");

        LogUtil.Write("Accuracy: " + GameDataManager.Instance.Data.locationServicesAccuracy);
        LogUtil.Write("UpdateDist: " + GameDataManager.Instance.Data.locationServicesUpdateDistance);

        Input.location.Start(
            GameDataManager.Instance.Data.locationServicesAccuracy, 
            GameDataManager.Instance.Data.locationServicesUpdateDistance
        );

        long maxWaitSeconds = 20;
        long startSeconds = TimeUtil.Seconds;

        while (Input.location.status == LocationServiceStatus.Initializing
               && TimeUtil.GetSecondsSince(startSeconds) < maxWaitSeconds)
        {
            // wait for initialisation
            yield return new WaitForSeconds(1);
        }

        LogUtil.Write("LocationServiceStatus: " + Input.location.status);
        m_locationServiceActive = Input.location.status == LocationServiceStatus.Running;
    }

    private void RequestPermissions()
    {
#if UNITY_ANDROID


        if (PermissionsManager.Instance == null)
        {
            LogUtil.WriteError("PermissionsManager is null");
            return;
        }

        void grantAccessAction() => PermissionsManager.Instance.RequestPermission(PermissionType.LOCATION);
#else
        void grantAccessAction() => StartCoroutine(UpdateLocationRoutine());
#endif

        MessageManager.Instance.Show(
            "This game needs access to your location so you can start finding aliens. This data is not saved or sent anywhere. Can you grant permission?",
            "No",
            "Yep!",
            grantAccessAction,
            RequestPermissions
        );
    }

    void OnPermissionAccepted(PermissionType permission)
    {
        switch (permission)
        {
            case PermissionType.LOCATION:
                Init();
                break;
        }
    }

    void OnPermissionDeclined(PermissionType permission)
    {
        switch (permission)
        {
            case PermissionType.LOCATION:
                // do something
                break;
        }
    }
}