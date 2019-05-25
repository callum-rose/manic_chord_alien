using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;
using DG.Tweening;

public class PlayerRotation : MonoBehaviour
{
    [SerializeField] Transform playerTransform;

    public delegate void PlayerRotationEvent(float yAngle);
    public static event PlayerRotationEvent OnPlayerTargetRotationChangeEvent;

    private Vector2 m_prevTargetPosition;

    private void Start()
    {
        OnPlayerTargetRotationChangeEvent?.Invoke(0);
    }

    private void OnEnable()
    {
        DeviceOrientationManager.OnCompassUpdateEvent += OnDeviceRotationUpdate;
    }

    private void OnDisable()
    {
        DeviceOrientationManager.OnCompassUpdateEvent -= OnDeviceRotationUpdate;
    }

    private void OnDestroy()
    {
        DeviceOrientationManager.OnCompassUpdateEvent -= OnDeviceRotationUpdate;
    }

    private void OnDeviceRotationUpdate(float yAngle)
    {
        playerTransform.DORotate(new Vector3(0, yAngle, 0), 0.5f, RotateMode.FastBeyond360);
        //playerTransform.forward = Vector2.up
        //        .Rotate(yAngle * Mathf.PI / 180)
        //        .XY2XZ();
    }
}
