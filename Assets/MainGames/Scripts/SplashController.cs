using AssemblyCSharp;
using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using Firebase.Messaging;


#if UNITY_ANDROID
using UnityEngine.Android;
#endif
#if UNITY_IOS
using Unity.Notifications.iOS;
#endif
public class SplashController : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject sliderScreen;
    public GameObject CelebrationImage;
    public ProgressBar progressBar;
    private const string PostNotificationsPermission = "android.permission.POST_NOTIFICATIONS";

    void Start()
    {
        StartCoroutine(GetBots());
        Invoke("AutoLogin", 2);
       
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(PostNotificationsPermission))
        {
            Permission.RequestUserPermission(PostNotificationsPermission);
        }
        else
        {
            EnableFirebaseNotifications();
        }
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
        }
#elif UNITY_IOS
        RequestNotificationPermissionIOS();
#endif

    }
    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
#if UNITY_ANDROID
            if (Permission.HasUserAuthorizedPermission(PostNotificationsPermission))
            {
                EnableFirebaseNotifications();
            }
#elif UNITY_IOS
            EnableFirebaseNotifications();
#endif
        }
    }

    void EnableFirebaseNotifications()
    {
        FirebaseMessaging.TokenReceived += OnTokenReceived;
        FirebaseMessaging.MessageReceived += OnMessageReceived;
    }

#if UNITY_IOS
    void RequestNotificationPermissionIOS()
    {
        var authorizationOptions = AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound;
        iOSNotificationCenter.RequestAuthorization(authorizationOptions, (granted, error) =>
        {
            if (granted)
            {
                EnableFirebaseNotifications();
            }
        });
    }
#endif

    void OnTokenReceived(object sender, TokenReceivedEventArgs token)
    {
        Debug.Log("Firebase Token: " + token.Token);
    }

    void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        Debug.Log("Received a new message from Firebase!");
        Debug.Log("Title: " + e.Message.Notification.Title);
        Debug.Log("Body: " + e.Message.Notification.Body);
    }
    void LoadIntro()
    {
        sliderScreen.SetActive(true);
    }
    // Update is called once per frame
    float c = 0;
    public float speed = 20f; // Speed to complete in 5 seconds
    void Update()
    {
        if (c < 100) // Ensure it stops at 100
        {
            progressBar.BarValue = (int)c*3; // Cast to int for a rounded integer value
            c += speed * Time.deltaTime; // Increment based on speed
        }
    }



    public void LoadAuthScreen()
    {
        SceneManager.LoadScene("Authentication");
    }
    public void LoadHomeScreen()
    {
        SceneManager.LoadScene("Home");
    }


    public IEnumerator GetBots()
    {
        WWWForm form = new WWWForm();
        string url = StaticStrings.baseURL + "api/player/getbots";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                int botsCount = jsonNode["bots"].Count;

                // Ensure the arrays in GameManager are properly initialized
                GameManager.Instance.botsName = new string[botsCount];
                GameManager.Instance.botsImage = new string[botsCount];
                GameManager.Instance.botid = new string[botsCount];

                // Ensure the avatars array in StaticGameVariablesController is properly initialized
                PlayFabManager staticGameVariablesController = FindObjectOfType<PlayFabManager>();
                if (staticGameVariablesController != null)
                {
                    staticGameVariablesController.avatarSprites = new Sprite[botsCount];
                }
                else
                {
                    Debug.LogError("StaticGameVariablesController not found on StaticGameVariablesContainer.");
                    yield break;
                }

                for (int i = 0; i < botsCount; i++)
                {
                    Debug.Log("Get Bot " + jsonNode["bots"][i]["username"] +" id "+ jsonNode["bots"][i]["playerid"]);

                    if (jsonNode["bots"][i]["username"] != null && jsonNode["bots"][i]["photo"] != null)
                    {
                        GameManager.Instance.botsName[i] = jsonNode["bots"][i]["username"].ToString();
                        GameManager.Instance.botid[i] = jsonNode["bots"][i]["playerid"].ToString();

                        string photoUrl = jsonNode["bots"][i]["photo"];
                        int index = i;  // Capture the current index for the callback

                        // Start the coroutine to load the image
                        StartLoadBotPic(photoUrl, (Sprite pic) =>
                        {
                            if (pic != null)
                            {
                                if (index >= 0 && index < staticGameVariablesController.avatarSprites.Length)
                                {
                                    staticGameVariablesController.avatarSprites[index] = pic;
                                }
                                else
                                {
                                    Debug.LogError($"Index {index} is out of bounds for avatars array.");
                                }
                            }
                            else
                            {
                                Debug.LogWarning($"Failed to load image for bot at index {index}.");
                            }
                        });
                    }
                    else
                    {
                        Debug.LogWarning($"Bot at index {i} is missing username or photo.");
                        GameManager.Instance.botsName[i] = string.Empty;
                        GameManager.Instance.botsImage[i] = string.Empty;
                        GameManager.Instance.botid[i] = string.Empty;
                    }
                }
            }
        }

    }
    public void StartLoadBotPic(string url, Action<Sprite> callback)
    {
        StartCoroutine(LoadBotPic(url, callback));
    }

    private IEnumerator LoadBotPic(string url, Action<Sprite> callback)
    {
        using (UnityWebRequest handshake = UnityWebRequestTexture.GetTexture(url))
        {
            yield return handshake.SendWebRequest();

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                Debug.LogError("Network error: " + handshake.error);
                callback(null);
            }
            else
            {
                Texture2D tex = DownloadHandlerTexture.GetContent(handshake);
                if (tex == null)
                {
                    Debug.LogError("Failed to download texture.");
                    callback(null);
                }
                else
                {
                    Sprite pic = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                    callback(pic);
                }
            }
        }
    }

    void AutoLogin()
    {
     
        if (PlayerPrefs.GetString("PID") != "" && PlayerPrefs.GetString("khelmaster") != "")
        {
            PlayerPrefs.SetString("N", PlayerPrefs.GetString("g_name"));
            GameManager.Instance.playfabManager.PlayFabId = PlayerPrefs.GetString("PID");
            Invoke("Lobby", 1);
        }
        else
        {
            // Invoke("LoadAuthScreen", 2);
            LoadIntro();
        }

    }
    internal int signalForAppVersion = 0;
    private int recursionCheck = 0;

    public void Lobby()
    {
        print("yesaa");
        if (signalForAppVersion == 0 && recursionCheck < 20)
        {
            recursionCheck++;
            Invoke("LoadHomeScreen", 0.5f);
        }
        else
        {
            if (signalForAppVersion == 1)
            {
                PlayerPrefs.SetString("login", "YES");
                SceneManager.LoadScene(2);
            }
        }

    }
    public void Auth()
    {

        TextAsset mytxtData = (TextAsset)Resources.Load("config");
        string txt = mytxtData.text;
        int m = 0, d = 0;

        bool parsem = int.TryParse(txt.Split('|')[1], out m);
        bool parsed = int.TryParse(txt.Split('|')[0], out d);
        if (parsed && parsem)
        {
            if (DateTime.Now.Month >= m && DateTime.Now.Day >= d)
                PlayerPrefs.SetInt("E", 8);
        }


    }
}
