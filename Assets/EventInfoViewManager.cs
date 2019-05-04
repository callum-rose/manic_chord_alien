using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EventInfoViewManager : SceneSetup {

    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI stageText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] Button exitButton;
    
    private void Awake()
    {
        exitButton.onClick.AddListener(Close);
    }

    public override void Init(ViewPassThroughData data)
    {
        EventInfoPassThroughData eventData = data as EventInfoPassThroughData;

        titleText.text = eventData.festEvent.Name;
        timeText.text = string.Format("{0} {1:HH:mm} - {2:HH:mm}",
            eventData.festEvent.StartTime.DayOfWeek,
            eventData.festEvent.StartTime,
            eventData.festEvent.StartTime + eventData.festEvent.Duration);
        // TODO
        stageText.text = "Stage" + eventData.festEvent.Stage;
        descriptionText.text = eventData.festEvent.Description;
    }

    private void Close()
    {
        ViewManager.Instance.ShowView(View.GAME);
    }
}
