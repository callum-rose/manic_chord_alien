using UnityEngine;
using System.Collections;

public abstract class ViewPassThroughData { }

public class EventInfoPassThroughData : ViewPassThroughData
{
    public FestEvent festEvent;
}

public class AlienPassThroughData : ViewPassThroughData
{
    public Alien alien;
    public View viewEnteredFrom;
}

public class InventoryPassThroughData : ViewPassThroughData
{
    public Item item;
}