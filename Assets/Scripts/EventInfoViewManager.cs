using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class EventInfoViewManager : SceneSetup {

    [SerializeField] TMP_InputField nameInput;
    [SerializeField] TMP_InputField timeInput;
    [SerializeField] TMP_InputField durationInput;
    [SerializeField] TMP_InputField locationInput;
    [SerializeField] TMP_InputField descriptionInput;
    [Space]
    [SerializeField] MyButton doneButton;

    private FestEvent m_event;

    private void Awake()
    {
        //nameInput.onEndEdit.AddListener(s => UpdateEvent(s));
        //timeInput.onEndEdit.AddListener(s => UpdateEvent(s));
        //durationInput.onEndEdit.AddListener(s => UpdateEvent(s));
        //locationInput.onEndEdit.AddListener(s => UpdateEvent(s));
        //descriptionInput.onEndEdit.AddListener(s => UpdateEvent(s));

        doneButton.OnClick += UpdateEvent;
    }

    public override void Init(ViewPassThroughData data)
    {
        EventInfoPassThroughData eventData = data as EventInfoPassThroughData;

        nameInput.text = eventData.festEvent.Name;
        timeInput.text = eventData.festEvent.StartTime.ToString();
        durationInput.text = eventData.festEvent.Duration.TotalMinutes.ToString();
        locationInput.text = eventData.festEvent.Location;
        descriptionInput.text = eventData.festEvent.Description;
    }

    public void UpdateEvent()
    {
        DateTime date;
        if (!DateTime.TryParse(timeInput.text, out date))
        {
            MessageManager.Instance.Show("The date and time needs to be in the format DD/MM/YYYY HH:MM", "Got it");
            timeInput.text = m_event.StartTime.ToString();
            return;
        }

        double duration;
        if (!double.TryParse(durationInput.text, out duration))
        {
            MessageManager.Instance.Show("The duration needs to be a number", "Got it");
            durationInput.text = m_event.Duration.TotalMinutes.ToString();
            return;
        }

        m_event = new FestEvent(nameInput.text, date, new TimeSpan(0, (int)duration, 0), locationInput.text, descriptionInput.text, 1);

        ViewManager.Instance.BackView();
    }

    private void Close()
    {
        ViewManager.Instance.ShowView(View.GAME);
    }
}
