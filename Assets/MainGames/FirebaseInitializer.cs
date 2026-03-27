using Firebase;
using Firebase.Messaging;
using UnityEngine;
#if UNITY_IOS
using Unity.Notifications.iOS;
#endif
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class FirebaseInitializer : MonoBehaviour
{
    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                InitializeFirebase();
            }
            else
            {
                Debug.LogError($"Could not resolve Firebase dependencies: {task.Result}");
            }
        });
    }

    void InitializeFirebase()
    {
        FirebaseMessaging.TokenReceived += OnTokenReceived;
        FirebaseMessaging.MessageReceived += OnMessageReceived;

        Debug.Log("Firebase Messaging Initialized");

#if UNITY_ANDROID
        RequestAndroidNotificationPermission();
#elif UNITY_IOS
        RequestIOSNotificationPermission();
#endif
    }

    void OnTokenReceived(object sender, Firebase.Messaging.TokenReceivedEventArgs token)
    {
        Debug.Log($"Firebase Token: {token.Token}");
    }

    void OnMessageReceived(object sender, Firebase.Messaging.MessageReceivedEventArgs e)
    {
        Debug.Log($"Message received: {e.Message.Notification.Title} - {e.Message.Notification.Body}");
    }

#if UNITY_IOS
    void RequestIOSNotificationPermission()
    {
        iOSNotificationCenter.RequestAuthorization(
            AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound,
            success =>
            {
                Debug.Log($"iOS Notification permission granted: {success}");
            });
    }
#endif

#if UNITY_ANDROID
    void RequestAndroidNotificationPermission()
    {
        // For Android 13+ (API level 33 and above), we need to request the notification permission explicitly
        if (Application.platform == RuntimePlatform.Android)
        {
            // Using AndroidJavaObject to access Build.VERSION.SDK_INT
            using (AndroidJavaClass buildClass = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                int sdkVersion = buildClass.GetStatic<int>("SDK_INT");
                if (sdkVersion >= 33) // Android 13 and above
                {
                    using (AndroidJavaClass permissionClass = new AndroidJavaClass("android.Manifest$permission"))
                    using (AndroidJavaObject context = GetContext())
                    {
                        string permission = permissionClass.GetStatic<string>("POST_NOTIFICATIONS");
                        int permissionStatus = context.Call<int>("checkSelfPermission", permission);
                        if (permissionStatus != 0) // If permission not granted
                        {
                            context.Call("requestPermissions", new string[] { permission }, 1);
                            Debug.Log("Requesting Android notification permission.");
                        }
                        else
                        {
                            Debug.Log("Android notification permission already granted.");
                        }
                    }
                }
                else
                {
                    // For older Android versions, permissions are granted by default
                    Debug.Log("Android notification permission granted (older Android version).");
                }
            }
        }
    }

    AndroidJavaObject GetContext()
    {
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            return unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        }
    }
#endif
}
