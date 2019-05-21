using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using CustomExtensions;

public class PointsCanvas : Singleton<PointsCanvas>
{
    [SerializeField] Camera gameCam;
    [SerializeField] TextMeshProUGUI scoreTextPrefab;
    [SerializeField] RectTransform container;
    [SerializeField] RectTransform targetTrans;

    public void ShowScore(int score, Vector3 fromPoint)
    {
        Vector2 screenTransPoint = gameCam.WorldToScreenPoint(fromPoint);

        TextMeshProUGUI newScoreText = Instantiate(scoreTextPrefab, container);
        newScoreText.text = score.ToString();

        RectTransform rectTrans = newScoreText.transform as RectTransform;

        rectTrans.anchoredPosition = screenTransPoint;

        // animate
        Sequence seq = DOTween.Sequence();
        seq.Append(rectTrans.DOScale(0, 0.2f).From());
        seq.Append(rectTrans.DOAnchorPos(targetTrans.anchoredPosition, 0.5f));
        seq.Append(rectTrans.DOScale(0, 0.2f));

        seq.OnComplete(() => Destroy(newScoreText.gameObject));

        seq.Play();
    }
}
