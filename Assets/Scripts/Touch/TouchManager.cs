using UnityEngine;
using System.Collections.Generic;

//public class TouchManager : Singleton<TouchManager>
//{
//    private Dictionary<int, MyTouch> m_finger2TouchDict = new Dictionary<int, MyTouch>();

//    private void Update()
//    {
//        foreach (Touch t in Input.touches)
//        {
//            if (!m_finger2TouchDict.ContainsKey(t.fingerId))
//                m_finger2TouchDict.Add(t.fingerId, new MyTouch(t));


//        }
//    }
//}

//public struct MyTouch
//{ 
//    public int Id { get; private set; }

//    public Vector2 InitialPosition { get; private set; }
//    public float InitialTime { get; private set; }

//    public Vector2 LifetimeDelta => Touch.position - InitialPosition;
//    public float LifetimeDuration => Time.unscaledTime - InitialTime;

//    public MyTouch(Touch touch)
//    {
//        Id = touch.fingerId;

//        InitialPosition = touch.position;
//        InitialTime = Time.unscaledTime;
//    }
//}
