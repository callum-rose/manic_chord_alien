using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;

public class MapBoundsController : MonoBehaviour, IInitialisable {

    [SerializeField] Camera camera;
    [SerializeField] MapManager mapManager;
    [Space]
    [SerializeField] Vector2 size;

    private bool m_shouldRun;

    private CenterIntRect m_lastBounds;

    private Plane m_roundPlane = new Plane(Vector3.up, Vector3.zero);

    public void Init()
    {
        m_shouldRun = true;
    }

    private void Update()
    {
        if (m_shouldRun)
        {
            Ray ray = new Ray(camera.transform.position, camera.transform.forward);
            float distToPlane;
            if (m_roundPlane.Raycast(ray, out distToPlane))
            {
                Vector3 hitPoint = ray.GetPoint(distToPlane);
                UpdateShownMapBounds(hitPoint.XZ2XY());
            }
        }
    }

    private void UpdateShownMapBounds(Vector2 position)
    {
        Vector2Int intPos = mapManager.ConvertWorld2GridPos(position);

        CenterIntRect bounds = new CenterIntRect
        {
            centerX = intPos.x,
            centerY = intPos.y,
            width = Mathf.RoundToInt(size.x),
            height = Mathf.RoundToInt(size.y)
        };

        if (m_lastBounds == bounds)
            return;

        mapManager.ShowTerrainInBounds(bounds);

        m_lastBounds = bounds;
    }
}
