using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScheduleTimeScaleUIElement : MonoBehaviour {

    [SerializeField] RectTransform timeMarkerPrefab;

    private void Start()
    {
        for (int i = 0; i < 24; i++)
        {
            RectTransform newMarker = Instantiate(timeMarkerPrefab, transform);
            newMarker.sizeDelta = new Vector2(FestEventUIElement.pixelsPerHour, 0);
        }
    }
}
