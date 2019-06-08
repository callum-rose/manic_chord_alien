using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode, RequireComponent(typeof(RectTransform))]
public class FitToSafeScreenArea : MonoBehaviour
{
#if !UNITY_EDITOR
    private void OnEnable()
    {
        if (Screen.safeArea == default)
            return;

        if (Screen.safeArea.width == 0 || Screen.safeArea.height == 0)
            return;

        RectTransform rectTrans = transform as RectTransform;
        rectTrans.anchorMin = Vector2.zero;
        rectTrans.anchorMax = Vector2.zero;

        rectTrans.anchoredPosition = Screen.safeArea.min;
        rectTrans.sizeDelta = Screen.safeArea.size;
    }
#endif
}
