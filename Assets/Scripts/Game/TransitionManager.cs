using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TransitionManager : Singleton<TransitionManager>
{
    [SerializeField] GameObject transitionCanvasObj;
    [SerializeField] Image transitionGradient;
    [SerializeField] Material gradientMat;

    private Sprite[] m_gradients;

    private void Awake()
    {
        m_gradients = Resources.LoadAll<Sprite>("Textures/Transitions");

        DontDestroyOnLoad(transitionCanvasObj);
    }

    public void Go()
    {
        if (m_gradients.Length == 0)
            return;

        transitionGradient.sprite = m_gradients[Random.Range(0, m_gradients.Length)];

        StopAllCoroutines();
        StartCoroutine(AnimateRoutine());
    }

    private IEnumerator AnimateRoutine()
    {
        gradientMat.SetFloat("_Value", 0);
        gradientMat.SetInt("_Invert", 1);

        yield return gradientMat.DOFloat(1, "_Value", 0.6f).SetEase(Ease.Linear);

        gradientMat.SetFloat("_Value", 0);
        gradientMat.SetInt("_Invert", 0);

        yield return new WaitForSeconds(0.25f);

        yield return gradientMat.DOFloat(1, "_Value", 0.6f).SetEase(Ease.Linear);
    }
}
