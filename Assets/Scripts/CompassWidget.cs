using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CompassWidget : MonoBehaviour
{
    [SerializeField] RectTransform pointerTransform;
    [SerializeField] MyButton button;

    private Vector3 m_initialPointerScale;
    private bool m_isTweening = false;

    private void Awake()
    {
        DeviceLocationManager.OnLocationServices += OnLocationServices;
        DeviceOrientationManager.OnCompassUpdateEvent += OnCompassEvent;
        SettingsManager.OnSettingChange += SettingsManager_OnSettingChange;

        m_initialPointerScale = pointerTransform.localScale;

        button.OnClick += Button_OnClick;
    }

    private void Start()
    {
        SetActive(SettingsManager.UseCompassView);
    }

    private void OnDestroy()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServices;
        DeviceOrientationManager.OnCompassUpdateEvent -= OnCompassEvent;
        SettingsManager.OnSettingChange -= SettingsManager_OnSettingChange;
    }

    private void OnLocationServices(bool enabled)
    {
    }

    private void OnCompassEvent(float heading)
    {
        if (!SettingsManager.UseCompassView)
            return;

        if (m_isTweening)
            return;

        pointerTransform.rotation = Quaternion.Euler(0, 0, heading);
    }

    private void SettingsManager_OnSettingChange()
    {
        SetActive(SettingsManager.UseCompassView);
    }

    private void Button_OnClick()
    {
        SettingsManager.UseCompassView = !SettingsManager.UseCompassView;
    }

    private void SetActive(bool active)
    {
        if (active)
        {
            if (pointerTransform.localScale.x > 0)
                return;


            m_isTweening = true;
            pointerTransform.DOScale(m_initialPointerScale, 0.5f)
                .SetEase(Ease.OutCubic)
                .OnComplete(() => m_isTweening = false);
            pointerTransform.DOBlendableLocalRotateBy(new Vector3(0, 0, 180), 0.5f).SetRelative();

            // wobble
            transform.DOPunchScale(Vector3.one * 0.25f, 0.5f);
        }
        else
        {
            if (pointerTransform.localScale.x == 0)
                return;

            m_isTweening = true;
            pointerTransform.DOScale(0, 0.5f)
                .SetEase(Ease.Linear)
                .OnComplete(() => m_isTweening = false);
            pointerTransform.DOLocalRotate(new Vector3(0, 0, 180), 0.5f).SetRelative();

            // wobble
            transform.DOPunchScale(Vector3.one * 0.25f, 0.5f);
        }
    }
}
