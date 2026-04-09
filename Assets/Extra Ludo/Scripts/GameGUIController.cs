using System;
using System.Collections;
using System.Collections.Generic;
using AssemblyCSharp;
//using Facebook.Unity;
using Photon;
using System.Linq;
using UnityEngine;
using SimpleJSON;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;
using System.Security.Cryptography;
using TMPro;
using Photon.Pun;
using ExitGames.Client.Photon;
using Photon.Realtime;
using System.Text.RegularExpressions;
using System.Reflection;
//using AssemblyCSharp;

public class GameGUIController : MonoBehaviourPunCallbacks
{
    public GameObject[] Scoretitle;
    public GameObject WaitWindow;
    public Text MatchidTitle;
    public TMP_Text RoomCode;
    private int total = 0;
    public GameObject PrizeTopBar, connectionLostwindow, positionwindow, skipwindow, NointernetWindow;
    public Text TournamentturnsText, KillText, KillScore, TimerText, PingText, NewTimerText, connectiontext, myscoretext, botscoretext, GameFinishTitle;
    public GameObject TIPButtonObject;
    public AudioMixer audioMixer;
    public GameObject TIPObject;
    public GameObject MissedWindow;
    public GameObject firstPrizeObject;
    public GameObject SecondPrizeObject;
    public GameObject firstPrizeText;
    public GameObject dropdownBtn;
    public float timeRemaining = 60;
    public bool timerIsRunning = false;
    public int Timer, checkplayerstatus = 1;
    public int first = 0;
    public int second = 0;
    public int thrirdMaxValue = 0;
    public int fourthMaxValue = 0;
    public int NewTimer;
    public int TournamentTurns = 0;
    public AudioSource WinSound;
    public AudioSource myTurnSource;
    public AudioSource oppoTurnSource;
    private bool AllPlayersReady = false;
    // LUDO
    public MultiDimensionalGameObject[] PlayersPawns;
    public List<PlayerDiceList> PlayersDicesList;
    public GameObject[] HomeLockObjects;
    private bool chanceIncremented = false;

    [System.Serializable]
    public class MultiDimensionalGameObject
    {
        public GameObject[] objectsArray;
    }

    public GameObject ludoBoard;
    public GameObject[] diceBackgrounds;
    public MultiDimensionalGameObject[] playersPawnsColors;
    public MultiDimensionalGameObject[] playersPawnsMultiple;
    private Color colorRed = new Color(250.0f / 255.0f, 12.0f / 255, 12.0f / 255);
    private Color colorBlue = new Color(0, 86.0f / 255, 255.0f / 255);
    private Color colorYellow = new Color(255.0f / 255.0f, 163.0f / 255, 0);
    private Color colorGreen = new Color(8.0f / 255, 174.0f / 255, 30.0f / 255);

    public Text[] ps;
    public TMP_Text[] playersname;
    // END LUDO

    public GameObject GameFinishWindow;
    public GameObject ScreenShotController;
    public GameObject invitiationDialog;
    public GameObject addedFriendWindow;
    public PhotonView photonView;
    public GameObject PlayerInfoWindow;
    public GameObject ChatWindow;
    public GameObject ChatButton;
    private bool SecondPlayerOnDiagonal = true;

    private List<string> PlayersIDs;
    public GameObject[] Players;
    public GameObject[] PlayersTimers;
    public GameObject[] PlayersChatBubbles;
    public GameObject[] PlayersChatBubblesText;
    public GameObject[] PlayersChatBubblesImage;
    public GameObject[] PlayersChatMessagePopup;
    private GameObject[] ActivePlayers;
    public GameObject[] PlayersAvatarsButton;
    public GameObject[] PlayersMic;

    private List<Sprite> avatars;
    private List<string> names;

    public List<PlayerObject> playerObjects;
    public int myIndex;
    public int otherindex;
    private string myId;


    private Color[] borderColors = new Color[4] { Color.yellow, Color.green, Color.red, Color.blue };

    private int currentPlayerIndex;

    public int ActivePlayersInRoom;

    private Sprite[] emojiSprites;

    private string CurrentPlayerID;
    public string url;

    private List<PlayerObject> playersFinished = new List<PlayerObject>();


    private bool iFinished = false;
    private bool FinishWindowActive = false;

    private int firstPlacePrize;
    private int secondPlacePrize;

    public int requiredToStart = 0;

    public Font f;
    private float lastTime;
    private DateTime focusLostTime;
    public string currentRoomID = "";
    int finalamount;

    #region Chat

    [Header("Message UI")]
    public Transform msgContainer;
    public GameObject myMsgPrefab;
    public GameObject myEmojiMsgPrefab;
    public GameObject otherMsgPrefab;
    public GameObject otherEmojiMsgPrefab;

    [Header("Input")]
    public Button sendMsgButton;
    public TMP_InputField inputField;

    [Header("Scroll")]
    public ScrollRect chatScroll;

    [Header("Popups")]
    public List<ChatMessagePopup> chatMessagePopups;

    private static readonly Regex emojiRegex = new Regex("<sprite=.*?>", RegexOptions.Compiled);
    #endregion

    private void OnEnable()
    {
        inputField.ActivateInputField();
    }

