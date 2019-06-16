using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SignalWidget : MonoBehaviour
{
    [SerializeField] Vector2 accuracyBounds;
    [SerializeField] Color offColour, onColour;
    [SerializeField] List<Image> barImages;
    [SerializeField] TextMeshProUGUI strengthText;

    private void Awake()
    {
        DeviceLocationManager.OnLocationServices += OnLocationServices;

        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        DeviceLocationManager.OnLocationServices -= OnLocationServices;
    }

    private void Update()
    {
#if UNITY_EDITOR
        float accuracy = 20 * (1 + Mathf.Cos(Time.time / 10));
#else
        float accuracy = Input.location.lastData.horizontalAccuracy;
#endif
        int filledBarCount = Mathf.RoundToInt(Mathf.Lerp(0, barImages.Count, Mathf.InverseLerp(accuracyBounds.x, accuracyBounds.y, accuracy)));

        for (int i = 0; i < filledBarCount; i++)
            barImages[i].color = onColour;

        for (int i = filledBarCount; i < barImages.Count; i++)
            barImages[i].color = offColour;

        strengthText.text = string.Format("{0:0}", accuracy);
    }


    private void OnLocationServices(bool enabled)
    {
        gameObject.SetActive(enabled);
    }
}
