using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using CustomExtensions;
using DG.Tweening;
using TMPro;

public class MyButton : Selectable, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public delegate void ButtonEvent();
    public event ButtonEvent OnClick;

    protected RectTransform rectTransform;

    private bool m_isPointerInside;
    private bool m_isDrag;

    private ScrollRect m_parentScrollRect;

    protected override void Awake()
    {
        base.Awake();

        // if there is a scroll rect as a parent get it here so that drags initialised on this button can be passed to it
        m_parentScrollRect = transform.GetComponentInParent<ScrollRect>();
    }

    protected override void Start()
    {
        base.Start();

        rectTransform = transform as RectTransform;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);

        rectTransform.DOLocalMoveZ(10, 0.05f);

        m_isPointerInside = true;
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);

        rectTransform.DOLocalMoveZ(0, 0.05f);

        if (m_isPointerInside && !m_isDrag)
        {
            OnClick?.Invoke();
        }

        m_isPointerInside = false;
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        base.OnPointerEnter(eventData);

        m_isPointerInside = true;
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        base.OnPointerExit(eventData);

        m_isPointerInside = false;
    }

    public void ClearClickListeners()
    {
        OnClick = null;
    }

    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (m_parentScrollRect != null)
        {
            // pass drag upwards
            m_parentScrollRect.OnInitializePotentialDrag(eventData);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        m_isDrag = true;

        if (m_parentScrollRect != null)
        {
            // pass drag upwards
            m_parentScrollRect.OnBeginDrag(eventData);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (m_parentScrollRect != null)
        {
            // pass drag upwards
            m_parentScrollRect.OnDrag(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        m_isDrag = false;

        if (m_parentScrollRect != null)
        {
            // pass drag upwards
            m_parentScrollRect.OnEndDrag(eventData);
        }
    }
}
