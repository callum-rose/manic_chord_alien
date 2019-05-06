using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EasyMobile;
using System;

public class NotificationsManager : Singleton<NotificationsManager>
{
    public void Init()
    {
        Notifications.GrantDataPrivacyConsent();

        if (!Notifications.IsInitialized())
            Notifications.Init();
    }

    private void OnEnable()
    {
        Notifications.LocalNotificationOpened += OnLocalNotificationOpened;
    }

    private void OnDisable()
    {
        Notifications.LocalNotificationOpened -= OnLocalNotificationOpened;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        Notifications.LocalNotificationOpened -= OnLocalNotificationOpened;
    }

    public void ScheduleGameNotification(string title, string body, string tag, DateTime time)
    {
        ScheduleNotification(title, body, tag, EM_NotificationsConstants.UserCategory_notification_category_game, time);
    }

    public void ScheduleEventNotification(string title, string body, DateTime time)
    {
        ScheduleNotification(title, body, "Event", EM_NotificationsConstants.UserCategory_notification_category_event, time);
    }

    public void ScheduleNotification(string title, string body, string tag, string categoryId, DateTime time)
    {
        NotificationContent content = new NotificationContent
        {
            title = title,
            body = body,
            userInfo = new Dictionary<string, object>
            {
                { tag, true }
            },
            categoryId = categoryId
        };

        Notifications.ScheduleLocalNotification(time, content);
    }

    public void GetAllScheduled(Action<NotificationRequest[]> callback)
    {
        Notifications.GetPendingLocalNotifications(callback);
    }

    public void ClearAllScheduled()
    {
        Notifications.CancelAllPendingLocalNotifications();
    }

    private void OnLocalNotificationOpened(EasyMobile.LocalNotification notification)
    {
        if (!string.IsNullOrEmpty(notification.actionId))
        {
            // do something with action button pressed
        }

        if (notification.isAppInForeground)
        {

        }

        NotificationContent content = notification.content;
        // etc.
    }
}
