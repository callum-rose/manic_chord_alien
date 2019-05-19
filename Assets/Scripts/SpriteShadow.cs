using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteShadow : MonoBehaviour
{
    private SpriteRenderer sr;

    private const float m_maxHeight = 5;

    private void LateUpdate()
    {
        transform.position = transform.parent.position.SetY(0.05f);
        transform.localScale = Vector3.one * Mathf.Clamp01((m_maxHeight - transform.parent.position.y) / m_maxHeight);
        transform.rotation = Quaternion.Euler(90, 0, 0);
    }
}
