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
        Notifications.DataPrivacyConsentUpdated += OnNotificationConsentStatus;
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

        if (DateTime.Now > time)
            // now irrelevant so skip it
            return;

        if (!Notifications.IsInitialized())
        {
            m_queuedActions.Enqueue(
                () => ScheduleNotification(title, body, tag, categoryId, time)
            );
            return;
        }

        Notifications.ScheduleLocalNotification(time, content);

        LogUtil.Write("Scheduled notification with title: " + content.title);
    }

    public void GetAllScheduled(Action<NotificationRequest[]> callback)
    {
        Notifications.GetPendingLocalNotifications(callback);
    }

    public void ClearAllScheduled()
    {
        Notifications.CancelAllPendingLocalNotifications();

        LogUtil.Write("Cancalled all notifications");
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