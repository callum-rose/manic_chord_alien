using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DontDestroyOnLoadManager
{
    private static List<GameObject> m_ddolObjects = new List<GameObject>();

    public static void DontDestroy(GameObject go)
    {
        Object.DontDestroyOnLoad(go);
        m_ddolObjects.Add(go);
    }

    public static void DestroyAll()
    {
        foreach (var go in m_ddolObjects)
            if (go != null)
                Object.Destroy(go);

        m_ddolObjects.Clear();
    }
}
