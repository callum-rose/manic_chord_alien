using UnityEngine;
using System.Collections;
using Utils;

public class MainSetup : MonoBehaviour
{
    [SerializeField] private SettingsManager settingsManager;
    [SerializeField] private DeviceLocationManager deviceLocationManager;
    [SerializeField] private AlienMeetManager alienMeetManager;
    [SerializeField] private ViewManager uiManager;
    [SerializeField] private EasyMobileInitialiser easyMobileInitialiser;
    [SerializeField] private MapDataManager mapDataManager;

    private void Start()
    {
        LogUtil.WriteWhiteSpace();
        LogUtil.Write("\nAPP START v: " + Application.version);

        Application.targetFrameRate = 30;

        (settingsManager as IInitialisable).Init();
        (deviceLocationManager as IInitialisable).Init();
        (alienMeetManager as IInitialisable).Init();
        (uiManager as IInitialisable).Init();
        (easyMobileInitialiser as IInitialisable).Init();
        (mapDataManager as IInitialisable).Init();
    }
}
