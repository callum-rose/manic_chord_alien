using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DPad : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler
{
    [SerializeField] GameObject leftArrow, upArrow, rightArrow, downArrow;

    public delegate void DPadEvent(Direction direction);
    public event DPadEvent OnPress;

    private bool m_pointerDown;
    private GameObject m_currentPointerGameObj;

    public void OnPointerDown(PointerEventData eventData)
    {
        m_pointerDown = true;

        m_currentPointerGameObj = eventData.pointerEnter.gameObject;
    }

    private void Update()
    {
        if (m_currentPointerGameObj == null)
            return;

        if (m_currentPointerGameObj == leftArrow)
        {
            OnPress?.Invoke(Direction.LEFT);
        }
        else if (m_currentPointerGameObj == upArrow)
        {
            OnPress?.Invoke(Direction.UP);
        }
        else if(m_currentPointerGameObj == rightArrow)
        {
            OnPress?.Invoke(Direction.RIGHT);
        }
        else if (m_currentPointerGameObj == downArrow)
        {
            OnPress?.Invoke(Direction.DOWN);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        m_pointerDown = false;
        m_currentPointerGameObj = null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!m_pointerDown)
            return;

        m_currentPointerGameObj = eventData.pointerEnter.gameObject;
    }

    public enum Direction
    {
        UP, DOWN, LEFT, RIGHT
    }
}
