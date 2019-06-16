using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PhotoTaker))]
public class PhotoTakerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        PhotoTaker photoTaker = target as PhotoTaker;

        base.OnInspectorGUI();

        GUILayout.BeginVertical();

        if (GUILayout.Button("Take Screenshot"))
        {
            photoTaker.TakeScreenShot();
        }

        GUILayout.EndVertical();
    }
}