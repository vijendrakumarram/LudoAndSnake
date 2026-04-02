using Photon.Pun;
using Photon.Voice.PUN;
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Android;

public class VoiceManager : MonoBehaviour
{
    public static VoiceManager Instance;

    private PunVoiceClient voiceClient;

    [Header("UI")]
    public Button micButton;
    public Image micButtonImage;
    public Sprite micOnSprite;
    public Sprite micOffSprite;
    public Sprite connectingSprite;

    public static Action<bool> OnVoiceEnabled;

    private bool isMicOn = false;
    private bool isConnected = false;
    private bool isConnecting = false;

    // 👉 Editor simulation
    private bool editorMicPermissionGranted = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        voiceClient = PunVoiceClient.Instance;

        if (micButton != null)
            micButton.onClick.AddListener(OnMicButtonClicked);

        voiceClient.Client.StateChanged += OnVoiceStateChanged;

        UpdateUI();
    }

    void OnDestroy()
    {
        if (voiceClient != null)
            voiceClient.Client.StateChanged -= OnVoiceStateChanged;
    }

    void OnMicButtonClicked()
    {
        Debug.Log("Mic Button Clicked");

#if UNITY_ANDROID
        // 🔥 Direct permission request (no custom popup)
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
        {
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
            return;
        }
#endif

        ContinueVoiceLogic();
    }

    void ContinueVoiceLogic()
    {
        if (voiceClient == null) return;

        // 🔗 Connect first
        if (!IsVoiceConnected())
        {
            if (PhotonNetwork.InRoom)
            {
                voiceClient.ConnectAndJoinRoom();
                Debug.Log("Voice Connecting...");
            }
            else
            {
                Debug.LogWarning("Join room first!");
            }
            return;
        }

        // 🎤 Toggle mic
        isMicOn = !isMicOn;

        Debug.Log("Mic Toggle: " + isMicOn);

        OnVoiceEnabled?.Invoke(isMicOn);

        UpdateUI();
    }

    void OnVoiceStateChanged(Photon.Realtime.ClientState from, Photon.Realtime.ClientState to)
    {
        Debug.Log($"Voice State: {from} -> {to}");

        if (to == Photon.Realtime.ClientState.Joined)
        {
            isConnected = true;
            isConnecting = false;

            isMicOn = false;
            OnVoiceEnabled?.Invoke(false);
        }

        if (to == Photon.Realtime.ClientState.Disconnected)
        {
            isConnected = false;
            isConnecting = false;

            isMicOn = false;
            OnVoiceEnabled?.Invoke(false);
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (micButtonImage == null) return;

        if (isConnecting)
        {
            //micButtonImage.sprite = connectingSprite;
        }
        else if (!isConnected)
        {
            micButtonImage.sprite = micOnSprite;
        }
        else
        {
            micButtonImage.sprite = isMicOn ? micOffSprite : micOnSprite;
        }
    }

    public bool IsVoiceConnected()
    {
        return isConnected;
    }
}