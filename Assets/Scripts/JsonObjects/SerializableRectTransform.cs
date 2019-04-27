using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor;

[System.Serializable]
public class SerializableRectTransform : IJsonable { 

    // Properties to serialize
    [HideInInspector] public Vector3 localPosition;
    [HideInInspector] public Vector3 localScale;
    [HideInInspector] public Vector2 anchorMin, anchorMax;
    [HideInInspector] public Vector2 anchorPosition;
    [HideInInspector] public Vector2 sizeDelta;
    [HideInInspector] public Vector2 pivot;

    public SerializableRectTransform(RectTransform target)
    {
        localPosition = target.localPosition;
        localScale = target.localScale;
        anchorMin = target.anchorMin;
        anchorMax = target.anchorMax;
        anchorPosition = target.anchoredPosition;
        sizeDelta = target.sizeDelta;
        pivot = target.pivot;
    }

    public void ApplyTo(RectTransform target)
    {
        target.localPosition = localPosition;
        target.localScale = localScale;
        target.anchorMin = anchorMin;
        target.anchorMax = anchorMax;
        target.anchoredPosition = anchorPosition;
        target.sizeDelta = sizeDelta;
        target.pivot = pivot;
    }

    public bool CheckPropertiesValid()
    {
        return true;
    }
}
