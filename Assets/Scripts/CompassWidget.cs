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

        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServices;
    }

    private void Update()
    {
#if UNITY_EDITOR
        float heading = Time.time / 10;
#else
        float accuracy = Input.compass.trueHeading;
#endif

        if (Mathf.Abs(heading - pointerTransform.localRotation.z) > 5)
            pointerTransform.DOBlendableLocalRotateBy(new Vector3(0, 0, heading), 0.5f, RotateMode.FastBeyond360);
    }

    private void OnLocationServices(bool enabled)
    {
        gameObject.SetActive(enabled);
    }
}
