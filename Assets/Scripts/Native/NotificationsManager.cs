using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EasyMobile;
using System;
using Utils;

public class NotificationsManager : Singleton<NotificationsManager>
{
    private Queue<Action> m_queuedActions = new Queue<Action>();

    public void Init()
    {
        if (Notifications.DataPrivacyConsent == ConsentStatus.Unknown)
        {
            // request permissions
            MessageManager.Instance.Show(
                "Can we let you know when a Manic Chord event is soon by sending you notifications?",
                "Decline",
                "Yeah!",
                Notifications.GrantDataPrivacyConsent,
                Notifications.RevokeDataPrivacyConsent
            );

            return;
        }

        if (Notifications.DataPrivacyConsent == ConsentStatus.Revoked)
        {
            LogUtil.WriteWarning("Notifications permission revoked");
            return;
        }

        if (!Notifications.IsInitialized())
            Notifications.Init();

        while (m_queuedActions.Count > 0)
            m_queuedActions.Dequeue()();
    }

    private void OnEnable()
    {
        Notifications.LocalNotificationOpened += OnLocalNotificationOpened;
        Notifications.RemoteNotificationOpened += Notifications_RemoteNotificationOpened;
        Notifications.DataPrivacyConsentUpdated += OnNotificationConsentStatus;
    }

    private void OnDisable()
    {
        Notifications.LocalNotificationOpened -= OnLocalNotificationOpened;
        Notifications.RemoteNotificationOpened -= Notifications_RemoteNotificationOpened;
        Notifications.DataPrivacyConsentUpdated -= OnNotificationConsentStatus;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        Notifications.LocalNotificationOpened -= OnLocalNotificationOpened;
        Notifications.RemoteNotificationOpened -= Notifications_RemoteNotificationOpened;
        Notifications.DataPrivacyConsentUpdated -= OnNotificationConsentStatus;
    }

    //public void ScheduleGameNotification(string title, string body, string tag, DateTime time)
    //{
    //    ScheduleNotification(title, body, tag, EM_NotificationsConstants.UserCategory_notification_category_game, time);
    //}

    public void ScheduleEventNotification(string title, string body, string eventName, DateTime time)
    {
        ScheduleNotification(title, body, new KeyValuePair<string, object>("event", eventName), EM_NotificationsConstants.UserCategory_notification_category_event, time);
    }

    public void ScheduleNotification(string title, string body, KeyValuePair<string, object> userInfo, string categoryId, DateTime time)
    {
        NotificationContent content = new NotificationContent
        {
            title = title,
            body = body,
            userInfo = new Dictionary<string, object>
            {
                { userInfo.Key, userInfo.Value }
            },
            categoryId = categoryId
        };

        if (!Notifications.IsInitialized())
        {
            m_queuedActions.Enqueue(
                () => ScheduleNotification(title, body, userInfo, categoryId, time)
            );
            return;
        }

        Notifications.ScheduleLocalNotification(time, content);
    }

    public void GetAllScheduled(Action<NotificationRequest[]> callback)
    {
        Notifications.GetPendingLocalNotifications(callback);
    }

    public void ClearAllScheduled()
    {
        Notifications.CancelAllPendingLocalNotifications();

        LogUtil.Write("Cancelled all notifications");
    }

    private void OnLocalNotificationOpened(EasyMobile.LocalNotification notification)
    {
        LogUtil.Write("Local notification opened");

        if (notification.actionId == "seen")
        {
            LogUtil.Write("Notification action button pressed: " + notification.actionId);

            ScheduleManager.Instance.UserHasSeenEventWithName(notification.content.userInfo["event"] as String);
        }

        NotificationContent content = notification.content;
        // etc.

        if (notification.isAppInForeground)
        {
            MessageManager.Instance.Show(content.title + "\n" + content.body, "Sweet");
        }
    }

    private void Notifications_RemoteNotificationOpened(EasyMobile.RemoteNotification notification)
    {
        LogUtil.Write("Remote notification opened");

        if (!string.IsNullOrEmpty(notification.actionId))
        {
            // do something with action button pressed
        }

        OneSignalNotificationPayload payload = notification.oneSignalPayload;
        // etc.

        if (notification.isAppInForeground)
        {
            MessageManager.Instance.Show(payload.title + "\n" + payload.body, "Sweet");
        }
    }

    void OnNotificationConsentStatus(ConsentStatus status)
    {
        switch (status)
        {
            case ConsentStatus.Granted:
            case ConsentStatus.Unknown:
                Init();
                break;

            case ConsentStatus.Revoked:
                break;
        }
    }

    public struct QueuedNotification
    {
        public NotificationContent content;
        public DateTime time;
    }
}