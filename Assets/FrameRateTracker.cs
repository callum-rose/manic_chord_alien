using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrameRateTracker : MonoBehaviour, IInitialisable
{
    public bool Initialised { get; set; }


    public void Init()
    {

    }

    private IEnumerator TrackFrameRateRoutine()
    {


        while (true)
        {


            yield return new WaitForEndOfFrame();
        }
    }
}
