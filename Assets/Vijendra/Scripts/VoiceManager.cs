using Photon.Pun;
using Photon.Voice.PUN;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Android;
using ExitGames.Client.Photon;
using Photon.Realtime;

public class VoiceManager : MonoBehaviour
{
    public static VoiceManager Instance;

    private PunVoiceClient voiceClient;

    [Header("UI")]
    public Button micButton;
    public Image micButtonImage;
    public Sprite micOnSprite;   // muted
    public Sprite micOffSprite;  // speaking

    [Header("Voice Prefab")]
    public GameObject playerVoicePrefab; // 👈 assign in inspector

    public static Action<bool> OnVoiceEnabled;

    private bool isMicOn = false;
    private bool isConnected = false;

    private GameObject spawnedVoiceObject;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        voiceClient = PunVoiceClient.Instance;

        micButton.onClick.AddListener(OnMicClicked);

        if (voiceClient != null && voiceClient.Client != null)
            voiceClient.Client.StateChanged += OnVoiceStateChanged;

        // ✅ Spawn voice object ONLY for local player
        SpawnVoiceObject();

        isMicOn = false;
        UpdateUI();
    }

    void SpawnVoiceObject()
    {
        if (spawnedVoiceObject != null) return;

        if (PhotonNetwork.InRoom)
        {
            // ✅ Network spawn (BEST)
            spawnedVoiceObject = PhotonNetwork.Instantiate(
                playerVoicePrefab.name,
                Vector3.zero,
                Quaternion.identity
            );

            Debug.Log("Voice Prefab Spawned");
        }
        else
        {
            Debug.LogWarning("Join room first before spawning voice prefab");
        }
    }

    void OnDestroy()
    {
        if (voiceClient != null && voiceClient.Client != null)
            voiceClient.Client.StateChanged -= OnVoiceStateChanged;
    }

    void OnMicClicked()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
            StartCoroutine(WaitForPermission());
            return;
        }
#endif
        HandleClick();
    }

    IEnumerator WaitForPermission()
    {
        while (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
            yield return null;

        HandleClick();
    }

    void HandleClick()
    {
        if (!isConnected)
        {
            if (PhotonNetwork.InRoom)
            {
                voiceClient.ConnectAndJoinRoom();
            }
            return;
        }

        isMicOn = !isMicOn;
        OnVoiceEnabled?.Invoke(isMicOn);
        UpdateUI();

        // 🔥 Raise Event to others
        object[] content = new object[]
        {
            PhotonNetwork.LocalPlayer.ActorNumber,
            isMicOn
        };

        RaiseEventOptions options = new RaiseEventOptions
        {
            Receivers = ReceiverGroup.Others
        };

        SendOptions sendOptions = new SendOptions { Reliability = true };

        PhotonNetwork.RaiseEvent((byte)EnumPhoton.MicToggle, content, options, sendOptions);

        //PhotonNetwork.RaiseEvent((byte)EnumPhoton.MicToggle, eventData, eventOptions, sendOptions);

    }

    void OnVoiceStateChanged(Photon.Realtime.ClientState from, Photon.Realtime.ClientState to)
    {
        if (to == Photon.Realtime.ClientState.Joined)
        {
            isConnected = true;
        }

        if (to == Photon.Realtime.ClientState.Disconnected)
        {
            isConnected = false;
            isMicOn = false;
            OnVoiceEnabled?.Invoke(false);
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (micButtonImage == null) return;

        micButtonImage.sprite = isMicOn ? micOffSprite : micOnSprite;
    }
}