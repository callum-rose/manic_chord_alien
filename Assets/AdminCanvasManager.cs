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
        const double dist = 0.000001;

        Coordinate velCoord;
        switch(direction)
        {
            case DPad.Direction.UP:
                velCoord = new Coordinate(dist / 2, 0);
                break;
            case DPad.Direction.RIGHT:
                velCoord = new Coordinate(0, dist);
                break;
            case DPad.Direction.DOWN:
                velCoord = new Coordinate(-dist / 2, 0);
                break;
            case DPad.Direction.LEFT:
                velCoord = new Coordinate(0, -dist);
                break;
            default:
                velCoord = new Coordinate();
                break;
        }
        SettingsManager.SpoofCoordinate += velCoord;
    }
}
