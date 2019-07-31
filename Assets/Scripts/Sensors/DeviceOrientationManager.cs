#define TEST_COMPASS

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Utils;
using CustomExtensions;

public class DeviceOrientationManager : MonoBehaviour, IInitialisable
{
    public delegate void CompassEvent(float yAngle);
    public static event CompassEvent OnCompassUpdateEvent;

    private float m_lowPassFilter = 0.1f;
    private float m_rotationChangeThreshold = 0;

    private bool m_compassBroadcastRoutineRunning;

    private bool m_locationServiceActive;

    private Queue<Quaternion> m_prevQuats = new Queue<Quaternion>();

#if UNITY_EDITOR
    private bool m_spoofCompassRoutineRunning;

    private void OnValidate()
    {
        
    }
#endif

    public bool Initialised { get; set; }

    public void Init()
    {
        Utils.LogUtil.Write();

        m_lowPassFilter = GameDataManager.Instance.Data.compassLowPassFilter;
        m_rotationChangeThreshold = GameDataManager.Instance.Data.compassRotationChangeThreshold;

        Initialised = true;
    }

    private void OnEnable()
    {
        DeviceLocationManager.OnLocationServices += OnLocationServices;
    }

    private void OnDisable()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServices;
    }

    private void OnDestroy()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServices;
    }

    private void OnLocationServices(bool enabled)
    {
        m_locationServiceActive = enabled;

#if UNITY_EDITOR && !TEST_COMPASS
        if (DeviceLocationManager.m_spoofLocationRoutineRunning)
        {
            StartCoroutine(UpdateSpoofCompassRoutine());
            return;
        }
#endif

        Input.compass.enabled = m_locationServiceActive;

        if (SystemInfo.supportsGyroscope)
            Input.gyro.enabled = m_locationServiceActive;

        if (!m_locationServiceActive)
            return;
            
        StartCoroutine(CompassBroadcastRoutine());
    }

    private IEnumerator CompassBroadcastRoutine()
    {
        if (m_compassBroadcastRoutineRunning)
        {
            //LogUtil.WriteWarning("Spoof Update Location Routine already running");
            yield break;
        }

        LogUtil.Write("Starting compass service");
        m_compassBroadcastRoutineRunning = true;

        Input.compass.enabled = true;

        Quaternion lastQuat = Quaternion.identity;

        while (m_locationServiceActive
#if !TEST_COMPASS
             && Input.compass.enabled && Input.location.isEnabledByUser
#if UNITY_EDITOR
            && !SettingsManager.DoSpoofLocation
#endif
#endif
            )
        {
#if TEST_COMPASS
            Input.compass.enabled = true;
#endif

            // make filter less sensitive if device z isn't pointing up
            float sensitivityFactor = Mathf.Lerp(0.1f, 1, Mathf.Abs(Input.acceleration.z));

            // turn compass into quaternion
            Quaternion newQuat = Quaternion.Euler(0, Input.compass.trueHeading, 0);
            // filter
            Quaternion filteredQuat = Quaternion.Slerp(lastQuat, newQuat, m_lowPassFilter * sensitivityFactor);

            if (Quaternion.Angle(newQuat, filteredQuat) > m_rotationChangeThreshold)
            {
                // get y angle
                float filteredHeading = filteredQuat.eulerAngles.y;

                OnCompassUpdateEvent?.Invoke(filteredHeading);

                lastQuat = filteredQuat;
            }

            yield return null;
        }

        Input.compass.enabled = false;

        LogUtil.Write("Stopping compass service");
        m_compassBroadcastRoutineRunning = false;
    }

#if UNITY_EDITOR && !TEST_COMPASS
    private IEnumerator UpdateSpoofCompassRoutine()
    {
        if (m_spoofCompassRoutineRunning)
        {
            //LogUtil.WriteWarning("Spoof Update Location Routine already running");
            yield break;
        }

        LogUtil.Write("Starting spoof compass service");
        m_spoofCompassRoutineRunning = true;

        while (SettingsManager.DoSpoofLocation)
        {
            OnCompassUpdateEvent?.Invoke(Time.time);

            yield return null;
        }

        LogUtil.Write("Stopping spoof compass service");
        m_spoofCompassRoutineRunning = false;
    }
#endif

    private Quaternion GyroToUnity(Quaternion q)
    {
        return new Quaternion(q.x, q.y, -q.z, -q.w);
    }
}