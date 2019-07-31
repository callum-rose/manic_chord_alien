using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class MessageManager : Singleton<MessageManager>
{
    [SerializeField] MessageCanvasManager messageCanvasPrefab;

    public void Show(string message, string firstButtonMessage, string secondButtonMessage, Action secondButtonAction = null, Action firstButtonAction = null)
    {
        MessageCanvasManager newMessageCanvas = Instantiate(messageCanvasPrefab);
        DontDestroyOnLoadManager.DontDestroy(newMessageCanvas.gameObject);
        newMessageCanvas.SetupAndShow(message, firstButtonMessage, secondButtonMessage, secondButtonAction, firstButtonAction);
    }

    public void Show(string message, string firstButtonMessage, Action firstButtonAction = null)
    {
        MessageCanvasManager newMessageCanvas = Instantiate(messageCanvasPrefab);
        DontDestroyOnLoadManager.DontDestroy(newMessageCanvas.gameObject);
        newMessageCanvas.SetupAndShow(message, firstButtonMessage, firstButtonAction);
    }
}
