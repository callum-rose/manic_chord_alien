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

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            ShowScore(Random.Range(50, 100), FindObjectOfType<PlayerUfoAnimator>().transform.position);
        }
    }

    public void ShowScore(int score, Vector3 fromPoint)
    {
        Vector2 screenTransPoint = gameCam.WorldToScreenPoint(fromPoint);
        gameCam.screen

        TextMeshProUGUI newScoreText = Instantiate(scoreTextPrefab, container);
        newScoreText.text = score.ToString();

        RectTransform rectTrans = newScoreText.transform as RectTransform;

        rectTrans.localPosition = fromPoint.SetZ(0) - new Vector3(Screen.width / 2, Screen.height / 2, 0);

        // animate
        Sequence seq = DOTween.Sequence();
        seq.Append(rectTrans.DOScale(0, 0.2f).From());
        seq.Append(rectTrans.DOLocalMove(new Vector2(-Screen.width/2, Screen.height/2), 0.5f));
        seq.Append(rectTrans.DOScale(0, 0.2f));

        seq.OnComplete(() => Destroy(newScoreText.gameObject));

        seq.Play();
    }
}
