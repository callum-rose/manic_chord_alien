using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public struct StageSchedule
{
    public int StageId { get; set; }
    public string StageName { get; set; }
    public List<FestEvent> Events { get; set; }
}
