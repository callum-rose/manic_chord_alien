using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EasyMobile;

public class SettingsCanvasManager : MonoBehaviour
{
    [SerializeField] Toggle spoofLocationToggle;
    [SerializeField] TMP_InputField latitudeInputField, longitudeInputField;
    [SerializeField] MyButton sendLogsButton;

    private void Awake()
    {
        spoofLocationToggle.onValueChanged.AddListener(isOn => SettingsManager.DoSpoofLocation = isOn);

        latitudeInputField.text = SettingsManager.SpoofCoordinate.latitude.ToString();
        longitudeInputField.text = SettingsManager.SpoofCoordinate.longitude.ToString();
        spoofLocationToggle.isOn = SettingsManager.DoSpoofLocation;

        latitudeInputField.onValueChanged.AddListener(s => ParseTextToCoord());
        longitudeInputField.onValueChanged.AddListener(s => ParseTextToCoord());

        sendLogsButton.OnClick += SendLogsButton_OnClick;
    }

    private void SendLogsButton_OnClick()
    {
        Sharing.ShareText("HI", "subject");
    }

    private void ParseTextToCoord()
    {
        double lat = double.Parse(latitudeInputField.text);
        double lon = double.Parse(longitudeInputField.text);
        SettingsManager.SpoofCoordinate = new Coordinate(lat, lon);
    }
}
