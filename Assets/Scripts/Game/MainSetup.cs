using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MainSetup : MonoBehaviour
{
    [SerializeField] private DeviceLocationManager deviceLocationManager;
    [SerializeField] private AlienMeetManager alienMeetManager;
    [SerializeField] private ViewManager uiManager;
    [SerializeField] private EasyMobileInitialiser easyMobileInitialiser;

    private void Start()
    {
        Application.targetFrameRate = 60;
        Input.simulateMouseWithTouches = true;

        deviceLocationManager.Init();
        alienMeetManager.Init();
        uiManager.Init();
        easyMobileInitialiser.Init();
    }
}