    // Use this for initialization
    void Start()
    {
        GameManager.Instance.WonApicalled = false;
        Debug.Log("PlayerName=" + PlayerPrefs.GetString("PlayerName", "You"));
        GameManager.Instance.Historycalled = false;
        GameManager.Instance.OpponentLeft = false;
        int aa = GameManager.Instance.TotalCoins;
        GameManager.Instance.previousamount = aa;
        finalamount = aa + PlayerPrefs.GetInt("WINAMT");
        if (!GameManager.Instance.isTournament)
        {
            currentRoomID = PhotonNetwork.CurrentRoom.Name;
            GameManager.Instance.currentroomid = currentRoomID;
            Debug.Log("Current Room ID: " + currentRoomID);
            RoomCode.text = currentRoomID;
        }
        else
        {
            MatchidTitle.text = "MATCH ID # " + PlayerPrefs.GetString("MID");
            StartCoroutine(UpdateTournamentChance());
        }
        if (GameManager.Instance.classicMode)
        {
            Players[0].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);
            Players[1].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);
            Players[2].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);
            Players[3].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);
            Scoretitle[0].SetActive(false);
            Scoretitle[1].SetActive(false);
            Scoretitle[2].SetActive(false);
            Scoretitle[3].SetActive(false);

        }

        Debug.Log("Game Type: " + GameManager.Instance.type);
        int check = PlayerPrefs.GetInt("SoundEnabled");
        if (check == 1)
        {
            GetComponent<AudioSource>().mute = true;
        }
        else
        {
            GetComponent<AudioSource>().mute = false;
        }

        aa = GameManager.Instance.TotalCoins;
        GameManager.Instance.previousamount = aa;

        requiredToStart = GameManager.Instance.requiredPlayers;
        GameManager.Instance.dropdownButton = dropdownBtn;
        photonView = GetComponent<PhotonView>();
        if (GameManager.Instance.type == MyGameType.Private)
        {
            requiredToStart = 2;
        }
        Text[] fonts = FindObjectsOfType<Text>();
        for (int i = 0; i < fonts.Length; i++)
            fonts[i].font = f;
        PhotonNetwork.RaiseEvent(
     (byte)EnumPhoton.ReadyToPlay,  // Event Code (must be byte instead of int)
     0,                             // Event Data
     new RaiseEventOptions { Receivers = ReceiverGroup.All },  // Send to all players
     SendOptions.SendReliable       // Ensure reliable delivery
 );


        int rotation = UnityEngine.Random.Range(0, 4);
        if (GameManager.Instance.isSankenLadder)
        {
            Timer = 90;
            NewTimer = 90;
        }
        else
        {
            if (GameManager.Instance.type == MyGameType.TwoPlayer || GameManager.Instance.Subtype == MyGameSubType.PrivateTwoPlayer)
            {
                Timer = 300;
                NewTimer = 300;
            }
            else
            {
                Timer = 600;
                NewTimer = 600;
            }

        }


        string min = ((int)(Timer / 60)).ToString();
        string sec = ((int)(Timer % 60)).ToString();
        if (min.Length == 1)
            min = "0" + min;
        if (sec.Length == 1)
            sec = "0" + sec;
        TimerText.text = min + " : " + sec;

        WonApicalled = false;

        currentPlayerIndex = 0;
        emojiSprites = GameObject.Find("StaticGameVariablesContainer").GetComponent<StaticGameVariablesController>().emoji;
        myId = GameManager.Instance.playfabManager.PlayFabId;

        if ((GameManager.Instance.isLocalMultiplayer && GameManager.Instance.isPlayingWithComputer) || GameManager.Instance.isLocalPLay)
        {

            requiredToStart = 0;
            PlayerPrefs.SetInt("EN", 0);
            if (!GameManager.Instance.isTournament)
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    photonView.RPC("Proceed", RpcTarget.All);
                }
            }
            else
            {
                Proceed();
            }

        }
        FinishedGamee = false;


        if (PhotonNetwork.IsMasterClient)
        {
            photonView.RPC("SyncNames", RpcTarget.OthersBuffered,
                GameManager.Instance.opponentsNames[0],
                GameManager.Instance.opponentsNames[1],
                GameManager.Instance.opponentsNames[2],
                GameManager.Instance.opponentsAvatarsIndex[0],
                GameManager.Instance.opponentsAvatarsIndex[1],
                GameManager.Instance.opponentsAvatarsIndex[2]);

            if (!GameManager.Instance.isTournament)
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    photonView.RPC("Proceed", RpcTarget.All);
                }
            }
            else
            {
                Proceed();
            }
        }


        GameManager.Instance.Historycalled = false;
        aa = GameManager.Instance.TotalCoins;
        GameManager.Instance.previousamount = aa;
        if (GameManager.Instance.isTournament)
        {
            StartCoroutine(IncrementChance(PlayerPrefs.GetString("PID"),GameManager.Instance.league_id));
        }

        sendMsgButton.onClick.AddListener(() => SendChatMessage(inputField.text));
    }

    public void CheckInternet()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            // Debug.Log("Error. Please Check your internet connection!");
            connectiontext.text = "Your Internet Connection is lost. Trying to reconnect..";
            connectionLostwindow.SetActive(true);
            //   OnApplicationPause(true);
            timerIsRunning = false;
        }
        else
        {
            //Debug.Log("Connected to Network");
            if (!PhotonNetwork.IsConnected)
            {
                PhotonNetwork.ReconnectAndRejoin();

            }
            else
            {
                //  Debug.Log("Player Connected");
            }
            timerIsRunning = true;
            //  OnApplicationPause(false);
            if (checkplayerstatus == 1)
            {
                //  connectionLostwindow.SetActive(false);
            }

        }

    }
    [PunRPC]
    public void ShowMissWindow()
    {
        MissedWindow.SetActive(true);
        StartCoroutine(HideMissWindowAfterDelay(2f));

    }
    private IEnumerator HideMissWindowAfterDelay(float delay)
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(delay);

        // Deactivate the MissedWindow
        MissedWindow.SetActive(false);
    }

    [PunRPC]
    public void SyncNames(string name1, string name2, string name3, int b1, int b2, int b3)
    {
        if (!PhotonNetwork.IsMasterClient)
        {
            if (GameManager.Instance.opponentsIDs[0] != null && GameManager.Instance.opponentsIDs[0].Contains("BOT"))
            {
                GameManager.Instance.opponentsNames[0] = name1;
                GameManager.Instance.opponentsAvatars[0] = FindObjectOfType<StaticGameVariablesController>().avatars[b1];
            }
            if (GameManager.Instance.opponentsIDs[1] != null && GameManager.Instance.opponentsIDs[1].Contains("BOT"))
            {
                GameManager.Instance.opponentsNames[1] = name2;
                GameManager.Instance.opponentsAvatars[1] = FindObjectOfType<StaticGameVariablesController>().avatars[b2];
            }
            if (GameManager.Instance.opponentsIDs[2] != null && GameManager.Instance.opponentsIDs[2].Contains("BOT"))
            {
                GameManager.Instance.opponentsNames[2] = name3;
                GameManager.Instance.opponentsAvatars[2] = FindObjectOfType<StaticGameVariablesController>().avatars[b3];
            }
            if (!GameManager.Instance.isTournament)
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    photonView.RPC("Proceed", RpcTarget.All);
                }
            }
            else
            {
                Proceed();
            }

        }
    }

    [PunRPC]
    private void Proceed()
    {
        if (!GameManager.Instance.isTournament)
        {
            WaitWindow.SetActive(false);
        }

        names = new List<string>() { null, null, null, null };

        names.Insert(0, GameManager.Instance.nameMy);
        if (GameManager.Instance.opponentsNames[0] != null)
            names.Insert(1, GameManager.Instance.opponentsNames[0]);
        if (GameManager.Instance.opponentsNames[1] != null)
            names.Insert(2, GameManager.Instance.opponentsNames[1]);
        if (GameManager.Instance.opponentsNames[2] != null)
            names.Insert(3, GameManager.Instance.opponentsNames[2]);

        playerObjects = new List<PlayerObject>();
        avatars = new List<Sprite>() { null, null, null, null };
        avatars.Insert(0, GameManager.Instance.avatarMy);
        if (GameManager.Instance.opponentsAvatars[0] != null)

            avatars.Insert(1, GameManager.Instance.opponentsAvatars[0]);
        if (GameManager.Instance.opponentsAvatars[1] != null)

            avatars.Insert(2, GameManager.Instance.opponentsAvatars[1]);
        if (GameManager.Instance.opponentsAvatars[2] != null)

            avatars.Insert(3, GameManager.Instance.opponentsAvatars[2]);

        PlayersIDs = new List<string>();
        for (int i = 0; i < GameManager.Instance.opponentsIDs.Count; i++)
        {
            if (GameManager.Instance.opponentsIDs[i] != null)
            {
                PlayersIDs.Add(GameManager.Instance.opponentsIDs[i]);
            }
        }

        PlayersIDs.Insert(0, GameManager.Instance.playfabManager.PlayFabId);

        for (int i = 0; i < PlayersIDs.Count; i++)
        {
            playerObjects.Add(new PlayerObject(names[i], PlayersIDs[i], avatars[i]));
            //  Debug.Log("  " + names[i].ToString() + " " + PlayersIDs[i] + "  " + avatars[i]);
        }

        // Bubble sort
        for (int i = 0; i < PlayersIDs.Count; i++)
        {
            for (int j = 0; j < PlayersIDs.Count - 1; j++)
            {
                if (string.Compare(playerObjects[j].id, playerObjects[j + 1].id) == 1)
                {
                    // swaap ids
                    PlayerObject temp = playerObjects[j + 1];
                    playerObjects[j + 1] = playerObjects[j];
                    playerObjects[j] = temp;
                }
            }
        }

        for (int i = 0; i < PlayersIDs.Count; i++)
        {
            Debug.Log(playerObjects[i].id);
        }

        ActivePlayersInRoom = PlayersIDs.Count;

        if (PlayersIDs.Count == 2)
        {
            if (SecondPlayerOnDiagonal)
            {
                Players[1].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);
                Players[1].SetActive(false);
                Players[3].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);

                Players[3].SetActive(false);
                ActivePlayers = new GameObject[2];
                ActivePlayers[0] = Players[0];
                ActivePlayers[1] = Players[2];

                // LUDO
                for (int i = 0; i < PlayersPawns[1].objectsArray.Length; i++)
                {
                    PlayersPawns[1].objectsArray[i].SetActive(false);
                }


                for (int i = 0; i < PlayersPawns[3].objectsArray.Length; i++)
                {
                    PlayersPawns[3].objectsArray[i].SetActive(false);
                }

                // END LUDO
            }
            else
            {

                // LUDO
                for (int i = 0; i < PlayersPawns[21].objectsArray.Length; i++)
                {
                    PlayersPawns[2].objectsArray[i].SetActive(false);
                }

                for (int i = 0; i < PlayersPawns[3].objectsArray.Length; i++)
                {
                    PlayersPawns[3].objectsArray[i].SetActive(false);
                }

                // END LUDO
                Players[2].SetActive(false);
                Players[3].SetActive(false);
                ActivePlayers = new GameObject[2];
                ActivePlayers[0] = Players[0];
                ActivePlayers[1] = Players[1];
            }
        }
        else
        {
            ActivePlayers = Players;
        }
        if (!GameManager.Instance.isTournament)
        {

            StartCoroutine(JoinFees());
            if (GameManager.Instance.isoppoennetBot)
            {
                if (GameManager.Instance.type == MyGameType.TwoPlayer)
                {
                    StartCoroutine(JoinFeesBot(GameManager.Instance.oppoenetbotIDs[0]));
                }
                else
                {
                    if (GameManager.Instance.type != MyGameType.Private)
                    {
                        StartCoroutine(JoinFeesBot(GameManager.Instance.oppoenetbotIDs[0]));
                        StartCoroutine(JoinFeesBot(GameManager.Instance.oppoenetbotIDs[1]));
                        StartCoroutine(JoinFeesBot(GameManager.Instance.oppoenetbotIDs[2]));
                    }

                }
            }

        }


        int startPos = 0;
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id == GameManager.Instance.playfabManager.PlayFabId)
            {
                startPos = i;
                break;
            }
        }
        int index = 0;
        bool addedMe = false;
        myIndex = startPos;
        GameManager.Instance.myPlayerIndex = myIndex;


        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id != PlayerPrefs.GetString("PID"))
            {
                otherindex = i;
                break;
            }
        }


        for (int i = startPos; ;)
        {
            if (i == startPos && addedMe) break;

            if (PlayersIDs.Count == 2 && SecondPlayerOnDiagonal)
            {
                if (addedMe)
                {
                    playerObjects[i].timer = PlayersTimers[2];
                    playerObjects[i].ChatBubble = PlayersChatBubbles[2];
                    playerObjects[i].ChatBubbleText = PlayersChatBubblesText[2];
                    playerObjects[i].ChatbubbleImage = PlayersChatBubblesImage[2];
                    string id = playerObjects[i].id;
                    PlayersAvatarsButton[2].GetComponent<Button>().onClick.RemoveAllListeners();
                    PlayersAvatarsButton[2].GetComponent<Button>().onClick.AddListener(() => ButtonClick(id));

                    // LUDO
                    //playerObjects[i].dice = PlayersDices[2];

                    if (playerObjects[i].dice == null)
                        playerObjects[i].dice = new GameObject[4];
                    
                    playerObjects[i].dice[0] = PlayersDicesList[2].dices[0];
                    playerObjects[i].dice[1] = PlayersDicesList[2].dices[1];
                    playerObjects[i].dice[2] = PlayersDicesList[2].dices[2];
                    playerObjects[i].dice[3] = PlayersDicesList[2].dices[3];

                    playerObjects[i].diceManager = PlayersDicesList[2].diceManager;


                    playerObjects[i].pawns = PlayersPawns[2].objectsArray;

                    for (int k = 0; k < playerObjects[i].pawns.Length; k++)
                    {
                        playerObjects[i].pawns[k].GetComponent<LudoPawnController>().setPlayerIndex(i);
                    }
                    playerObjects[i].homeLockObjects = HomeLockObjects[2];

                    // END LUDO
                }
                else
                {
                    GameManager.Instance.myPlayerIndex = i;
                    playerObjects[i].timer = PlayersTimers[index];
                    playerObjects[i].ChatBubble = PlayersChatBubbles[index];
                    playerObjects[i].ChatBubbleText = PlayersChatBubblesText[index];
                    playerObjects[i].ChatbubbleImage = PlayersChatBubblesImage[index];
                    string id = playerObjects[i].id;

                    // LUDO
                    //playerObjects[i].dice = PlayersDices[index];

                    if (playerObjects[i].dice == null)
                        playerObjects[i].dice = new GameObject[4];

                    playerObjects[i].dice[0] = PlayersDicesList[index].dices[0];
                    playerObjects[i].dice[1] = PlayersDicesList[index].dices[1];
                    playerObjects[i].dice[2] = PlayersDicesList[index].dices[2];
                    playerObjects[i].dice[3] = PlayersDicesList[index].dices[3];

                    playerObjects[i].diceManager = PlayersDicesList[index].diceManager;


                    playerObjects[i].pawns = PlayersPawns[index].objectsArray;

                    for (int k = 0; k < playerObjects[i].pawns.Length; k++)
                    {
                        playerObjects[i].pawns[k].GetComponent<LudoPawnController>().setPlayerIndex(i);
                    }
                    playerObjects[i].homeLockObjects = HomeLockObjects[index];
                    // END LUDO
                }
            }
            else
            {

                playerObjects[i].timer = PlayersTimers[index];
                playerObjects[i].ChatBubble = PlayersChatBubbles[index];
                playerObjects[i].ChatBubbleText = PlayersChatBubblesText[index];
                playerObjects[i].ChatbubbleImage = PlayersChatBubblesImage[index];

                // LUDO
                //playerObjects[i].dice = PlayersDices[index];

                if (playerObjects[i].dice == null)
                    playerObjects[i].dice = new GameObject[4];

                playerObjects[i].dice[0] = PlayersDicesList[index].dices[0];
                playerObjects[i].dice[1] = PlayersDicesList[index].dices[1];
                playerObjects[i].dice[2] = PlayersDicesList[index].dices[2];
                playerObjects[i].dice[3] = PlayersDicesList[index].dices[3];

                playerObjects[i].diceManager = PlayersDicesList[index].diceManager;

                playerObjects[i].pawns = PlayersPawns[index].objectsArray;

                for (int k = 0; k < playerObjects[i].pawns.Length; k++)
                {
                    playerObjects[i].pawns[k].GetComponent<LudoPawnController>().setPlayerIndex(i);
                }
                playerObjects[i].homeLockObjects = HomeLockObjects[index];
                // END LUDO

                string id = playerObjects[i].id;
                if (index != 0)
                {
                    PlayersAvatarsButton[index].GetComponent<Button>().onClick.RemoveAllListeners();
                    PlayersAvatarsButton[index].GetComponent<Button>().onClick.AddListener(() => ButtonClick(id));
                }

            }




            playerObjects[i].AvatarObject = ActivePlayers[index];
            ActivePlayers[index].GetComponent<PlayerAvatarController>().Name.GetComponent<TMP_Text>().text = playerObjects[i].name;
            if (playerObjects[i].avatar != null)
            {
                ActivePlayers[index].GetComponent<PlayerAvatarController>().Avatar.GetComponent<Image>().sprite = playerObjects[i].avatar;
            }

            index++;

            if (i < PlayersIDs.Count - 1)
            {
                i++;
            }
            else
            {
                i = 0;
            }

            addedMe = true;
        }

        currentPlayerIndex = GameManager.Instance.firstPlayerInGame;
        GameManager.Instance.currentPlayer = playerObjects[currentPlayerIndex];


        GameManager.Instance.playerObjects = playerObjects;


        int payoutCommision = 100 - (int)PlayerPrefs.GetFloat("Comm");
        Debug.Log("Payout Commision is : " + payoutCommision);
        if (ActivePlayersInRoom == 2)
        {
            firstPlacePrize = GameManager.Instance.firstplaceprize;
            secondPlacePrize = GameManager.Instance.secondplaceprize;
        }
        else if (ActivePlayersInRoom == 3)
        {
            firstPlacePrize = GameManager.Instance.firstplaceprize;
            secondPlacePrize = GameManager.Instance.secondplaceprize;
        }
        else if (ActivePlayersInRoom == 4)
        {
            firstPlacePrize = GameManager.Instance.firstplaceprize;
            secondPlacePrize = GameManager.Instance.secondplaceprize;
        }
        else
        {
            firstPlacePrize = GameManager.Instance.payoutCoins;
        }
        if (!GameManager.Instance.isSnakeTournament)
        {
            firstPrizeText.GetComponent<Text>().text = GameManager.Instance.firstplaceprize + " ₹";
        }


        if (GameManager.Instance.isLeague)
        {
            firstPrizeText.GetComponent<Text>().text = GameManager.Instance.Leagueprizepool + " ₹";
        }
        if (GameManager.Instance.isTournament && !GameManager.Instance.isSnakeTournament)
        {
            firstPrizeText.GetComponent<Text>().text = GameManager.Instance.TournamentPrizepool + " ₹";
        }


        // SecondPrizeObject.SetActive(false);
        //  firstPrizeObject.GetComponent<RectTransform>().anchoredPosition = SecondPrizeObject.GetComponent<RectTransform>().anchoredPosition;



        // LUDO

        // Enable home locks

        if (GameManager.Instance.mode == MyGameMode.Quick || GameManager.Instance.mode == MyGameMode.Master)
        {
            for (int i = 0; i < GameManager.Instance.playerObjects.Count; i++)
            {
                GameManager.Instance.playerObjects[i].homeLockObjects.SetActive(true);
            }
            GameManager.Instance.needToKillOpponentToEnterHome = true;
        }
        else
        {
            GameManager.Instance.needToKillOpponentToEnterHome = false;
        }
        //GameManager.Instance.needToKillOpponentToEnterHome = false;

        // END LUDO

        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id.Contains("_BOT"))
            {
                Debug.Log("BOT ID" + playerObjects[i].id);
                if (GameManager.Instance.isSankenLadder)
                {
                    playerObjects[i].pawns[0].GetComponent<LudoPawnController>().isBot = true;

                }
                else
                {
                    playerObjects[i].pawns[0].GetComponent<LudoPawnController>().isBot = true;
                    playerObjects[i].pawns[1].GetComponent<LudoPawnController>().isBot = true;

                    playerObjects[i].pawns[2].GetComponent<LudoPawnController>().isBot = true;
                    playerObjects[i].pawns[3].GetComponent<LudoPawnController>().isBot = true;
                }


                GameManager.Instance.readyPlayersCount++;
            }
        }

        GameManager.Instance.playerObjects = playerObjects;
        if (!GameManager.Instance.isLocalPLay)
        {
            // Check if all players are still in room - if not deactivate
            for (int i = 0; i < playerObjects.Count; i++)
            {
                bool contains = false;
                if (!playerObjects[i].id.Contains("_BOT"))
                {
                    for (int j = 0; j < PhotonNetwork.PlayerList.Length; j++)
                    {
                        if (PhotonNetwork.PlayerList[j].NickName.Split('|')[1].Equals(playerObjects[i].id))
                        {
                            contains = true;
                            break;
                        }
                    }

                    if (!contains)
                    {
                        GameManager.Instance.readyPlayersCount++;
                        Debug.Log("Ready players: " + GameManager.Instance.readyPlayersCount);
                        //      setPlayerDisconnected(i);
                    }
                }
            }
        }
        TimerText.transform.parent.gameObject.SetActive(false);

        if (!GameManager.Instance.classicMode && !GameManager.Instance.offlineMode && !GameManager.Instance.isLocalMultiplayer && !GameManager.Instance.isLocalPLay)

        {
            TimerText.transform.parent.gameObject.SetActive(true);

            Invoke("Clock", 1.0f);
        }
        else
        {
            //Players[0].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);
            //Players[1].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);
            //Players[2].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);
            //Players[3].GetComponent<PlayerAvatarController>().ScoreText.gameObject.SetActive(false);

        }
        //  CheckPlayersIfShouldFinishGame(true);

        StartCoroutine(waitForPlayersToStart());

    }
    void Clock()
    {
        if (GameManager.Instance.classicMode || GameManager.Instance.offlineMode || GameManager.Instance.isLocalMultiplayer || GameManager.Instance.isLocalPLay || FinishWindowActive)
        {

            return;
        }

        Timer--;
        string min = ((int)(Timer / 60)).ToString();
        string sec = ((int)(Timer % 60)).ToString();
        if (min.Length == 1)
            min = "0" + min;
        if (sec.Length == 1)
            sec = "0" + sec;

        TimerText.text = min + " : " + sec;

        if (Timer == 0)
        {
            StopTimers();
            Debug.Log("Gameover2");
            if (PhotonNetwork.IsMasterClient)
            {
                photonView.RPC("GameOver", RpcTarget.All);
            }
        }
        if (Timer > 0)
            Invoke("Clock", 1.0f);

        if (PhotonNetwork.IsMasterClient && Timer % 5 == 0)
        {
            photonView.RPC("SynClock", RpcTarget.Others, Timer);
        }
    }
    void CheckInternetConnection()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.Log("No internet connection.");
            NointernetWindow.SetActive(true);
        }
        else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
        {
            Debug.Log("Connected via carrier data network.");
            NointernetWindow.SetActive(false);
        }
        else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
        {
            Debug.Log("Connected via WiFi or LAN.");
            NointernetWindow.SetActive(false);
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Call your custom function
            LeaveGame(false);
        }
        if (GameManager.Instance.isTournament)
        {
            TournamentturnsText.text = TournamentTurns + " / 30";
        }

        GameManager.Instance.MyScore = int.Parse(myscoretext.text);
        GameManager.Instance.BotScore = int.Parse(botscoretext.text);

        try
        {
            if (playerObjects[currentPlayerIndex].id == myId)
            {
                GameManager.Instance.playerturn = true;
            }
            else
            {
                GameManager.Instance.playerturn = false;
            }
        }
        catch
        {

        }


        int ping = PhotonNetwork.GetPing();
        //  CheckInternetConnection();
        // Update the text component with the ping value
        PingText.text = $"{ping} ms";
        //Debug.Log("Active Player in Room: " + ActivePlayersInRoom);
        if (checkplayerstatus == 0)
        {
            //  connectionLostwindow.SetActive(true);
        }
        CheckInternet();
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                //   NewTimerText.text = Convert.ToInt32(timeRemaining) + " Secs";
            }
            else
            {
                //  Debug.Log("Time has run out!");
                // GameOver();
                timeRemaining = 0;
                timerIsRunning = false;
            }
        }
    }




    [PunRPC]
    private void SynClock(int ttimer)
    {
        Timer = ttimer;

    }


    private IEnumerator UpdatePoints(string playerid, string points)
    {
        Debug.Log("Update Points Called" + points);
        WWWForm form = new WWWForm();
        form.AddField("playerid", playerid);

        form.AddField("points", points);
        form.AddField("league_id", GameManager.Instance.league_id);

        Debug.Log("LeagueID:#" + GameManager.Instance.league_id);
        Debug.Log("Points:#" + points);


        string url = StaticStrings.baseURL + "api/player/updateleaguepoint";  // ye api hai

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();


            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }

            else
            {

            }
        }
    }
    [PunRPC]
    public void GameOver()
    {
        Debug.Log("Game Over Called");

        //  skipwindow.SetActive(false);
        positionwindow.SetActive(true);

        int[] scores = new int[playerObjects.Count];
        Dictionary<int, PlayerObject> scoreMap = new Dictionary<int, PlayerObject>();

        for (int i = 0; i < playerObjects.Count; i++)
        {
            int playerScore = playerObjects[i].pawns[0].GetComponent<LudoPawnController>().PAC.Score;
            scores[i] = playerScore;
            scoreMap[playerScore] = playerObjects[i];
        }

        int myscore = playerObjects.Find(p => p.id == PhotonNetwork.NickName.Split('|')[1])?.pawns[0].GetComponent<LudoPawnController>().PAC.Score ?? 0;

        int maxValue = scores.Max();
        int maxIndex = scores.ToList().IndexOf(maxValue);
        Array.Sort(scores);

        int secondMaxValue = scores.Length > 1 ? scores[scores.Length - 2] : 0;

        Debug.Log("My Score: " + myscore);
        Debug.Log("Max Score: " + maxValue);
        Debug.Log("Second Max Score: " + secondMaxValue);

        PlayerObject winningPlayer = scoreMap[maxValue];

        bool isLocalPlayerWinner = (winningPlayer.id == PhotonNetwork.NickName.Split('|')[1]);
        if (GameManager.Instance.OpponentLeft)
        {

        }
        else
        {

        }
        if (GameManager.Instance.OpponentLeft)
        {
            GameFinishTitle.text = "Opponent Left, You Win this Match!";

        }
        else if
         (isLocalPlayerWinner)
        {
            GameFinishTitle.text = "You Win this Match!";
        }
        else
        {
            GameFinishTitle.text = "You Loss!";
        }
        if (GameManager.Instance.isTournament)
        {
            GameFinishTitle.text = "Game Finished, Please wait for Result to Out";
        }
        first = scores[scores.Length - 1];
        second = scores.Length > 1 ? scores[scores.Length - 2] : 0;
        ps[0].text = first.ToString();
        ps[1].text = second.ToString();

        SetFinishGame(winningPlayer.id, isLocalPlayerWinner);

        if (GameManager.Instance.isTournament)
        {
            StartCoroutine(UpdateTournamentScore((first + GameManager.Instance.totalkill).ToString()));
        }

        ShowGameFinishWindow();
        Debug.Log("Game Finish Window Called for Player: " + winningPlayer.id);
    }


    private bool WasInBG = false;
    private bool AllowRejoin = false;
    private DateTime leavetime;



    // Called when the application gains or loses focus

    string GetStringBeforeBot(string largestring)
    {
        string searchString = "_BOT";
        int index = largestring.IndexOf(searchString);

        if (index >= 0)
        {
            return largestring.Substring(0, index);
        }
        else
        {
            Debug.LogWarning("Substring not found.");
            return largestring; // Or handle this case as needed
        }
    }
    void CheckPlayers()
    {
        /*  if (GameManager.Instance.isLocalPLay || GameManager.Instance.isPlayingWithComputer)
              return;

          if (PhotonNetwork.room.PlayerCount == 1 && !GameManager.Instance.Online_Bot_Mode)
          {
              if (ILoss)
                  LostGame();
              else
                  WonGame();


          }

          Invoke("CheckPlayers", 2.0f);*/
    }

    private void Rejoin()
    {
        connectionLostwindow.SetActive(false);
        SetTurn();
        AllowRejoin = false;
        if (!GameManager.Instance.isLocalPLay && !GameManager.Instance.isPlayingWithComputer)
            Sy();


    }


    private void Sy()
    {
        if (GameManager.Instance.isLocalPLay || GameManager.Instance.isLocalMultiplayer)
            return;
        if (WasInBG)
            photonView.RPC("TellServerToSync", RpcTarget.Others);
        WasInBG = false;

    }

    private void SYN()
    {
        if (GameManager.Instance.isLocalPLay || GameManager.Instance.isLocalMultiplayer)
            return;

        if (!WasInBG)
        {
            string pawnposes = "";
            for (int i = 0; i < 8; i++)
            {
                if (i == 0)
                    pawnposes = FindObjectOfType<Sync>().Pawns[i].GetComponent<LudoPawnController>().currentPosition.ToString();
                else
                    pawnposes += "|" + FindObjectOfType<Sync>().Pawns[i].GetComponent<LudoPawnController>().currentPosition.ToString();

            }
            string t = "";
            t = PlayersTimers[0].GetComponent<UpdatePlayerTimer>().timer.fillAmount + "|" + PlayersTimers[2].GetComponent<UpdatePlayerTimer>().timer.fillAmount;
            string one = "";

            if (GameManager.Instance.isMyTurn)
            {
                one = "1"; //setCurrentPlayerIndex(otherindex);
            }
            else
            {
                one = "2"; //setCurrentPlayerIndex(myIndex);
            }
            int y = Players[0].GetComponent<PlayerAvatarController>().skipsCOunt;
            int x = Players[2].GetComponent<PlayerAvatarController>().skipsCOunt;

            photonView.RPC("ShowMissWindow", RpcTarget.All);


            photonView.RPC("SyncPos", RpcTarget.Others, t, one, y.ToString() + "|" + x.ToString());
        }
    }

    [PunRPC]
    void TellServerToSync()
    {
        if (!WasInBG)
        {
            SYN();
        }
    }

    [PunRPC]
    void SyncPos(string timers, string o, string sk)
    {
        //  print("RPC");
        FindObjectOfType<Sync>().PawnPos(timers, o, sk);
    }

    public void LostGame()
    {

        StopTimers();
        // SetFinishGame(PhotonNetwork.player.NickName.Split('|')[1], false);
        ShowGameFinishWindow(); Debug.Log("Game Ginish Window 2 Called");
        connectionLostwindow.SetActive(false);
        /*     if (PhotonNetwork.inRoom)
                 PhotonNetwork.LeaveRoom();*/
        // CheckPlayersIfShouldFinishGame();

    }

    public void WonGame()
    {
        iFinished = false;
        connectionLostwindow.SetActive(false);
        StopAndFinishGame(true);
        Debug.Log("STop and finish game 1");

    }

    IEnumerator updateUserGame(WWW www)
    {
        yield return www;
        /*
         // check for errors
         if (www.error == null)
         {
            Debug.Log("WWW Result!: " + www.text);// contains all the data sent from the server
         }
         else{
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
         }
        */
    }

    private IEnumerator UpdateTournamentChance()
    {
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("league_id", PlayerPrefs.GetString("MID", ""));

        string url = StaticStrings.baseURL + "api/join/updatechnace"; // route you created
        Debug.Log(url);

        using (UnityWebRequest req = UnityWebRequest.Post(url, form))
        {
            yield return req.SendWebRequest();

            // Log server response for debugging
            string resp = req.downloadHandler != null ? req.downloadHandler.text : "";
            Debug.Log(resp);

#if UNITY_2020_2_OR_NEWER
            if (req.result != UnityWebRequest.Result.Success)
#else
        if (req.isNetworkError || req.isHttpError)
#endif
            {
                Debug.LogError(req.error);
            }
            else
            {
                JSONNode json = JSON.Parse(resp);
                if (json != null && json["notice"] == "Chances Used Updated")
                {
                    Debug.Log("Chance incremented successfully.");
                }
                else
                {
                    Debug.LogWarning("Chance update failed: " + (json != null ? json["notice"] : "Invalid JSON"));
                }
            }
        }
    }

    private IEnumerator UpdateTournamentScore(string score)
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("league_id", PlayerPrefs.GetString("MID", ""));
        form.AddField("points", score);


        string url = StaticStrings.baseURL + "api/player/updateleaguepoint";
        Debug.Log(url);
        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text); // there ?

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "Points Added")
                {
                    Debug.Log("League Score Updated");




                }
            }
        }
    }
    private IEnumerator JoinFees()
    {
        StartCoroutine(CreateHistoryOnJoin());
        Debug.Log("Join fee called");
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("bidamount", GameManager.Instance.payoutCoins);
        form.AddField("roomcode", currentRoomID);
        if (GameManager.Instance.isSankenLadder)
        {
            form.AddField("gamename", "Snake and Ladders");
        }
        else
        {
            form.AddField("gamename", "Ludo");
        }
        Debug.Log("Bud amount" + GameManager.Instance.payoutCoins);
        string url = StaticStrings.baseURL + "api/join/game";
        Debug.Log(url);
        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text); // there ?

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "Coin Updated")
                {
                    Debug.Log("Entry Charged !");
                    PlayerPrefs.SetInt("Coins", int.Parse(jsonNode["totalcoin"].Value));



                }
            }
        }
    }
    private IEnumerator JoinFeesBot(string botid)
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", botid);
        form.AddField("bidamount", PlayerPrefs.GetInt("EN"));
        form.AddField("roomcode", currentRoomID);
        if (GameManager.Instance.isSankenLadder)
        {
            form.AddField("gamename", "Snake and Ladders");
        }
        else
        {
            form.AddField("gamename", "Ludo");
        }
        Debug.Log("Bud amount" + PlayerPrefs.GetInt("EN", 0));
        string url = StaticStrings.baseURL + "api/join/game";
        Debug.Log(url);
        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text); // there ?

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "Coin Updated")
                {
                    Debug.Log("Entry Charged !");
                    PlayerPrefs.SetInt("Coins", int.Parse(jsonNode["totalcoin"].Value));



                }
            }
        }
    }

    private IEnumerator waitForPlayersToStart()
    {

        yield return new WaitForSeconds(0.1f);


        if (GameManager.Instance.readyPlayersCount < requiredToStart)
        {
            StartCoroutine(waitForPlayersToStart());
        }
        else
        {
            AllPlayersReady = true;
            SetTurn();

            // if (myIndex == 0)
            // {
            //     SetMyTurn();
            //     playerObjects[0].dice.GetComponent<GameDiceController>().DisableDiceShadow();
            // }
            // else
            // {
            //     SetOpponentTurn();
            //     playerObjects[currentPlayerIndex].dice.GetComponent<GameDiceController>().DisableDiceShadow();
            // }

        }


    }

    public int GetCurrentPlayerIndex()
    {
        return currentPlayerIndex;
    }

    public void TIPButton()
    {
        if (TIPObject.activeSelf)
        {
            TIPObject.SetActive(false);
        }
        else
        {
            TIPObject.SetActive(true);
        }
    }

    public void FacebookShare()
    {
        if (PlayerPrefs.GetString("LoggedType").Equals("Facebook"))
        {

            Uri myUri = new Uri("https://ludoone.com/ludo.apk");
#if UNITY_IPHONE
            myUri = new Uri("https://itunes.apple.com/us/app/apple-store/id" + StaticStrings.ITunesAppID);
#endif

            /*    FB.ShareLink(
                    myUri,
                    StaticStrings.facebookShareLinkTitle,
                    callback: ShareCallback
                );*/
        }
    }
    /*
    private void ShareCallback(IShareResult result)
    {
        if (result.Cancelled || !String.IsNullOrEmpty(result.Error))
        {
            Debug.Log("ShareLink Error: " + result.Error);
        }
        else if (!String.IsNullOrEmpty(result.PostId))
        {
            // Print post identifier of the shared content
            Debug.Log(result.PostId);
        }
        else
        {
            // Share succeeded without postID
            GameManager.Instance.playfabManager.addCoinsRequest(StaticStrings.rewardCoinsForShareViaFacebook);
            Debug.Log("ShareLink success!");
        }
    }
    */
    public void StopAndFinishGame(bool won)
    {
        StopTimers();
        if (won)
            SetFinishGame(PhotonNetwork.LocalPlayer.NickName.Split('|')[1], true);

        else
            SetFinishGame(PhotonNetwork.LocalPlayer.NickName.Split('|')[1], false);

        ShowGameFinishWindow(); Debug.Log("Game Ginish Window 3 Called");
        Debug.Log("SetFinish 6");
    }

    public void ShareScreenShot()
    {

#if UNITY_ANDROID
        string text = StaticStrings.ShareScreenShotText;
        text = text + " " + StaticStrings.baseURL + StaticStrings.AndroidPackageName;
        ScreenShotController.GetComponent<NativeShare>().ShareScreenshotWithText(text);
#elif UNITY_IOS
        string text = StaticStrings.ShareScreenShotText;
        text = text + " " + "https://itunes.apple.com/us/app/apple-store/id" + StaticStrings.ITunesAppID;
        ScreenShotController.GetComponent<NativeShare>().ShareScreenshotWithText(text);
#endif


    }

    public void ShowGameFinishWindow()

    {
        Debug.Log("Show Game Finish WIndow Called");
        // connectionLostwindow.SetActive(false);

        if (!FinishWindowActive)
        {
            Debug.Log("Show Game Finish WIndow Called 2");
            //AdsManager.Instance.adsScript.ShowAd(AdLocation.GameFinishWindow);
            FinishWindowActive = true;

            List<PlayerObject> otherPlayers = new List<PlayerObject>();

            for (int i = 0; i < playerObjects.Count; i++)
            {
                PlayerAvatarController controller = playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>();
                if (controller.Active && !controller.finished)
                {
                    otherPlayers.Add(playerObjects[i]);
                }
            }
            // GameManager.Instance.initMenuScript.PlayBackgroundMusic();

            GameFinishWindow.GetComponent<GameFinishWindowController>().showWindow(playersFinished, otherPlayers, firstPlacePrize, secondPlacePrize, playerObjects);
        }
        if (GameManager.Instance.isLeague)
        {
            for (int i = 0; i < ps.Length; i++)
            {
                Debug.Log(PlayerPrefs.GetString("PlayerName"));
                if (playersname[i].text == PlayerPrefs.GetString("PlayerName"))
                {
                    StartCoroutine(UpdatePoints(PlayerPrefs.GetString("PID"), ps[i].text));
                }
                else
                {
                    StartCoroutine(UpdatePointsBot(playersname[i].text, ps[i].text));
                }

            }
        }
    }

    private void ButtonClick(string id)
    {

        int index = 0;

        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id == id)
            {
                index = i;
                break;
            }
        }

        CurrentPlayerID = id;

        if (playerObjects[index].AvatarObject.GetComponent<PlayerAvatarController>().Active)
        {
            PlayerInfoWindow.GetComponent<PlayerInfoController>().ShowPlayerInfo(playerObjects[index].avatar, playerObjects[index].name, playerObjects[index].data);
        }

    }




    public void FinishedGame()
    {
        if (GameManager.Instance.currentPlayer.id == PhotonNetwork.LocalPlayer.NickName.Split('|')[1])
        {
            SetFinishGame(GameManager.Instance.currentPlayer.id, true);
        }
        else
        {
            SetFinishGame(GameManager.Instance.currentPlayer.id, false);
        }
        Debug.Log("SetFinish 7");
        // SetFinishGame(PhotonNetwork.player.NickName, true);
    }
    private string Wintype = "twoplayerwin";
    private bool FinishedGamee = false;
    private void SetFinishGame(string id, bool me)
    {
        // skipwindow.SetActive(false);
        if (FinishedGamee)
            return;

        FinishedGamee = true;
        Debug.Log("id====" + id + "me=====" + me);

        if (!me || !iFinished)
        {
            Debug.Log("SET FINISH" + me);
            ActivePlayersInRoom--;

            int index = GetPlayerPosition(id);


            if (index == -1)
                index = 0;
            playersFinished.Add(playerObjects[index]);


            PlayerAvatarController controller = playerObjects[index].AvatarObject.GetComponent<PlayerAvatarController>();
            controller.Name.GetComponent<TMP_Text>().text = "";
            controller.Active = false;
            controller.finished = true;

            //playerObjects[index].dice.SetActive(false);
            playerObjects[index].dice[0].SetActive(false);
            playerObjects[index].dice[1].SetActive(false);
            playerObjects[index].dice[2].SetActive(false);
            playerObjects[index].dice[3].SetActive(false);


            int position = playersFinished.Count;
            if (position == 1)
            {
                controller.Crown.SetActive(true);
            }

            if (me)
            {
                PhotonNetwork.KeepAliveInBackground = StaticStrings.photonDisconnectTimeoutLong;
                iFinished = true;
                if (ActivePlayersInRoom >= 0)
                {
                    string eventData = PhotonNetwork.LocalPlayer.NickName.Split('|')[1]; // Extract required data

                    // Define event options (send to all players)
                    RaiseEventOptions eventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                    SendOptions sendOptions = new SendOptions { Reliability = true };

                    // Raise event in PUN 2
                    PhotonNetwork.RaiseEvent((byte)EnumPhoton.FinishedGame, eventData, eventOptions, sendOptions);
                    Debug.Log("set finish call finish turn");
                    SendFinishTurn();
                }


                Debug.Log("--pos->" + position);

                if (position == 1)
                {
                    WinSound.Play();
                    Debug.Log("-type-->" + GameManager.Instance.type);
                    if (GameManager.Instance.type == MyGameType.TwoPlayer)
                    {

                        Wintype = "twoplayerwin";



                    }
                    else if (GameManager.Instance.type == MyGameType.FourPlayer)
                    {
                        Wintype = "fourplayerwin";


                    }
                    else if (GameManager.Instance.type == MyGameType.Private)
                    {
                        Wintype = "Private";


                    }

                }
                else if (position == 2 && GameManager.Instance.type == MyGameType.FourPlayer)
                {

                }



            }
            else if (GameManager.Instance.currentPlayer.isBot)
            {
                SendFinishTurn();
            }
            controller.setPositionSprite(position);

        }

    }


    private IEnumerator UpdateTournamentScore(string playerid, string score, bool win)
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", playerid);
        form.AddField("score", score);
        if (win)
        {
            form.AddField("won", 1);
        }
        else
        {
            form.AddField("won", 0);
        }

        form.AddField("tid", GameManager.Instance.Tournamentid);


        string url = StaticStrings.baseURL + "api/player/update_tornament_score";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                print("Error");

            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "User Win Status Update")
                {

                }
            }
        }
    }

    private IEnumerator WinAmountBot(float win, bool status, string botid)
    {

        if (!GameManager.Instance.isTournament)
        {
            Debug.Log("Bot Win AmountCalled" + botid);
            if (status)
            {
                StartCoroutine(LeaveHistoryBot(botid, "win"));
            }
            else
            {
                StartCoroutine(LeaveHistoryBot(botid, "loss"));
            }
            string entrycoin = GameManager.Instance.payoutCoins.ToString();
            string wincoin = Mathf.Abs(win - GameManager.Instance.payoutCoins).ToString();
            Debug.Log("total win--->" + win);
            Debug.Log("winamount-->" + (Mathf.Abs(win - GameManager.Instance.payoutCoins)).ToString());
            Debug.Log("entrycoin-->" + GameManager.Instance.payoutCoins.ToString());
            WWWForm form = new WWWForm();
            form.AddField("playerid", botid);
            form.AddField("entrycoin", entrycoin);
            form.AddField("winamount", wincoin);
            form.AddField("status", "win");
            form.AddField("wintype", Wintype);

            string url = StaticStrings.baseURL + "api/gameplay/status";

            using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
            {
                yield return handshake.SendWebRequest();
                Debug.Log(handshake.downloadHandler.text);

                if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
                {
                    print("Error");

                }
                else
                {
                    JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                    if (jsonNode["notice"] == "User Win Status Update")
                    {
                        Debug.Log("Bot Won Amount added !");
                        PlayerPrefs.SetInt("Coins", int.Parse(jsonNode["totalcoin"].Value));

                    }
                }
            }
        }
    }
    public bool WonApicalled = false;

    public int GetPlayerPosition(string id)
    {
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id.Equals(id))
            {
                return i;
            }
        }
        return -1;
    }

    public void SendFinishTurn()
    {
        if (!FinishWindowActive && ActivePlayersInRoom > 1)
        {
            if (GameManager.Instance.currentPlayer.isBot)
            {
                BotDelay();
            }
            else
            {
                int eventData = myIndex; // Sending player index

                // Define event options (send to all players)
                RaiseEventOptions eventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                SendOptions sendOptions = new SendOptions { Reliability = true };

                // Raise event in PUN 2
                PhotonNetwork.RaiseEvent((byte)EnumPhoton.NextPlayerTurn, eventData, eventOptions, sendOptions);

                //currentPlayerIndex = (myIndex + 1) % playerObjects.Count;

                Debug.Log("PLAYER BEFORE: " + currentPlayerIndex);

                setCurrentPlayerIndex(myIndex);

                Debug.Log("PLAYER AFTER: " + currentPlayerIndex + " isbot: " + GameManager.Instance.currentPlayer.isBot);

                SetTurn();
                //SetOpponentTurn();

                GameManager.Instance.miniGame.setOpponentTurn();
            }
        }
    }


    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        PhotonNetwork.NetworkingClient.EventReceived += OnEvent;
    }

    void OnDestroy()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= OnEvent;
    }

    public void OnEvent(EventData photonEvent)
    {
        byte eventCode = photonEvent.Code;
        object content = photonEvent.CustomData;

        Debug.Log("Received event:========> " + eventCode);

        if (eventCode == (byte)EnumPhoton.NextPlayerTurn)
        {
            int playerIndex = (int)content;
            if (playerObjects[playerIndex].AvatarObject.GetComponent<PlayerAvatarController>().Active &&
                currentPlayerIndex == playerIndex)
            {
                if (!FinishWindowActive)
                {
                    setCurrentPlayerIndex(playerIndex);
                    SetTurn();
                }
            }
        }
        else if (eventCode == (byte)EnumPhoton.SendChatMessage)
        {
            object[] data = (object[])photonEvent.CustomData;

            int actorNumber = (int)data[0];
            string sender = (string)data[1];
            string message = (string)data[2];

            bool isMine = actorNumber == PhotonNetwork.LocalPlayer.ActorNumber;

            ChatMessage chatMsg = new ChatMessage
            {
                actorNumber = actorNumber,
                sender = sender,
                message = message
            };

            HandleMessage(chatMsg, isMine);
        }
        else if (eventCode == (byte)EnumPhoton.AddFriend)
        {
            if (PlayerPrefs.GetInt(StaticStrings.FriendsRequestesKey, 0) == 0)
            {
                string[] data = ((string)content).Split(';');
                // if (PhotonNetwork.LocalPlayer.NickName.Equals(data[2]))
                //    invitiationDialog.GetComponent<PhotonChatListener2>().showInvitationDialog(data[0], data[1], null);
            }
            else
            {
                Debug.Log("Invitations OFF");
            }
        }
        else if (eventCode == (byte)EnumPhoton.FinishedGame)
        {
            string message = (string)content;
            SetFinishGame(message, false);
        }
        else if (eventCode == (byte)EnumPhoton.MicToggle)
        {
            object[] data = (object[])content;

            int index = (int)data[0];
            bool isMicOn = (bool)data[1];

            HandleMicUI(index, isMicOn);
        }

        if (GameManager.Instance.classicMode)
        {
            CheckPlayersIfShouldFinishGame(true);
        }
    }


    private void SetMyTurn()
    {
        GameManager.Instance.isMyTurn = true;

        if (GameManager.Instance.miniGame != null)
        {
            Debug.Log("Set Turn2");
            TournamentTurns++;
            GameManager.Instance.miniGame.setMyTurn();
        }

        StartTimer();
    }

    private void BotTurn()
    {
        int check = PlayerPrefs.GetInt("SoundEnabled");
        if (check == 1)
        {
            oppoTurnSource.Play();
        }
        //GameManager.Instance.currentPlayer = playerObjects[currentPlayerIndex];
        GameManager.Instance.isMyTurn = false;
        Debug.Log("Bot Turn");
        StartTimer();

        GameManager.Instance.miniGame.BotTurn(true);

        //Invoke("BotDelay", 2.0f);

    }

    private void SetTurn()
    {
        if (GameManager.Instance.isTournament)
        {
            if (TournamentTurns >= 30)
            {
                GameOver();
            }
            currentPlayerIndex = 3;
        }
        Debug.Log("SET TURN CALLED" + playerObjects[currentPlayerIndex].id);


        for (int i = 0; i < playerObjects.Count; i++)
        {
            for (int j = 0; j < playerObjects[i].dice.Length; j++)
            {
                var diceObj = playerObjects[i].dice[j];

                if (diceObj != null && diceObj.TryGetComponent<GameDiceController>(out var diceController))
                {
                    diceController.EnableDiceShadow();
                }
            }
        }

        for (int i = 0; i < playerObjects[currentPlayerIndex].dice.Length; i++)
        {
            var diceObj = playerObjects[currentPlayerIndex].dice[i];

            if (diceObj != null && diceObj.TryGetComponent<GameDiceController>(out var diceController))
            {
                diceController.DisableDiceShadow();
            }
        }

        GameManager.Instance.currentPlayer = playerObjects[currentPlayerIndex];
        if (GameManager.Instance.isTournament)
        {
            SetMyTurn();
        }
        else
        {

            if (playerObjects[currentPlayerIndex].id == myId)
            {
                SetMyTurn();
                Debug.Log("Set My Turn Called");
            }
            else if (playerObjects[currentPlayerIndex].isBot)
            {
                FindObjectOfType<BotIntel>().GetSteps();
                BotTurn();
            }
            else
            {
                SetOpponentTurn();
            }
        }
    }

    private void BotDelay()
    {
        if (!FinishWindowActive)
        {
            setCurrentPlayerIndex(currentPlayerIndex);
            SetTurn();
        }

    }


    public void setCurrentPlayerIndex(int current)
    {

        while (true)
        {
            current = current + 1;
            currentPlayerIndex = (current) % playerObjects.Count;

            GameManager.Instance.currentPlayer = playerObjects[currentPlayerIndex];


            if (playerObjects[currentPlayerIndex].AvatarObject.GetComponent<PlayerAvatarController>().Active) break;
        }

    }

    private void SetOpponentTurn()
    {
        Debug.Log("Opponent turn");
        int check = PlayerPrefs.GetInt("SoundEnabled");
        if (check == 1)
        {
            oppoTurnSource.Play();
        }
        GameManager.Instance.isMyTurn = false;
        /*if (playerObjects[currentPlayerIndex].id.Contains("_BOT"))
        {
            BotTurn();
        }*/

        StartTimer();
    }

    private void StartTimer()
    {
        if (!GameManager.Instance.isTournament)
        {
            for (int i = 0; i < playerObjects.Count; i++)
            {
                if (i == currentPlayerIndex)
                {
                    playerObjects[currentPlayerIndex].timer.SetActive(true);
                }
                else
                {
                    playerObjects[i].timer.SetActive(false);
                }
            }
        }

    }

    public void StopTimers()
    {
        for (int i = 0; i < playerObjects.Count; i++)
        {
            playerObjects[i].timer.SetActive(false);
        }
    }

    public void PauseTimers()
    {
        playerObjects[currentPlayerIndex].timer.GetComponent<UpdatePlayerTimer>().Pause();
    }

    public void restartTimer()
    {
        playerObjects[currentPlayerIndex].timer.GetComponent<UpdatePlayerTimer>().restartTimer();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Debug.Log("Player disconnected: " + otherPlayer.NickName);

        // Find the player who left and set them as inactive
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id.Equals(otherPlayer.NickName.Split('|')[1]))
            {

                // Mark the player as disconnected
                setPlayerDisconnected(i);
                GameManager.Instance.OpponentLeft = true;
                // Call GameOver and mark the remaining player (you) as the winner
                if (!FinishWindowActive)
                {
                    ShowGameFinishWindow();
                    Debug.Log("Opponent left. You win!");
                }
                return;
            }
        }

        // In case the game ends normally
        CheckPlayersIfShouldFinishGame(true);
    }




    public void CheckPlayersIfShouldFinishGame(bool won)
    {

        Debug.Log("Check Player shoudld finish game called");
        if (!FinishWindowActive)
        {
            if ((ActivePlayersInRoom == 1 && !iFinished))
            {
                StopAndFinishGame(won);
                Debug.Log("Stop and finish game 2");
                return;
            }

            if (ActivePlayersInRoom == 0)
            {
                StopAndFinishGame(won);
                Debug.Log("Stop and finish game 3");
                return;
            }

            if (iFinished && ActivePlayersInRoom == 1 && CheckIfOtherPlayerIsBot())
            {
                AddBotToListOfWinners();
                // StopAndFinishGame(won);
                Debug.Log("Gameover1");
                if (PhotonNetwork.IsMasterClient)
                {
                    photonView.RPC("GameOver", RpcTarget.All);
                }
                Debug.Log("Stop and finish game 4" + won);
                return;
            }

            if (ActivePlayersInRoom > 1 && iFinished)
            {
                TIPButtonObject.SetActive(true);
            }



        }
    }
    public void AddBotToListOfWinners()
    {
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id.Contains("_BOT") && playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().Active)
            {
                playersFinished.Add(playerObjects[i]);
            }
        }
    }

    public bool CheckIfOtherPlayerIsBot()
    {
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id.Contains("_BOT") && playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().Active)
            {
                playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().finished = true;
                return true;
            }
        }
        return false;
    }

    private void setPlayerDisconnected(int i)
    {
        if (!FinishWindowActive)
        {
            ActivePlayersInRoom--;
            playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().PlayerLeftRoom(true);
            //playerObjects[i].dice.SetActive(false);

            playerObjects[i].dice[0].SetActive(false);
            playerObjects[i].dice[1].SetActive(false);
            playerObjects[i].dice[2].SetActive(false);
            playerObjects[i].dice[3].SetActive(false);

            for (int j = 0; j < playerObjects[i].pawns.Length; j++)
            {
                playerObjects[i].pawns[j].GetComponent<LudoPawnController>().AddInstantly(0);
            }
        }
    }

    public void LeaveGame(bool finishWindow)
    {


        if (GameManager.Instance.isLocalMultiplayer && !GameManager.Instance.isPlayingWithComputer)
        {
            GameManager.Instance.playfabManager.roomOwner = false;
            GameManager.Instance.roomOwner = false;
            GameManager.Instance.resetAllData();
            SceneManager.LoadScene("Home");
        }
        else
        {
            if (!iFinished || finishWindow)
            {
                PlayerPrefs.SetInt("GamesPlayed", PlayerPrefs.GetInt("GamesPlayed", 1) + 1);
                SceneManager.LoadScene("Home");

                PhotonNetwork.KeepAliveInBackground = StaticStrings.photonDisconnectTimeoutLong;

                // Leave the room first
                if (PhotonNetwork.InRoom)
                {
                    PhotonNetwork.LeaveRoom();
                }

                // Reset GameManager properties
                GameManager.Instance.playfabManager.roomOwner = false;
                GameManager.Instance.roomOwner = false;
                GameManager.Instance.resetAllData();

                // Ensure Photon is fully reset
                StartCoroutine(ResetPhoton());
            }
            else
            {
                ShowGameFinishWindow();
            }
        }
    }

    private IEnumerator ResetPhoton()
    {
        Debug.Log("Resetting Photon...");

        // Wait until Photon leaves the room
        while (PhotonNetwork.InRoom)
        {
            yield return null;
        }

        Debug.Log("Leaving Photon completely...");
        PhotonNetwork.Disconnect();

        // Wait for the disconnection to complete
        while (PhotonNetwork.IsConnected)
        {
            yield return null;
        }

        Debug.Log("Photon fully disconnected.");
    }

    private IEnumerator LeaveHistoryBot(string botid, string status)
    {
        if (!GameManager.Instance.isTournament)
        {
            //leave history pe toh problem nhi hai
            Debug.Log("Bot Win Leave History Called" + botid);

            string seat = "";

            if (GameManager.Instance.type == MyGameType.TwoPlayer)
                seat = "2";
            if (GameManager.Instance.type == MyGameType.FourPlayer)
                seat = "4";
            WWWForm form = new WWWForm();
            form.AddField("playerid", botid);
            form.AddField("status", status);
            form.AddField("roomcode", currentRoomID);
            form.AddField("bid_amount", PlayerPrefs.GetInt("EN").ToString());
            form.AddField("Win_amount", PlayerPrefs.GetInt("WINAMT").ToString());
            form.AddField("loss_amount", PlayerPrefs.GetInt("EN").ToString());
            form.AddField("seat_limit", seat);
            string gameName;

            if (GameManager.Instance.isSankenLadder)
            {
                gameName = "Snake & Ladder";
            }
            else if (GameManager.Instance.classicMode)
            {
                gameName = "Ludo Classic";
            }
            else
            {
                gameName = "Ludo Timer";
            }

            form.AddField("game_name", gameName);
            Debug.Log("Myfrom" + form);
            form.AddField("oppo1", PlayerPrefs.GetString("PID"));
            form.AddField("oppo2", GameManager.Instance.Name2.ToString());
            form.AddField("oppo3", GameManager.Instance.Name3.ToString());


            string url = StaticStrings.baseURL + "api/player/playerhistory";  // ye api hai

            using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
            {
                yield return handshake.SendWebRequest();


                if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
                {
                    Debug.Log(handshake.error.ToString());
                }

                else
                {

                }
            }
        }
    }

    private IEnumerator UpdatePointsBot(string playerid, string points)
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", playerid);

        form.AddField("points", points);
        form.AddField("league_id", GameManager.Instance.league_id);

        Debug.Log("LeagueID:#" + GameManager.Instance.league_id);
        Debug.Log("PointsBot:#" + points);


        string url = StaticStrings.baseURL + "api/player/updateleaguepointbot";  // ye api hai

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();


            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }

            else
            {

            }
        }
    }

    public void SetMute(bool isMuted)
    {
        if (isMuted)
        {
            WinSound.Stop();
            oppoTurnSource.Stop();
            myTurnSource.Stop();
            // audioMixer.SetFloat("MasterVolume", -80f); // -80dB effectively mutes the audio
        }
        else
        {
            // audioMixer.SetFloat("MasterVolume", 0f); // 0dB is the normal volume
        }
    }

    IEnumerator CreateHistoryOnJoin()
    {
        Debug.Log("Create Game History on Join Called ");
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("bid_amount", GameManager.Instance.payoutCoins.ToString());
        form.AddField("seat_limit", GameManager.Instance.type == MyGameType.TwoPlayer ? "2" : "4");
        form.AddField("oppo1", GameManager.Instance.Name1);
        form.AddField("oppo2", GameManager.Instance.Name2);
        form.AddField("oppo3", GameManager.Instance.Name3);
        form.AddField("roomcode", currentRoomID);
        string gameName;

        if (GameManager.Instance.isSankenLadder)
        {
            gameName = "Snake & Ladder";
        }
        else if (GameManager.Instance.classicMode)
        {
            gameName = "Ludo Classic";
        }
        else
        {
            gameName = "Ludo Timer";
        }

        form.AddField("game_name", gameName);

        using (UnityWebRequest req = UnityWebRequest.Post(StaticStrings.baseURL + "api/game/history/create", form))
        {
            yield return req.SendWebRequest();
            Debug.Log("Game history created: " + req.downloadHandler.text);
        }
    }
    private IEnumerator IncrementChance(string playerId, string leagueId)
    {
        WWWForm form = new WWWForm();
        form.AddField("playerid", playerId);
        form.AddField("league_id", leagueId);

        string url = StaticStrings.baseURL + "api/league/chance/increment"; // matches the PHP route we made

        using (UnityWebRequest req = UnityWebRequest.Post(url, form))
        {
            yield return req.SendWebRequest();

            if (req.isHttpError || req.isNetworkError)
            {
                Debug.LogWarning("Chance increment failed: " + req.error);
            }
            else
            {
                Debug.Log("Chance incremented: " + req.downloadHandler.text);
            }
        }
    }

    #region VOICE
    
    bool isMuted;

    public void OnMicButtonClick()
    {
        isMuted = !isMuted;
        bool isMicOn = !isMuted;

        SendMicStatus(isMicOn);
    }

    private void SendMicStatus(bool isMicOn)
    {
        object[] data = new object[]
        {
                PhotonNetwork.LocalPlayer.ActorNumber,
                isMicOn
        };

        PhotonNetwork.RaiseEvent(
            (byte)EnumPhoton.MicToggle,
            data,
            new RaiseEventOptions { Receivers = ReceiverGroup.All },
            new SendOptions { Reliability = true }
        );
    }

    private void HandleMicUI(int actorNumber, bool isMicOn)
    {
        int index = GetUIIndex(actorNumber);
        if (index == -1) return;

        if (index == GetMyMappedIndex()) return;

        if (index < PlayersMic.Length)
        {
            PlayerMicUI playerMicUI = PlayersMic[index].GetComponent<PlayerMicUI>();
            
            if (playerMicUI) 
                playerMicUI.SetMic(isMicOn);
        }
    }

    #endregion


    #region CHAT

    public void SendChatMessage(string message)
    {
        if (!msgContainer.gameObject.activeInHierarchy)
        {
            TogglePanelUI panel = PanelManager.Instance.GetPanelByIndex(0);

            if (panel != null)
            {
                PanelManager.Instance.TogglePanel(panel);
            }
        }

        if (string.IsNullOrWhiteSpace(message)) return;

        object[] data = new object[]
        {
                PhotonNetwork.LocalPlayer.ActorNumber,
                PhotonNetwork.NickName,
                message
        };

        PhotonNetwork.RaiseEvent(
            (byte)EnumPhoton.SendChatMessage,
            data,
            new RaiseEventOptions { Receivers = ReceiverGroup.All },
            new SendOptions { Reliability = true }
        );

        inputField.text = "";
    }

    private void HandleMessage(ChatMessage chatMsg, bool isMine)
    {
        if (isMine)
        {
            CreateMessage(chatMsg, true);
            ScrollToBottom();
            return;
        }

        if (msgContainer.gameObject.activeInHierarchy)
        {
            CreateMessage(chatMsg, false);
            ScrollToBottom();
        }
        else
        {
            int index = GetUIIndex(chatMsg.actorNumber);
            if (index == -1) return;

            if (IsValidIndex(index))
            {
                ShowPopup(chatMsg, index);
            }

            // Store message anyway
            CreateMessage(chatMsg, false);
        }
    }

    private void CreateMessage(ChatMessage chatMsg, bool isMine)
    {
        GameObject prefab = GetPrefab(chatMsg.message, isMine);
        GameObject go = Instantiate(prefab, msgContainer);

        go.transform.GetChild(0).GetChild(0)
                .GetComponent<TextMeshProUGUI>().text = chatMsg.message;

        go.transform.GetChild(1)
            .GetComponent<TextMeshProUGUI>().text = "@" + chatMsg.sender;
    }

    private GameObject GetPrefab(string message, bool isMine)
    {
        bool isEmoji = message.Contains("<sprite=");

        if (isMine)
            return isEmoji ? myEmojiMsgPrefab : myMsgPrefab;
        else
            return isEmoji ? otherEmojiMsgPrefab : otherMsgPrefab;
    }

    private void ShowPopup(ChatMessage chatMsg, int index)
    {
        var popup = chatMessagePopups[index];
        popup.gameObject.SetActive(true);
        popup.SetText(chatMsg.message);

        StartCoroutine(HidePopup(popup));
    }

    private IEnumerator HidePopup(ChatMessagePopup popup)
    {
        yield return new WaitForSeconds(2f);
        popup.gameObject.SetActive(false);
    }

    #endregion

    #region UTILS

    private int GetUIIndex(int actorNumber)
    {
        var manager = GameManager.Instance.playfabManager;
        var mapping = manager.actorToUIIndex;

        if (!mapping.TryGetValue(actorNumber, out int index))
        {
            manager.SetupPlayerMapping();
            mapping = manager.actorToUIIndex;

            if (!mapping.TryGetValue(actorNumber, out index))
                return -1;
        }

        return index;
    }

    private bool IsValidIndex(int index)
    {
        return index >= 0 && index < chatMessagePopups.Count;
    }

    private void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();
        chatScroll.verticalNormalizedPosition = 0f;
    }

    private int GetMyMappedIndex()
    {
        if (ActivePlayersInRoom == 2)
        {
            if (SecondPlayerOnDiagonal)
                return myIndex == 0 ? 0 : 3;
            else
                return myIndex;
        }

        return myIndex;
    }

    #endregion
}

[System.Serializable]
public class ChatMessage
{
    public string sender;
    public string message;
    public string time;
    public int actorNumber;

    public ChatMessage() { }

    public ChatMessage(string sender, string msg, int actorNumber)
    {
        this.sender = sender;
        message = msg;
        time = System.DateTime.Now.ToString("HH:mm");
        this.actorNumber = actorNumber;
    }
}

[System.Serializable]
public class PlayerDiceList
{
    public GameObject diceManager;
    public List<GameObject> dices;
}