using System.Collections;
using Utils;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using AngleSharp.Html.Parser;
using AngleSharp;
using AngleSharp;
using EasyMobile;

public class SettingsCanvasManager : MonoBehaviour
{
    [SerializeField] Toggle spoofLocationToggle;
    [SerializeField] TMP_InputField latitudeInputField, longitudeInputField;
    [SerializeField] MyButton sendLogsButton;
    [SerializeField] MyButton viewPrivacyPolicyButton;

    private void Awake()
    {
        spoofLocationToggle.onValueChanged.AddListener(isOn => SettingsManager.DoSpoofLocation = isOn);

        latitudeInputField.text = SettingsManager.SpoofCoordinate.latitude.ToString();
        longitudeInputField.text = SettingsManager.SpoofCoordinate.longitude.ToString();
        spoofLocationToggle.isOn = SettingsManager.DoSpoofLocation;

        latitudeInputField.onValueChanged.AddListener(s => ParseTextToCoord());
        longitudeInputField.onValueChanged.AddListener(s => ParseTextToCoord());

        sendLogsButton.OnClick += SendLogsButton_OnClick;
        viewPrivacyPolicyButton.OnClick += ViewPrivacyPolicyButton_OnClick;
    }

    private void ViewPrivacyPolicyButton_OnClick()
    {
        Application.OpenURL(@"https://www.iubenda.com/privacy-policy/51911123/full-legal");
    }

    private void SendLogsButton_OnClick()
    {
        //Sharing.ShareText("HI", "subject");
    }

    private void ParseTextToCoord()
    {
        double lat = double.Parse(latitudeInputField.text);
        double lon = double.Parse(longitudeInputField.text);
        SettingsManager.SpoofCoordinate = new Coordinate(lat, lon);
    }

    private IEnumerator GetPrivacyPolicyRoutine()
    {
        using (UnityWebRequest request = UnityWebRequest.Get("https://www.iubenda.com/api/privacy-policy/51911123/no-markup"))
        {
            yield return request.SendWebRequest();

            if (request.isNetworkError) // Error
            {
                LogUtil.WriteError(request.error);
            }
            else
            {
                IubendaResponseData response = JsonUtility.FromJson<IubendaResponseData>(request.downloadHandler.text);

                Privacy.ShowDefaultConsentDialog();
            }
        }
    }

    [System.Serializable]
    public struct IubendaResponseData
    {
        public string success;
        public string content;
    }
}