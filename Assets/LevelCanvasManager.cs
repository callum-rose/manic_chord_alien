using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;

public class LevelCanvasManager : MonoBehaviour
{
    [SerializeField] LevelPanel levelPanel;
    [SerializeField] Animator animator;
    [SerializeField] MyButton closeButton;
    [Space]
    [SerializeField] RectTransform pointsEventContainer;
    [SerializeField] PointsEventObj pointsEventObjPrefab;

    private void Awake()
    {
        closeButton.OnClick += OnExitButtonClick;
    }

    public void Setup(Queue<PointEvent> pointEventsQueue)
    {
        pointsEventContainer.DestroyAllChildren();

        foreach (PointEvent p in pointEventsQueue)
        {
            PointsEventObj po = Instantiate(pointsEventObjPrefab, pointsEventContainer);
            po.Setup(p);
        }

        levelPanel.Init();

        StartCoroutine(AnimAbsorbPointsRoutine());
    }

    private IEnumerator AnimAbsorbPointsRoutine()
    {
        yield return new WaitForSeconds(3);

        animator.SetTrigger("absorb_point_events");


    }


    public void OnAnimationEnd()
    {
        Destroy(gameObject);
    }

    private void OnExitButtonClick()
    {
        animator.SetTrigger("exit");
    }
}
