using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;

public class TransitionManager : Singleton<TransitionManager>
{
    [SerializeField] GameObject transitionCanvasObj;
    [SerializeField] Image transitionGradient;
    [SerializeField] Material gradientMat;

    private Sprite[] m_gradients;

    private void Awake()
    {
        m_gradients = Resources.LoadAll<Sprite>("Textures/Transitions");

        DontDestroyOnLoadManager.DontDestroy(transitionCanvasObj);
    }

    public void Go(Action midPointAction = null)
    {
        if (m_gradients.Length == 0)
            return;

        transitionGradient.sprite = m_gradients[UnityEngine.Random.Range(0, m_gradients.Length)];

        StopAllCoroutines();
        StartCoroutine(AnimateRoutine(midPointAction));
    }

    private IEnumerator AnimateRoutine(Action midPointAction)
    {
        const float length = 0.2f;

        gradientMat.DOKill();

        gradientMat.SetFloat("_Value", 0);
        gradientMat.SetInt("_Invert", 1);

        gradientMat.DOFloat(1, "_Value", length).SetEase(Ease.Linear);
        yield return new WaitForSeconds(length);

        midPointAction?.Invoke();

        gradientMat.SetFloat("_Value", 0);
        gradientMat.SetInt("_Invert", 0);

        yield return new WaitForSeconds(0.25f);

        yield return gradientMat.DOFloat(1, "_Value", length).SetEase(Ease.Linear);
    }
}
