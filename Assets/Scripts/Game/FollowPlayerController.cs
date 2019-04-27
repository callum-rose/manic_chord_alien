using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using CustomExtensions;

public class FollowPlayerController : MonoBehaviour {

    [SerializeField] Transform playerTrans;
    [SerializeField] Vector3 offset;
    //[SerializeField, Range(0, Mathf.PI * 2)] float rotation;

    private void LateUpdate()
    {
        Vector3 targetPos = playerTrans.position + offset;
        transform.position += (targetPos - transform.position) / 50;
        transform.LookAt(playerTrans, Vector3.up);
    }
}
