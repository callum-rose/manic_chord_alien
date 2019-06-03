using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsCanvasManager : MonoBehaviour
{
    [SerializeField] Toggle spoofLocationToggle;
    [SerializeField] TMP_InputField latitudeInputField, longitudeInputField;

    private void Awake()
    {
        spoofLocationToggle.onValueChanged.AddListener(isOn => SettingsManager.SpoofLocation = isOn);

        latitudeInputField.onValueChanged.AddListener(text => SettingsManager.SpoofLatitude = float.Parse(text));
        longitudeInputField.onValueChanged.AddListener(text => SettingsManager.SpoofLongitude = float.Parse(text));
    }

    private void Start()
    {
        spoofLocationToggle.isOn = SettingsManager.SpoofLocation;
        latitudeInputField.text = SettingsManager.SpoofLatitude.ToString();
        longitudeInputField.text = SettingsManager.SpoofLongitude.ToString();
    }
}
