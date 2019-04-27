using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Reflection;

//[CustomEditor(typeof(MainUIManager))]
//public class MainUIManagerEditor : Editor {



//    public override void OnInspectorGUI()
//    {
//        MainUIManager mainUIManager = target as MainUIManager;

//        DrawDefaultInspector();

//        if (GUILayout.Button("Save State"))
//        {
//            FieldInfo[] fields = mainUIManager.GetType().GetFields();
//            foreach (FieldInfo f in fields)
//            {
//                if (f.FieldType == typeof(RectTransform))
//                {
//                    RectTransform rt = f.GetValue(mainUIManager) as RectTransform;
//                    SerializableRectTransform srt = new SerializableRectTransform(rt);

//                    string directory = Utils.FileUtil.resourcesPath + "/UILayouts/Main/" + mainUIManager.state;
//                    Utils.FileUtil.SaveAsJson(directory, f.Name, srt);
//                }
//            }
//        }

//        if (GUILayout.Button("Set State"))
//        {
//            FieldInfo[] fields = mainUIManager.GetType().GetFields();
//            foreach (FieldInfo f in fields)
//            {
//                if (f.FieldType == typeof(RectTransform))
//                {
//                    RectTransform rt = f.GetValue(mainUIManager) as RectTransform;

//                    string directory = Utils.FileUtil.resourcesPath + "/UILayouts/Main/" + mainUIManager.state;
//                    SerializableRectTransform srt = Utils.FileUtil.LoadJson<SerializableRectTransform>(directory, f.Name);
//                    srt.ApplyTo(rt);
//                }
//            }
//        }
//    }
//}
