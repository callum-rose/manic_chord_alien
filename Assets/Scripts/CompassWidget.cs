using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CompassWidget : MonoBehaviour
{
    [SerializeField] RectTransform pointerTransform;

    private void Awake()
    {
        DeviceLocationManager.OnLocationServices += OnLocationServices;
        DeviceOrientationManager.OnCompassUpdateEvent += OnCompassEvent;

        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServices;
        DeviceOrientationManager.OnCompassUpdateEvent -= OnCompassEvent;
    }

    private void OnLocationServices(bool enabled)
    {
        gameObject.SetActive(enabled);
    }

    private void OnCompassEvent(float heading)
    {
        pointerTransform.rotation = Quaternion.Euler(0, 0, heading);
        //pointerTransform.DORotate(new Vector3(0, 0, heading), 0.5f, RotateMode.FastBeyond360);
    }
}
