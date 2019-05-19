using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;

public class PlayerUfoAnimator : MonoBehaviour
{
    [SerializeField] Transform innerContainer;

    private Vector3 m_lastPos;

    private void Update()
    {
        // spin insde
        innerContainer.Rotate(Vector3.up, 1, Space.Self);

        // tilt outside
        //Vector3 speed = transform.position - m_lastPos;
        //transform.up = Vector3.up + speed.SetY(0) * 0.5f;

        // bob
        innerContainer.localPosition = Vector3.up * (0.5f + 0.25f * (1 + Mathf.Cos(Time.time)));

        // set last pos
        m_lastPos = transform.position;
    }
}
