using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;
#if UNITY_ANDROID
using UnityEngine.Android;
#elif UNITY_IOS
using UnityEngine.iOS;
#endif

public class PermissionsManager : Singleton<PermissionsManager>
{
    public delegate void PermissionsEvent(PermissionType permission);
    public event PermissionsEvent OnPermissionAccepted, OnPermissionDenied;

    private PermissionType m_currentlyRequestingFor;

#if UNITY_ANDROID

    private Dictionary<PermissionType, string> m_permission2StringDict = new Dictionary<PermissionType, string>()
    {
        { PermissionType.LOCATION, Permission.FineLocation }
    };

#endif

    public bool HasPermission(PermissionType permission)
    {
    #if UNITY_ANDROID
        return Permission.HasUserAuthorizedPermission(m_permission2StringDict[permission]);
    #else
        return false;
    #endif
    }

    public void RequestPermission(PermissionType permission)
    {
        if (!HasPermission(permission))
        {
#if UNITY_ANDROID
            AndroidRequestPermission(permission);
#endif
        }
    }

#if UNITY_ANDROID

    private void AndroidRequestPermission(PermissionType permission)
    {
        switch (permission)
        {
            case PermissionType.LOCATION:
                m_currentlyRequestingFor = permission;
                Permission.RequestUserPermission(m_permission2StringDict[m_currentlyRequestingFor]);
                StartCoroutine(CheckAccessRoutine(permission));
                break;
        }
    }

    private IEnumerator CheckAccessRoutine(PermissionType permission)
    {
        float startTime = Time.unscaledTime;
        while (!Permission.HasUserAuthorizedPermission(m_permission2StringDict[m_currentlyRequestingFor]) && Time.time - startTime < 10)
            // wait for permission
            yield return null;

        if (Permission.HasUserAuthorizedPermission(m_permission2StringDict[m_currentlyRequestingFor]))
        {
            // permission granted
            OnPermissionAccepted?.Invoke(m_currentlyRequestingFor);
            LogUtil.Write(permission.ToString() + " permission granted.");
        }
        else
        {
            // permission denied
            OnPermissionDenied?.Invoke(m_currentlyRequestingFor);
            LogUtil.Write(permission.ToString() + " permission denied.");
        }

        // clear events to avoid memory leak stuff
        OnPermissionAccepted = null;
        OnPermissionDenied = null;
    }

#endif
}

public enum PermissionType
{
    LOCATION, NOTIFICATIONS
}
