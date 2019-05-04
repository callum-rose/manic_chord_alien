using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using CustomExtensions;
using DG.Tweening;

public class MyButton : Selectable
{
    public delegate void ButtonEvent();
    public event ButtonEvent OnClick;

    protected RectTransform rectTransform;

    private bool m_isPointerInside;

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

        if (m_isPointerInside)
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
}
