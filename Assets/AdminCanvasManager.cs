using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdminCanvasManager : MonoBehaviour
{
    [SerializeField] DPad dPad;

    private void Awake()
    {
        dPad.OnPress += DPad_OnPress;
    }

    private void DPad_OnPress(DPad.Direction direction)
    {
        const float dist = 0.00001f;

        switch(direction)
        {
            case DPad.Direction.UP:
                SettingsManager.SpoofLatitude += dist / 2;
                break;
            case DPad.Direction.RIGHT:
                SettingsManager.SpoofLongitude += dist;
                break;
            case DPad.Direction.DOWN:
                SettingsManager.SpoofLatitude -= dist / 2;
                break;
            case DPad.Direction.LEFT:
                SettingsManager.SpoofLongitude -= dist;
                break;
        }
    }
}
