using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode, RequireComponent(typeof(RectTransform))]
public class FitToSafeScreenArea : MonoBehaviour
{
//    private void OnEnable()
//    {
//#if UNITY_EDITOR
//        if (!Application.isPlaying)
//            return;
//#endif

//        Utils.LogUtil.Write(Screen.safeArea);

//        if (Screen.safeArea == default)
//            return;

//        if (Screen.safeArea.width == 0 || Screen.safeArea.height == 0)
//            return;

//        RectTransform rectTrans = transform as RectTransform;
//        rectTrans.anchorMin = Vector2.one * 0.5f;
//        rectTrans.anchorMax = Vector2.one * 0.5f;

//        rectTrans.pivot = Vector2.one * 0.5f;
//        rectTrans.sizeDelta = Screen.safeArea.size;
//        rectTrans.anchoredPosition = Screen.safeArea.min;
//    }
}
