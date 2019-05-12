using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(GameSetup))]
public class GameSetupEditor : Editor
{
    public override void OnInspectorGUI()
    {
        GameSetup setup = target as GameSetup;

        base.OnInspectorGUI();

        if (Application.isPlaying)
        {
            if (GUILayout.Button("Force Build"))
            {
                setup.Init();
            }
        }
    }
}
