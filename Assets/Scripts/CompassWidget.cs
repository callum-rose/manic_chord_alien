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
        DeviceLocationManager.OnCompassUpdateEvent += OnCompassEvent;

        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServices;
        DeviceLocationManager.OnCompassUpdateEvent -= OnCompassEvent;
    }

    private void OnLocationServices(bool enabled)
    {
        gameObject.SetActive(enabled);
    }

    private void OnCompassEvent(float heading)
    {
        pointerTransform.DOBlendableLocalRotateBy(new Vector3(0, 0, heading * Mathf.PI / 180), 0.5f, RotateMode.FastBeyond360);
    }
}
