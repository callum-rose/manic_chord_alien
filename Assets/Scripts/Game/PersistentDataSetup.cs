using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PersistentDataSetup : MonoBehaviour
{
    [SerializeField] DeviceLocationManager deviceLocationManager;
    [SerializeField] AlienMeetManager alienMeetManager;
    [SerializeField] UIManager uiManager;
    [SerializeField] EasyMobileInitialiser easyMobileInitialiser;

    private void Start()
    {
        deviceLocationManager.Init();
        alienMeetManager.Init();
        uiManager.Init();
        easyMobileInitialiser.Init();
    }
}
