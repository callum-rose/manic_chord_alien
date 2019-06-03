using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Utils;

public class DeviceOrientationManager : MonoBehaviour
{
    public delegate void CompassEvent(float yAngle);
    public static event CompassEvent OnCompassUpdateEvent;

    private const float m_compassUpdateWait = 1;

    private bool m_compassBroadcastRoutineRunning;
    private bool m_compassRoutineRunning;

    private bool m_locationServiceActive;

    private Queue<float> m_headingDataPoints = new Queue<float>();
    private float m_filteredHeading;

    private List<float> m_compassDataWeights;
    private int MaxDataPoints => m_compassDataWeights.Count;

#if UNITY_EDITOR
    private bool m_spoofCompassRoutineRunning;

    private void OnValidate()
    {
        
    }
#endif

    private void Awake()
    {
        LogUtil.WriteError("WHAT!!!");

        m_compassDataWeights = new List<float>
        {
            1, 2, 4, 8, 16, 32, 64, 128, 256, 512
        };
        m_compassDataWeights = m_compassDataWeights
            .Select(f => f / m_compassDataWeights.Sum())
            .ToList();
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
        LogUtil.Write(1);

        m_locationServiceActive = enabled;

#if UNITY_EDITOR
        if (DeviceLocationManager.m_spoofLocationRoutineRunning)
        {
            StartCoroutine(UpdateSpoofCompassRoutine());
            return;
        }
#endif

        LogUtil.Write(2);

        Input.compass.enabled = m_locationServiceActive;

        if (SystemInfo.supportsGyroscope)
            Input.gyro.enabled = m_locationServiceActive;

        if (!m_locationServiceActive)
            return;

        LogUtil.Write(3);

        Input.compass.enabled = true;

        StartCoroutine(FilterCompassRoutine());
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

        while (m_locationServiceActive && Input.compass.enabled && Input.location.isEnabledByUser
#if UNITY_EDITOR
             && !DeviceLocationManager.m_spoofLocationRoutineRunning
#endif
        )
        {
            OnCompassUpdateEvent?.Invoke(Input.compass.trueHeading);

            LogUtil.Write(m_filteredHeading % 360);

            yield return new WaitForSeconds(m_compassUpdateWait);
        }

        Input.compass.enabled = false;

        LogUtil.Write("Stopping compass service");
        m_compassBroadcastRoutineRunning = false;
    }

    private IEnumerator FilterCompassRoutine()
    {
        if (m_compassRoutineRunning)
            yield break;

        m_compassRoutineRunning = true;

        LogUtil.Write();


        while (m_locationServiceActive && Input.compass.enabled && Input.location.isEnabledByUser
#if UNITY_EDITOR
             && !DeviceLocationManager.m_spoofLocationRoutineRunning
#endif
        )
        {
            // add new value
            m_headingDataPoints.Enqueue(Input.compass.trueHeading);

            if (m_headingDataPoints.Count < MaxDataPoints)
                continue;

            // remove old values
            while (m_headingDataPoints.Count > MaxDataPoints)
                m_headingDataPoints.Dequeue();

            // calc weighted sum
            List<float> dataPoints = m_headingDataPoints.ToList();
            List<float> weightedDataPoints = new List<float>(dataPoints.Count);
            for (int i = 0; i < m_headingDataPoints.Count; i++)
                weightedDataPoints[i] = dataPoints[i] * m_compassDataWeights[i];

            // set
            m_filteredHeading = weightedDataPoints.Sum();

            yield return null;
        }

        m_compassRoutineRunning = false;
    }

#if UNITY_EDITOR
    private IEnumerator UpdateSpoofCompassRoutine()
    {
        if (m_spoofCompassRoutineRunning)
        {
            //LogUtil.WriteWarning("Spoof Update Location Routine already running");
            yield break;
        }

        LogUtil.Write("Starting spoof compass service");
        m_spoofCompassRoutineRunning = true;

        while (DeviceLocationManager.m_spoofLocationRoutineRunning)
        {
            OnCompassUpdateEvent?.Invoke(Time.time % 360);

            yield return new WaitForSeconds(m_compassUpdateWait);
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