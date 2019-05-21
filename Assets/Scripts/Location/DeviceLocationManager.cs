using System.Collections;
using UnityEngine;
using Utils;
using CustomExtensions;

public class DeviceLocationManager : MonoBehaviour, IInitialisable
{
#if UNITY_EDITOR
    [SerializeField] private bool doSpoofCoordinates;
    [SerializeField] private float spoofLatitude, spoofLongitude;
#endif

    public delegate void LocationEvent(Coordinate coordinate);
    public static event LocationEvent OnLocationUpdateEvent;

    public delegate void CompassEvent(float yAngle);
    public static event CompassEvent OnCompassUpdateEvent;

    public delegate void LocationServicesEvent(bool enabled);
    public static event LocationServicesEvent OnLocationServices;

    private const float m_locationUpdateWait = 1;
    private const float m_compassUpdateWait = 1;

    private bool m_locationServiceActive;
    private bool m_locationRoutineRunning;
    private bool m_compassRoutineRunning;

#if UNITY_EDITOR
    private bool m_spoofLocationRoutineRunning;
    private bool m_spoofCompassRoutineRunning;

    private void OnValidate()
    {
        if (Application.isPlaying)
            Init();
    }
#endif

    public void Init()
    {
#if UNITY_EDITOR
        if (doSpoofCoordinates)
        {
            StartCoroutine(UpdateSpoofLocationRoutine());
        }
        else
#endif
        if (Input.location.isEnabledByUser)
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

        StartCoroutine(UpdateCompassRoutine());

        while (m_locationServiceActive && Input.location.isEnabledByUser
#if UNITY_EDITOR
             && !doSpoofCoordinates
#endif
        )
        { 
            Coordinate coordinate = new Coordinate
            {
                latitude = Input.location.lastData.latitude,
                longitude = Input.location.lastData.longitude
            };

            OnLocationUpdateEvent?.Invoke(coordinate);
                
            yield return new WaitForSeconds(m_locationUpdateWait);
        }

        OnLocationServices?.Invoke(false);

        Input.location.Stop();
        LogUtil.Write("Stopping location service");

        m_locationRoutineRunning = false;
    }

    private IEnumerator UpdateCompassRoutine()
    {
        if (m_compassRoutineRunning)
        {
            //LogUtil.WriteWarning("Spoof Update Location Routine already running");
            yield break;
        }

        LogUtil.WriteWarning("Starting compass service");
        m_compassRoutineRunning = true;

        while (m_locationServiceActive && Input.location.isEnabledByUser
#if UNITY_EDITOR
             && !doSpoofCoordinates
#endif
        )
        {
            OnCompassUpdateEvent?.Invoke(Input.compass.trueHeading);

            yield return new WaitForSeconds(m_compassUpdateWait);
        }

        LogUtil.WriteWarning("Stopping compass service");
        m_compassRoutineRunning = false;
    }

#if UNITY_EDITOR
    private IEnumerator UpdateSpoofLocationRoutine()
    {
        if (m_spoofLocationRoutineRunning)
        {
            //LogUtil.WriteWarning("Spoof Update Location Routine already running");
            yield break;
        }

        LogUtil.WriteWarning("Starting spoof location service");
        m_spoofLocationRoutineRunning = true;

        yield return new WaitForSeconds(2);

        OnLocationServices?.Invoke(true);

        StartCoroutine(UpdateSpoofCompassRoutine());

        StartCoroutine(UpdateSpoofValuesRoutine());

        while (doSpoofCoordinates)
        {
            Coordinate coordinate = new Coordinate
            {
                latitude = spoofLatitude,
                longitude = spoofLongitude
            };

            OnLocationUpdateEvent?.Invoke(coordinate);

            yield return new WaitForSeconds(m_locationUpdateWait);
        }

        OnLocationServices?.Invoke(false);

        LogUtil.WriteWarning("Stopping spoof location service");
        m_spoofLocationRoutineRunning = false;
    }

    private IEnumerator UpdateSpoofValuesRoutine()
    {
        while (doSpoofCoordinates)
        {
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                spoofLongitude += 0.0001f * Time.deltaTime;
            else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                spoofLongitude -= 0.0001f * Time.deltaTime;

            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
                spoofLatitude += 0.0001f * Time.deltaTime;
            else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
                spoofLatitude -= 0.0001f * Time.deltaTime;

            yield return null;
        }
    }

    private IEnumerator UpdateSpoofCompassRoutine()
    {
        if (m_spoofCompassRoutineRunning)
        {
            //LogUtil.WriteWarning("Spoof Update Location Routine already running");
            yield break;
        }

        LogUtil.WriteWarning("Starting spoof compass service");
        m_spoofCompassRoutineRunning = true;

        while (doSpoofCoordinates)
        {
            OnCompassUpdateEvent?.Invoke(Time.time);

            yield return new WaitForSeconds(m_compassUpdateWait);
        }

        LogUtil.WriteWarning("Stopping spoof compass service");
        m_spoofCompassRoutineRunning = false;
    }
#endif

    private IEnumerator InitialiseLocationServiceRoutine()
    {
        LogUtil.Write("Initialising location service.");

        Input.location.Start();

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
        void grantAccessAction() => PermissionsManager.Instance.RequestPermission(PermissionType.LOCATION);
        PermissionsManager.Instance.OnPermissionAccepted += OnPermissionAccepted;
        PermissionsManager.Instance.OnPermissionAccepted += OnPermissionDeclined;
#else
        void grantAccessAction() => StartCoroutine(UpdateLocationRoutine());
#endif

        MessageManager.Instance.Show(
            "This game needs access to your location so you can start finding aliens. Can you grant permission?",
            "No",
            "Yep!",
            grantAccessAction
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