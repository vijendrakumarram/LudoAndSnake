using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;
using AssemblyCSharp;

public class ControlAvatars : MonoBehaviourPunCallbacks
{
    public AudioSource playerJoin;
    public AudioSource playerLeft;
    public GameObject FailedToJoinRoomWindow;
    public Text FailedToJoinRoomText;
    public GameObject CancelButton;
    public GameObject startButtonPrivate;
    public GameObject RoomIDObject;
    public Text RoomIDText;
    public GameObject[] OppoProgressBar;
    public GameObject[] OppoAvatar;
    public GameObject[] OppoName;
    public GameObject[] OppoAvatarImage;
    public GameObject[] InviteToJoinButtons;

    public GameObject prefab;
    private List<GameObject> avatars;
    private GameObject lastAvatar;
    private Sprite restoreSprite;
    public bool foundPlayer = false;
    public bool playerRejected = false;
    public bool foundCancel = false;
    public Sprite noAvatarSprite;
    public GameObject cancelGameButton;
    public GameObject menuCanvas;
    public GameObject titleCanvas;
    public GameObject matchPlayersCanvas;
    public GameObject AvatarFrameMy;
    public GameObject AvatarFrameOpponent;
    public GameObject vsText;
    public GameObject centerCoins;
    public GameObject leftCoins;
    public GameObject rightCoins;
    public GameObject oppontentCoinImage;
    public GameObject myCoinImage;
    public GameObject oppontentPayoutCoins;
    public GameObject myPayoutCoins;
    public GameObject centerPayoutCoins;
    public GameObject cantPlayNowOppo;
    public GameObject longTimeMessage;
    public float waitingOpponentTime = 0;
    public GameObject messageBubbleText;
    public GameObject messageBubble;
    public bool opponentActive = true;
    public bool GameSceneLoaded = false;

    private List<int> playerDisconnectedIndexes = new List<int>();
    private AudioSource[] audioSources;

    void Awake()
    {
        audioSources = GetComponents<AudioSource>();
    }

    void Start()
    {
        GameManager.Instance.controlAvatars = this;
    }

    public void CancelWaitingForPlayer()
    {
        Debug.Log("Leaving room...");
        PhotonNetwork.LeaveRoom();
    }

    public void ShowJoinFailed(string error)
    {
        FailedToJoinRoomWindow.SetActive(true);
        FailedToJoinRoomText.text = error;
    }

    public void Reset()
    {
        startButtonPrivate.GetComponent<Button>().interactable = false;
        foreach (var button in InviteToJoinButtons)
        {
            button.transform.parent.gameObject.SetActive(true);
        }

        GameSceneLoaded = false;

        if (GameManager.Instance.Subtype == MyGameSubType.PrivateTwoPlayer)
            GameManager.Instance.requiredPlayers = 2;
        else
            GameManager.Instance.requiredPlayers = StaticStrings.isFourPlayerModeEnabled ? 4 : 2;

        RoomIDObject.SetActive(GameManager.Instance.type == MyGameType.Private && !GameManager.Instance.JoinedByID);
        if (RoomIDObject.activeSelf)
            RoomIDText.text = "Fetching...";

        if (!StaticStrings.isFourPlayerModeEnabled)
        {
            OppoAvatar[1].SetActive(false);
            OppoAvatar[2].SetActive(false);
            InviteToJoinButtons[1].SetActive(false);
            InviteToJoinButtons[2].SetActive(false);
        }

        CancelButton.SetActive(false);

        for (int i = 0; i < OppoAvatar.Length; i++)
            OppoAvatar[i].SetActive(false);

        matchPlayersCanvas.SetActive(true);

        if (GameManager.Instance.requiredPlayers == 2)
        {
            for (int i = 1; i < OppoProgressBar.Length; i++)
                OppoProgressBar[i].SetActive(false);
        }
    }

    public void ShareCode()
    {
        string shareText = "Hey, play " + PlayerPrefs.GetString("GameName") + "! Join my room, code: " + RoomIDText.text + ". Download the app: " + StaticStrings.ShareApkLink;
        Debug.Log(shareText);
        new NativeShare().Share(shareText, null, null, "Share via");
    }

    public void SetCancelButton()
    {
        if (GameManager.Instance.type == MyGameType.Private)
            CancelButton.SetActive(true);
    }

    public void UpdateRoomID(string id)
    {
        GameManager.Instance.privateRoomID = id;
        RoomIDText.text = id;
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        playerJoin.Play();
        GameManager.Instance.currentPlayersCount++;
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        playerLeft.Play();
        GameManager.Instance.currentPlayersCount--;
    }

    void Update()
    {
        if (foundPlayer && !GameSceneLoaded)
        {
            GameSceneLoaded = true;
            if (PhotonNetwork.PlayerList.Length < 2 || playerRejected)
            {
                PlayerDisconnected();
            }
            else
            {
                AnimateCoins();
            }
        }
    }

    private void AnimateCoins()
    {
        AvatarFrameMy.GetComponent<Animator>().Play("MySelectorMoveOut");
        AvatarFrameOpponent.GetComponent<Animator>().Play("OpponentFrameMoveOut");
        vsText.GetComponent<Animator>().Play("VsTextAnim");
        centerCoins.GetComponent<Animator>().Play("CoinsCenter");
        leftCoins.GetComponent<Animator>().Play("OppontentCoins");
        rightCoins.GetComponent<Animator>().Play("MyCoinsA");
    }

    public void PlayerDisconnected()
    {
        Debug.Log("Player disconnected");
        StopAllCoroutines();
        rightCoins.SetActive(false);
        leftCoins.SetActive(false);
        cantPlayNowOppo.SetActive(true);
        PhotonNetwork.LeaveRoom();
        Invoke("cancelGame", 5.0f);
    }
    public void PlayerJoined(int index, string id)
    {

        GameManager.Instance.currentPlayersCount++;

        if (GameManager.Instance.opponentsIDs.Contains(id))
        {
            playerJoin.Play();

            InviteToJoinButtons[index].SetActive(false);
            OppoAvatar[index].SetActive(true);
            if (GameManager.Instance.opponentsAvatars[index] != null)
                OppoAvatarImage[index].GetComponent<Image>().sprite = GameManager.Instance.opponentsAvatars[index];
            OppoName[index].GetComponent<Text>().text = GameManager.Instance.opponentsNames[index];

            if (GameManager.Instance.currentPlayersCount >= GameManager.Instance.requiredPlayers)
            {
                if (PhotonNetwork.IsMasterClient)
                    GameManager.Instance.playfabManager.StartGame();
            }
            else
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    GameManager.Instance.playfabManager.WaitForNewPlayer();

                }
            }
        }

    }
}