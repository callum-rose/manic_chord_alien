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
        spoofLocationToggle.onValueChanged.AddListener(isOn => SettingsManager.DoSpoofLocation = isOn);

        latitudeInputField.onValueChanged.AddListener(s => ParseTextToCoord());
        longitudeInputField.onValueChanged.AddListener(s => ParseTextToCoord());
    }

    private void Start()
    {
        spoofLocationToggle.isOn = SettingsManager.DoSpoofLocation;
        latitudeInputField.text = SettingsManager.SpoofCoordinate.latitude.ToString();
        longitudeInputField.text = SettingsManager.SpoofCoordinate.longitude.ToString();
    }

    private void ParseTextToCoord()
    {
        double lat = double.Parse(latitudeInputField.text);
        double lon = double.Parse(longitudeInputField.text);
        SettingsManager.SpoofCoordinate = new Coordinate(lat, lon);
    }
}
