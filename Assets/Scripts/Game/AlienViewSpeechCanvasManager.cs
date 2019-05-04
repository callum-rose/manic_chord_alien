using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AlienViewSpeechCanvasManager : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] TextMeshProUGUI speechText;

    private void Start()
    {
        StartCoroutine(WaitForSpeechCloseRoutine());
    }

    public void Setup(string message)
    {
        speechText.text = message;
    }

    private IEnumerator WaitForSpeechCloseRoutine()
    {
        yield return new WaitForSeconds(10);

        animator.SetTrigger("Hide");

        yield return new WaitForSeconds(1);

        animator.gameObject.SetActive(false);
    }
}
