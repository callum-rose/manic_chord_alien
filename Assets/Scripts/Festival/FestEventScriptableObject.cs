using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Utils;

[System.Serializable]
[CreateAssetMenu(fileName = "FestEvent")]
public class FestEventScriptableObject : ScriptableObject
{
    [SerializeField] string name;
    [SerializeField] string startTime;
    [SerializeField] int duration;
    [SerializeField] int stageId;
    [SerializeField] string description;

    public FestEvent GetEvent()
    {
        if (!DateTime.TryParse(startTime, out DateTime time))
        {
            LogUtil.WriteError("Time '" + startTime + "' is in not in a parsable format");
            return default;
        }

        return new FestEvent(
            name,
            time,
            new TimeSpan(0, duration, 0),
            stageId.ToString(),
            description,
            -1
        );
    }
}
