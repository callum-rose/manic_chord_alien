using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EventInfoViewManager : DataObj<FestEvent> {

    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI stageText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] Button exitButton;

    private void Awake()
    {
        exitButton.onClick.AddListener(Close);
    }

    public override void Setup(FestEvent dataObj)
    {
        base.Setup(dataObj);

        titleText.text = DataObject.Name;
        timeText.text = string.Format("{0} {1:HH:mm} - {2:HH:mm}",
            DataObject.StartTime.DayOfWeek,
            DataObject.StartTime,
            DataObject.StartTime + dataObj.Duration);
        // TODO
        stageText.text = "Stage" + DataObject.Stage;
        descriptionText.text = DataObject.Description;
    }

    private void Close()
    {
        UIManager.Instance.ShowView(View.GAME);
    }
}
