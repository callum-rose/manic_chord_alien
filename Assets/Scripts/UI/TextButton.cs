using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextButton : MyButton
{
    [SerializeField] TextMeshProUGUI buttonText;

    public string Text
    {
        get => buttonText.text;
        set
        {
            buttonText.text = value;
        }
    }
}
