using UnityEngine;
using Unity.Notifications.Android;


public class MobileNotificationManager : MonoBehaviour
{
    void Start()
    {
        // Initialize notifications for each platform
#if UNITY_ANDROID
        RegisterAndroidNotificationChannel();
#elif UNITY_IOS
        RequestIOSNotificationPermission();
#endif
    }

    // Register Android Notification Channel
    private void RegisterAndroidNotificationChannel()
    {
        var channel = new AndroidNotificationChannel()
        {
            Id = "default_channel",
            Name = "Default Channel",
            Importance = Importance.Default,
            Description = "Generic notifications",
        };

        AndroidNotificationCenter.RegisterNotificationChannel(channel);
        Debug.Log("Android notification channel registered.");
    }

    // Request iOS Notification Permissions
  

    // Schedule an Android Notification
    public void ScheduleAndroidNotification()
    {
        var notification = new AndroidNotification()
        {
            Title = "Reminder",
            Text = "Don't forget to check the app!",
            SmallIcon = "default",
            LargeIcon = "default",
            FireTime = System.DateTime.Now.AddMinutes(1), // 1 minute from now
        };

        AndroidNotificationCenter.SendNotification(notification, "default_channel");
        Debug.Log("Android notification scheduled.");
    }

    // Schedule an iOS Notification
 

    // Handle Notification Responses
    private void HandleNotificationResponses()
    {
#if UNITY_ANDROID
        var intentData = AndroidNotificationCenter.GetLastNotificationIntent();
        if (intentData != null)
        {
            Debug.Log($"Android Notification Clicked! ID: {intentData.Id}");
        }
#elif UNITY_IOS
        var lastNotification = iOSNotificationCenter.GetLastRespondedNotification();
        if (lastNotification != null)
        {
            Debug.Log($"iOS Notification Clicked! ID: {lastNotification.Identifier}");
        }
#endif
    }

    // Public Method to Schedule a Notification (For Button Example)
    public void ScheduleNotification()
    {
#if UNITY_ANDROID
        ScheduleAndroidNotification();
#elif UNITY_IOS
        ScheduleiOSNotification();
#endif
    }

    void Update()
    {
        // Check if a notification was clicked
        HandleNotificationResponses();
    }
}
