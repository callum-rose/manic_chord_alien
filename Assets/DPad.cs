using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class DPad : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] RectTransform joyTrans;

    public delegate void DPadEvent(Vector2 delta);
    public event DPadEvent OnPress;

    private const float m_maxMagnitude = 200;

    private bool m_pointerDown;

    public void OnPointerDown(PointerEventData eventData)
    {
        m_pointerDown = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        m_pointerDown = false;
        joyTrans.DOAnchorPos(Vector2.zero, 0.25f);
        joyTrans.rotation = Quaternion.identity;
    }

    private void Update()
    {
        if (!m_pointerDown)
            return;

        if (Input.touchCount == 0)
            return;

        Vector2 posFromCenter = Input.touches[0].position - (Vector2)(transform as RectTransform).position;

        if (posFromCenter.magnitude > m_maxMagnitude)
            posFromCenter = posFromCenter.normalized * m_maxMagnitude;

        Vector2 delta = posFromCenter / m_maxMagnitude;

        OnPress?.Invoke(delta);
        
        // set joy
        joyTrans.anchoredPosition = posFromCenter;
        joyTrans.rotation = Quaternion.Euler(new Vector3(delta.y, -delta.x) * 40);
    }

    public enum Direction
    {
        UP, DOWN, LEFT, RIGHT
    }
}
