using UnityEngine;
using System.Collections;
using Utils;

public class MainSetup : MonoBehaviour
{
    [SerializeField] private DeviceLocationManager deviceLocationManager;
    [SerializeField] private AlienMeetManager alienMeetManager;
    [SerializeField] private ViewManager uiManager;
    [SerializeField] private EasyMobileInitialiser easyMobileInitialiser;

    private void Start()
    {
        LogUtil.Write("\nAPP START v: " + Application.version);

        Application.targetFrameRate = 60;
        Input.simulateMouseWithTouches = true;

        deviceLocationManager.Init();
        alienMeetManager.Init();
        uiManager.Init();
        easyMobileInitialiser.Init();
    }
}
