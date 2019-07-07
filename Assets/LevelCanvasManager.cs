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

    private bool m_shownShowSFSCouncilMessage;

    private void Awake()
    {
        closeButton.OnClick += OnExitButtonClick;

        m_shownShowSFSCouncilMessage = PlayerPrefs.GetInt("ShownSFSCouncil", 0) == 1;
    }

    private void Start()
    {
        GetComponent<Canvas>().worldCamera = GameObject.FindGameObjectWithTag("UICamera").GetComponent<Camera>();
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

        if (StatsManager.Instance.CurrentLevelNum <= 1 && !m_shownShowSFSCouncilMessage)
        {
            // first level up
            MessageManager.Instance.Show("Nice work! There are 6 levels in total. If you get to level 6 please show a member of the SFS council!", "Sweet!");
            PlayerPrefs.SetInt("ShownSFSCouncil", 1);
            m_shownShowSFSCouncilMessage = true;
        }

        if (StatsManager.Instance.IsAtMaxLevel)
        {
            MessageManager.Instance.Show("Amazing job explorer! You've reached the highest level! Go and show this to someone on the SFS council!", "I'm the best!");
        }
    }
}
