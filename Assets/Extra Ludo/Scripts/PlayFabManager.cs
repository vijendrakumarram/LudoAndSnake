using UnityEngine;
using System.Collections;

using System;
using UnityEngine.SceneManagement;

using System.Collections.Generic;
using Photon.Chat;
using Photon.Pun;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Text.RegularExpressions;
using AssemblyCSharp;
using System.Reflection;
using SimpleJSON;
using ExitGames.Client.Photon;
using System.Security.Cryptography;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;

[System.Serializable]
public class ReferralDetails
{
    public string referral_code;
    public string referral_earnings;
    public string otp_code;
    public string status;

    // public string date_created;
}

[System.Serializable]
public class ReferralDetail
{
    // public List<ReferralDetails> value;
    public List<ReferralDetails> data;
    // public List<ReferralDetails> message;
}

[System.Serializable]
public class ServerDetails
{
    public string status;
    public string api_key;
    public string app_version;
    // public string date_created;
}

[System.Serializable]
public class ServerDetail
{
    // public List<ReferralDetails> value;
    public List<ServerDetails> data;
    // public List<ReferralDetails> message;
}

public class PlayFabManager : MonoBehaviourPunCallbacks
{

    public Sprite[] avatarSprites;

    public string PlayFabId;

    public string authToken;
    public string POSTAddUserURL = "#";
    public bool multiGame = true;
    public bool roomOwner = false;
    //  private FacebookManager fbManager;
    public GameObject fbButton;

    public ChatClient chatClient;
    private bool alreadyGotFriends = false;
    public GameObject menuCanvas;
    public GameObject MatchPlayersCanvas;
    public GameObject splashCanvas;
    public bool opponentReady = false;
    public bool imReady = false;
    public GameObject playerAvatar;
    public GameObject playerName;
    public InputField InputField;
    public InputField InputField2;
    public GameObject backButtonMatchPlayers;


    public GameObject loginEmail;
    public GameObject loginPassword;
    public GameObject loginInvalidEmailorPassword;
    public GameObject loginCanvas;
    public InputField otpInputField;


    public GameObject regiterEmail;
    public GameObject registerPassword;
    public GameObject registerNickname;
    public GameObject registerInviteCode;
    public GameObject registerWhatsappNumber;
    public GameObject registerUsername;
    public GameObject registerInvalidInput;
    public GameObject registerCanvas;

    public GameObject resetPasswordEmail;
    public GameObject resetPasswordInformationText;
    public GameObject serverStatusInformationText;
    public GameObject otpSubmitInformationText;

    public bool isInLobby = false;
    public bool isInMaster = false;
    public GameObject hideobject;

    public string coinsBuyUrl, closeUrl;
    public GameObject botNotice;
    private List<RoomInfo> roomList = new List<RoomInfo>();
    void Awake()
    {

        // Set Photon network settings (these should ideally be configured in the PhotonServerSettings asset)
        PhotonNetwork.ConnectUsingSettings(); // Automatically connects using settings from PhotonServerSettings

        PhotonNetwork.NetworkingClient.EventReceived += OnEvent; // Subscribe to event handler

        DontDestroyOnLoad(gameObject); // Keep this object across scenes
        if (!PhotonNetwork.IsConnected)
        {
            // Automatically sync scene changes across networked players
            PhotonNetwork.AutomaticallySyncScene = true;

            // Connect to Photon with the default settings from PhotonServerSettings
            PhotonNetwork.ConnectUsingSettings();
            Debug.Log("Connecting to Photon...");
        }
    }


    void OnDestroy()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= OnEvent; // Unsubscribe to avoid memory leaks
    }

    public void OnUserUnsubscribed(string channel, string user)
    {
        // Handle when a user unsubscribes from a chat channel
        UnityEngine.Debug.Log($"User {user} unsubscribed from channel {channel}");
    }
    public override void OnRoomListUpdate(List<RoomInfo> updatedRoomList)
    {
        roomList = updatedRoomList;
        Debug.Log("Room list updated.");
    }
    public RoomInfo GetRoomByID(string roomID)
    {
        return roomList.Find(room => room.Name == roomID);
    }
    public void OnUserSubscribed(string channel, string user)
    {
        // Handle when a user subscribes to a chat channel
        UnityEngine.Debug.Log($"User {user} subscribed to channel {channel}");
    }

    public void DebugReturn(DebugLevel level, string message)
    {
        // You can log the debug message or leave it empty if you don't need it
        UnityEngine.Debug.Log($"Photon Debug: {level} - {message}");
    }
    public void destroy()
    {
        if (this.gameObject != null)
            DestroyImmediate(this.gameObject);
    }

    // Use this for initialization
    void Start()
    {
        Application.runInBackground = true;

        PhotonNetwork.PhotonServerSettings.AppSettings.FixedRegion = "asia";
        PhotonNetwork.SendRate = 30;
        PhotonNetwork.SerializationRate = 15;
        PhotonNetwork.AutomaticallySyncScene = true;
        GameManager.Instance.playfabManager = this;


        if (!PhotonNetwork.IsConnected)
        {
            // Automatically sync scene changes across networked players
            PhotonNetwork.AutomaticallySyncScene = true;

            // Connect to Photon with the default settings from PhotonServerSettings
            PhotonNetwork.ConnectUsingSettings();
            Debug.Log("Connecting to Photon...");
        }
    }

    void Update()
    {
        // Debug.Log("Total count of active player : " +PhotonNetwork.countOfPlayers);
        if (chatClient != null) { chatClient.Service(); }
    }

    // handle events:
    public void OnEvent(EventData photonEvent)
    {
        byte eventCode = photonEvent.Code;
        object content = photonEvent.CustomData;
        int senderId = photonEvent.Sender; // Sender ID in PUN 2

        if (eventCode == (int)EnumPhoton.BeginPrivateGame)
        {
            StartCoroutine(StartGameSceneWithDelay(2));
        }
        else if (eventCode == (int)EnumPhoton.StartWithBots && senderId != PhotonNetwork.LocalPlayer.ActorNumber)
        {
            LoadBots();
        }
        else if (eventCode == (int)EnumPhoton.StartGame)
        {
            StartCoroutine(StartGameSceneWithDelay(2));
        }
        else if (eventCode == (int)EnumPhoton.ReadyToPlay)
        {
            GameManager.Instance.readyPlayersCount++;
        }
        else if (eventCode == (int)EnumPhoton.AddBot) // Handle AddBot event
        {
            object[] data = (object[])photonEvent.CustomData;
            int botIndex = (int)data[0];

            Debug.Log("Adding bot at index: " + botIndex + " on all clients.");

            StartCoroutine(AddBot(botIndex)); // Call AddBot on every client
        }
    }


    public override void OnEnable()
    {
        base.OnEnable();
        PhotonNetwork.AddCallbackTarget(this); // Register event listener
    }

    public override void OnDisable()
    {
        base.OnDisable();
        PhotonNetwork.RemoveCallbackTarget(this); // Unregister event listener
    }



    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        if (GameManager.Instance.controlAvatars != null && GameManager.Instance.type == MyGameType.Private)
        {
            PhotonNetwork.LeaveRoom();
            GameManager.Instance.controlAvatars.ShowJoinFailed("Room closed");
        }
        else
        {
            if (newMasterClient.NickName == PhotonNetwork.LocalPlayer.NickName)
            {
                WaitForNewPlayer();
            }
        }
    }



    public void StartGame()
    {
        if (PhotonNetwork.CurrentRoom != null)
        {
            PhotonNetwork.CurrentRoom.IsOpen = false;   // Close the room to prevent new players from joining
            PhotonNetwork.CurrentRoom.IsVisible = false; // Hide the room from the room list
        }

        CancelInvoke(nameof(StartGameWithBots));
        Invoke(nameof(startGameScene), 3.0f);
    }

    private IEnumerator waitAndStartGame()
    {

        while (GameManager.Instance.readyPlayers < GameManager.Instance.requiredPlayers - 1 || !imReady /*|| (!GameManager.Instance.roomOwner && !GameManager.Instance.receivedInitPositions)*/)
        {
            yield return 0;
        }
        startGameScene();
        GameManager.Instance.readyPlayers = 0;
        opponentReady = false;
        imReady = false;
    }

    public void startGameScene()

    {
        Debug.Log("Start Game Called");
        if (GameManager.Instance.currentPlayersCount >= GameManager.Instance.requiredPlayers || GameManager.Instance.type == MyGameType.Private)
        {
            Debug.Log("true");

            byte eventCode = (GameManager.Instance.type == MyGameType.Private) ? (byte)EnumPhoton.BeginPrivateGame : (byte)EnumPhoton.StartGame;
            object eventContent = null; // No additional data is being sent

            RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
            SendOptions sendOptions = SendOptions.SendReliable;

            PhotonNetwork.RaiseEvent(eventCode, eventContent, raiseEventOptions, sendOptions);
        }
        else
        {
            if (PhotonNetwork.IsMasterClient)
                WaitForNewPlayer();
        }
    }
    private IEnumerator StartGameSceneWithDelay(int delay)
    {
        int timer = delay;

        while (timer > 0)
        {



            yield return new WaitForSeconds(1); // Wait for 1 second
            timer--; // Decrease the timer
        }
        LoadGameScene();
        // Now the timer has finished, so proceed with loading the scene

    }

    public void LoadGameScene()
    {

        if (GameManager.Instance.isHancricket)
        {
            GameManager.Instance.GameScene = "HandCricket";
        }
        else if (GameManager.Instance.isSankenLadder)
        {
            GameManager.Instance.GameScene = "SnakenLadder";
        }
        else
        {
            GameManager.Instance.GameScene = "LudoGame";
        }
        if (GameManager.Instance.isTournament)
        {
            GameManager.Instance.GameScene = "TournamentMode";
        }


        if (!GameManager.Instance.gameSceneStarted)
        {

            PhotonNetwork.LoadLevel(GameManager.Instance.GameScene);
            GameManager.Instance.gameSceneStarted = true;
        }

    }




    public void WaitForNewPlayer()
    {
        if (PhotonNetwork.IsMasterClient && GameManager.Instance.type != MyGameType.Private)
        {
            CancelInvoke(nameof(StartGameWithBots)); // Using nameof for safety
            Invoke(nameof(StartGameWithBots), UnityEngine.Random.Range(15.0f, 20.0f));
        }
    }

    public void FailedToFindPlayers()
    {
        // if(!(GameManager.Instance.currentPlayersCount > 1)){
        //     GameManager.Instance.dialogFails.SetActive(true);
        // }
        GameManager.Instance.dialogFails.SetActive(true);

        // GameManager.Instance.roomOwner = false;
        // GameManager.Instance.resetAllData();
        // PhotonNetwork.room.open = false;
        // showMenu();
        // GameManager.Instance.controlAvatars.ShowJoinFailed("Players Not Available");
    }

    public void CloseGame()
    {
        PlayerPrefs.SetInt("GamesPlayed", PlayerPrefs.GetInt("GamesPlayed", 1) + 1);

        PhotonNetwork.KeepAliveInBackground = StaticStrings.photonDisconnectTimeoutLong;

        // GameManager.Instance.cueController.removeOnEventCall();
        PhotonNetwork.LeaveRoom();

        GameManager.Instance.playfabManager.roomOwner = false;
        GameManager.Instance.roomOwner = false;
        GameManager.Instance.resetAllData();

        SceneManager.LoadSceneAsync("MenuScene");
    }

    public void StartGameWithBots()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            if (PhotonNetwork.CurrentRoom != null && PhotonNetwork.CurrentRoom.PlayerCount < GameManager.Instance.requiredPlayers)
            {
                // Raising event in PUN 2
                byte eventCode = (byte)EnumPhoton.StartWithBots;
                object eventContent = null;
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                SendOptions sendOptions = SendOptions.SendReliable;

                PhotonNetwork.RaiseEvent(eventCode, eventContent, raiseEventOptions, sendOptions);

                LoadBots();
            }
        }
        else
        {
            Debug.Log("Not Master client");
        }
    }

    public void LoadBots()
    {
        y = 0;
        dexes = new int[] { 100, 100, 100, 100, 100, 100 };
        e = 0;
        dexe = new int[] { 100, 100, 100, 100, 100, 100 };

        Debug.Log("Close room - add bots");

        if (PhotonNetwork.CurrentRoom != null)
        {
            PhotonNetwork.CurrentRoom.IsOpen = false;
            PhotonNetwork.CurrentRoom.IsVisible = false;
        }

        if (PhotonNetwork.IsMasterClient)
        {
            Debug.Log("hellllll=======>" + InitHome.inst.botEnebal);
            if (InitHome.inst.botEnebal == 1)
            {
                Invoke(nameof(AddBots), 3.0f);
            }
            else
            {
                // InitMenuScript.inst.botNotice.SetActive(true);
            }
        }
        else
        {
            // AddBots();
        }
    }

    public void PlayofflineMode()
    {
        // GameManager.Instance.isLocalMultiplayer = true;
        //  GameManager.Instance.isPlayingWithComputer = true;
        GameManager.Instance.FailedtoCreateRoom = true;
        string BotMoves = generateBotMoves();
        extractBotMoves(BotMoves);
        if (GameManager.Instance.type == MyGameType.TwoPlayer)
        {
            GameManager.Instance.requiredPlayers = 2;
        }
        else
            GameManager.Instance.requiredPlayers = 4;

        Debug.Log("Required Player    " + GameManager.Instance.requiredPlayers);
        for (int i = 0; i < GameManager.Instance.requiredPlayers - 1; i++)
        {
            if (GameManager.Instance.opponentsIDs[i] == null)
            {
                // StartCoroutine(AddBot(i));
                GameManager.Instance.opponentsAvatars[i] = avatarSprites[UnityEngine.Random.Range(0, avatarSprites.Length - 1)];
                GameManager.Instance.opponentsIDs[i] = "_BOT" + i;
                if (GameManager.Instance.botsName.Length > 0)
                {
                    int a = UnityEngine.Random.Range(0, GameManager.Instance.botsName.Length);

                    GameManager.Instance.opponentsNames[i] = GameManager.Instance.botsName[a].ToString();
                }
                else
                {
                    GameManager.Instance.botsName = new string[]
        {
            "Speedster", "Turbo", "Nitro", "Velocity", "Racer",
            "Storm", "Blaze", "Shadow", "Thunder", "Lightning"
        };
                    int a = UnityEngine.Random.Range(0, GameManager.Instance.botsName.Length);
                    GameManager.Instance.opponentsNames[i] = GameManager.Instance.botsName[a].ToString();
                }

            }
        }
        //  FindObjectOfType<InitHome>().StartingWindow.SetActive(true);
        StartCoroutine(StartGameSceneWithDelay(2));
    }

    public void AddBots()
    {
        Debug.Log("Add Bots with delay: " + GameManager.Instance.requiredPlayers);

        if (PhotonNetwork.CurrentRoom != null && PhotonNetwork.CurrentRoom.PlayerCount < GameManager.Instance.requiredPlayers)
        {
            if (PhotonNetwork.IsMasterClient)
            {
                byte eventCode = (byte)EnumPhoton.StartWithBots;
                object eventContent = null;
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                SendOptions sendOptions = SendOptions.SendReliable;

                PhotonNetwork.RaiseEvent(eventCode, eventContent, raiseEventOptions, sendOptions);
            }

            // Calculate the number of missing players
            int botsToAdd = GameManager.Instance.requiredPlayers - PhotonNetwork.CurrentRoom.PlayerCount;
            Debug.Log("Total Bots needed: " + botsToAdd);

            int botsAdded = 0;

            // Broadcast the bot addition event to all clients
            for (int i = 0; i < GameManager.Instance.opponentsIDs.Count; i++)
            {
                if (GameManager.Instance.opponentsIDs[i] == null && botsAdded < botsToAdd)
                {
                    Debug.Log("Requesting Bot addition at index: " + i);

                    object[] content = new object[] { i }; // Sending bot index
                    RaiseEventOptions options = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                    PhotonNetwork.RaiseEvent((byte)EnumPhoton.AddBot, content, options, SendOptions.SendReliable);

                    botsAdded++;
                }
            }
        }
    }




    private int[] dexes = { 100, 100, 100, 100, 100, 100 };
    private int[] dexe = { 100, 100, 100, 100, 100, 100 };
    int y = 0;
    int e = 0;

    public IEnumerator AddBot(int i)
    {
        yield return new WaitForSeconds(UnityEngine.Random.Range(0.0f, 0.9f));

        // Ensure unique avatar index
        int MyNameIndex;
        while (true)
        {
            MyNameIndex = UnityEngine.Random.Range(0, avatarSprites.Length);
            if (!dexes.Contains(MyNameIndex))
            {
                dexes[y] = MyNameIndex;
                y++;
                break;
            }
        }
        try
        {
            GameManager.Instance.opponentsAvatars[i] = avatarSprites[MyNameIndex];
            GameManager.Instance.opponentsAvatarsIndex[i] = MyNameIndex;
        }
        catch
        {
            GameManager.Instance.opponentsAvatars[i] = avatarSprites[1];
            GameManager.Instance.opponentsAvatarsIndex[i] = 1;
        }


        // Ensure unique bot ID
        GameManager.Instance.opponentsIDs[i] = "_BOT" + i;
        GameManager.Instance.oppoenetbotIDs[i] = GameManager.Instance.botid[MyNameIndex];
        // Ensure unique bot name

        while (true)
        {
            if (GameManager.Instance.isLeague != true)
            {
                if (!dexe.Contains(MyNameIndex))
                {
                    dexe[e] = MyNameIndex;
                    e++;
                    break;
                }
            }
            else
            {

                if (!dexe.Contains(MyNameIndex))
                {
                    dexe[e] = MyNameIndex;
                    e++;
                    break;
                }

            }
        }

        if (GameManager.Instance.isLeague != true)
        {
            int index = GetFirstFreeSlot();
            GameManager.Instance.opponentsNames[i] = GameManager.Instance.botsName[MyNameIndex].Replace("\"", "");


        }

        else
        {
            GameManager.Instance.opponentsNames[i] = GameManager.Instance.leaguebotsName[MyNameIndex];
        }

        if (i == 0)
        {
            GameManager.Instance.bot1id = MyNameIndex;
            GameManager.Instance.Name1 = GameManager.Instance.opponentsNames[i];
        }
        else if (i == 1)
        {
            GameManager.Instance.bot2id = MyNameIndex;
            GameManager.Instance.Name2 = GameManager.Instance.opponentsNames[i];
        }
        else if (i == 2)
        {
            GameManager.Instance.bot3id = MyNameIndex;
            GameManager.Instance.Name3 = GameManager.Instance.opponentsNames[i];
        }

        Debug.Log("Name: " + GameManager.Instance.opponentsNames[i]);
        GameManager.Instance.controlAvatars.PlayerJoined(i, "_BOT" + i);
    }












    private IEnumerator LoadSceneMenu()
    {
        yield return new WaitForSeconds(0.1f);

        if (PhotonNetwork.IsConnected && PhotonNetwork.InLobby)
        {
            Debug.Log("Total count of active players: " + PhotonNetwork.CountOfPlayers);
            SceneManager.LoadSceneAsync("MenuScene");
        }
        else
        {
            StartCoroutine(LoadSceneMenu()); // Retry if not in lobby
        }
    }

    public void RegisterNewAccountWithID()
    {
        if (regiterEmail.GetComponent<Text>().text == "" || registerUsername.GetComponent<Text>().text == "" || InputField2.text == "" || registerNickname.GetComponent<Text>().text == "")
        {
            hideobject.gameObject.SetActive(true);
        }
        else
        {
            string email = regiterEmail.GetComponent<Text>().text;
            string password = InputField2.text;
            string nickname = registerNickname.GetComponent<Text>().text;
            string invite = registerInviteCode.GetComponent<Text>().text;
            string username = registerUsername.GetComponent<Text>().text;
            string whatsappNumber = registerWhatsappNumber.GetComponent<Text>().text;
            Debug.Log("Email is : " + email + " Password is : " + password + " Username is : " + username);
            System.Collections.Hashtable postHeader = new System.Collections.Hashtable();
            registerInvalidInput.SetActive(false);

            if (Regex.IsMatch(email, @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$") && nickname.Length > 0 && username.Length >= 10)
            {




            }
            else
            {
                registerInvalidInput.SetActive(true);
                registerInvalidInput.GetComponent<Text>().text = "Invalid input specified";
            }
        }

    }
    string results, status, coin;

    IEnumerator createInitUser(WWW www)
    {
        yield return www;
        Debug.Log(www.text);
        // check for errors
        if (www.error == null)
        {
            string msg = www.text;
            msg = msg.Replace("{", "");
            msg = msg.Replace("}", "");
            msg = msg.Replace("[", "");
            msg = msg.Replace("]", "");
            msg = msg.Replace(@"""", string.Empty);
            results = GetDataValue(msg, "value:");
            status = GetDataValue(msg, "message:");
            coin = GetDataValue(msg, "coin:");
            Debug.Log("AA" + coin);
            Debug.Log("bb" + results);
            GameManager.Instance.coinsCount = int.Parse(coin);

            Debug.Log("WWW Result!: " + www.text);// contains all the data sent from the server
        }
        else
        {
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
        }
    }
    string GetDataValue(string data, string index)
    {
        string value = data.Substring(data.IndexOf(index) + index.Length);
        if (value.Contains(","))
            value = value.Remove(value.IndexOf(","));

        return value;
    }
    IEnumerator updateUser(WWW www)
    {
        yield return www;

        // check for errors
        if (www.error == null)
        {
            Debug.Log("WWW Result!: " + www.text);// contains all the data sent from the server
        }
        else
        {
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
        }
    }
    IEnumerator updateUserCoins(WWW www)
    {
        yield return www;

        // check for errors
        if (www.error == null)
        {
            Debug.Log("WWW Result!: " + www.text);// contains all the data sent from the server
        }
        else
        {
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
        }
    }


    IEnumerator WaitForRequest(WWW data)
    {
        yield return data; // Wait until the download is done
        Debug.Log(data.error);
        if (data.error != null)
        {
            Debug.Log("Working perfect" + data.text);
            //  MainUI.ShowDebug("There was an error sending request: " + data.error);
        }
        else
        {
            Debug.Log("Not Working" + data.text);
            //  MainUI.ShowDebug("WWW Request: " + data.text);
        }
    }



    public void QuitApp()
    {
        Application.Quit(); ;
    }








    public void OnConnected()
    {
        Debug.Log("Photon Chat connected!!!");
        chatClient.Subscribe(new string[] { "invitationsChannel" });
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        GameManager.Instance.opponentDisconnected = true;
        GameManager.Instance.invitationID = "";

        if (GameManager.Instance.controlAvatars != null)
        {
            Debug.Log("PLAYER DISCONNECTED " + otherPlayer.NickName);
            if (PhotonNetwork.CurrentRoom.PlayerCount > 1)
            {
                GameManager.Instance.controlAvatars.startButtonPrivate.GetComponent<Button>().interactable = true;
            }
            else
            {
                GameManager.Instance.controlAvatars.startButtonPrivate.GetComponent<Button>().interactable = false;
            }

            int index = GameManager.Instance.opponentsIDs.IndexOf(otherPlayer.NickName);
            GameManager.Instance.controlAvatars.PlayerDisconnected();
        }
    }

    public void showMenu()
    {
        menuCanvas.gameObject.SetActive(true);

        playerName.GetComponent<Text>().text = GameManager.Instance.nameMy;

        if (GameManager.Instance.avatarMy != null)
            playerAvatar.GetComponent<Image>().sprite = GameManager.Instance.avatarMy;

        splashCanvas.SetActive(false);
    }

    public void OnSubscribed(string[] channels, bool[] results)
    {
        Debug.Log("Subscribed to CHAT - set online status!");
        chatClient.SetOnlineStatus(ChatUserStatus.Online);
    }


    public void challengeFriend(string id, string message)
    {
        //if (GameManager.Instance.invitationID.Length == 0 || !GameManager.Instance.invitationID.Equals(id))
        //{
        chatClient.SendPrivateMessage(id, "INVITE_TO_PLAY_PRIVATE;" + /*id + this.PlayFabId + ";" +*/ GameManager.Instance.nameMy + ";" + message);
        GameManager.Instance.invitationID = id;
        Debug.Log("Send invitation to: " + id);
        // }
    }

    string roomname;


    public void join()
    {
        PhotonNetwork.JoinRoom(roomname);
    }



    public void OnChatStateChange(ChatState state)
    {

    }




    public void DisconnecteFromPhoton()
    {
        PhotonNetwork.Disconnect();
    }

    public void switchUser()
    {
        GameManager.Instance.playfabManager.destroy();

        GameManager.Instance.connectionLost.destroy();
        //GameManager.Instance.adsScript.destroy();
        GameManager.Instance.avatarMy = null;
        GameManager.Instance.logged = false;
        GameManager.Instance.resetAllData();
        PlayerPrefs.DeleteAll();
        SceneManager.LoadSceneAsync("LoginSplash");
    }

    public void OnDisconnected()
    {
        Debug.Log("Chat disconnected - Reconnect");

    }



    public void OnGetMessages(string channelName, string[] senders, object[] messages)
    {

    }

    public void OnUnsubscribed(string[] channels)
    {

    }






    public override void OnConnectedToMaster()
    {
        isInMaster = true;

        // Set Player Nickname
        PhotonNetwork.NickName = PlayerPrefs.GetString("N", "Guest123") + "|" + PlayerPrefs.GetString("PID");

        // Debug connection state
        Debug.Log($"Photon Connected. Current State: {PhotonNetwork.NetworkClientState}");

        if (PhotonNetwork.IsConnectedAndReady)
        {
            PhotonNetwork.JoinLobby();
            Debug.Log("Joining Lobby...");
        }
        else
        {
            Debug.LogError("Photon is not ready yet. Waiting before joining the lobby.");
        }
    }


    public override void OnJoinedLobby()
    {

        isInLobby = true;
    }
    public void JoinRoomAndStartGame()
    {
        Debug.Log("Join Room and Start Game Called");

        string gamename = GameManager.Instance.isSankenLadder ? "Snake" :
                          GameManager.Instance.classicMode ? "ClassicMode" : "TimerMode";

        string matchKey = GameManager.Instance.mode.ToString() +
                          GameManager.Instance.type.ToString() +
                          GameManager.Instance.payoutCoins.ToString() +
                          gamename;

        int diceValue = GameManager.Instance.selectedDiceCount;

        ExitGames.Client.Photon.Hashtable expectedProps = new ExitGames.Client.Photon.Hashtable()
    {
        { "m", matchKey },
        { "dice", diceValue } // ✅ FIX
    };

        Debug.Log($"JOIN REQUEST => m:{matchKey}, dice:{diceValue}");

        StartCoroutine(TryToJoinRandomRoom(expectedProps));
    }

    public IEnumerator TryToJoinRandomRoom(ExitGames.Client.Photon.Hashtable expectedProps)
    {
        while (true)
        {
            if (!isInLobby)
            {
                Debug.Log("Not in Lobby, Joining Lobby...");
                PhotonNetwork.JoinLobby();
            }
            else if (!isInMaster)
            {
                if (PhotonNetwork.Server == ServerConnection.GameServer)
                {
                    Debug.Log("On GameServer. Reconnecting...");
                    StartCoroutine(HandleReconnect());
                }
            }
            else
            {
                Debug.Log("Joining Random Room...");
                PhotonNetwork.JoinRandomRoom(expectedProps, 0);
                yield break;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("JoinRandomRoom Failed: " + message);

        string gamename = GameManager.Instance.isSankenLadder ? "Snake" :
                          GameManager.Instance.classicMode ? "ClassicMode" : "TimerMode";

        int maxPlayers = GameManager.Instance.type == MyGameType.TwoPlayer ? 2 : 4;
        GameManager.Instance.requiredPlayers = maxPlayers;

        string matchKey = GameManager.Instance.mode.ToString() +
                          GameManager.Instance.type.ToString() +
                          GameManager.Instance.payoutCoins.ToString() +
                          gamename;

        int diceValue = GameManager.Instance.selectedDiceCount;

        Debug.Log($"CREATE FLOW => m:{matchKey}, dice:{diceValue}");

        ExitGames.Client.Photon.Hashtable props = new ExitGames.Client.Photon.Hashtable()
    {
        { "m", matchKey },
        { "dice", diceValue }
    };

        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = (byte)maxPlayers,
            PlayerTtl = 120000,
            EmptyRoomTtl = 120000,
            CleanupCacheOnLeave = false,

            IsVisible = true,
            IsOpen = true,

            CustomRoomProperties = props,
            CustomRoomPropertiesForLobby = new string[] { "m", "dice" }
        };

        // ✅ IMPORTANT FIX: retry join before creating
        StartCoroutine(TryToCreateGameAfterFailedToJoinRandom(roomOptions, props));
    }

    public string generateBotMoves()
    {

        GameManager.Instance.isPlayingWithComputer = true;

        // Generate BOT moves
        string BotMoves = "";
        int BotCount = 100;
        int count = 0;
        int step = 0;
        // Generate dice values
        for (int i = 0; i < BotCount; i++)
        {
            if (i == 3 || i == 6 || i == 14 || i == 21 || i == 25 || i == 26 || i == 30 || i == 36 || i == 37 || i == 40 || i == 44 || i == 45 || i == 49 || i == 55 || i == 56)
            {
                step = 6;
            }
            else
            {
                step = UnityEngine.Random.Range(1, 7);
                if (step == 6)
                {
                    if (count == 2)
                    {
                        step = UnityEngine.Random.Range(1, 6);
                        count = 0;
                    }
                    count++;
                }
                else
                {
                    count = 0;
                }
            }
            BotMoves += (step).ToString();
            if (i < BotCount - 1)
            {
                BotMoves += ",";
            }
        }

        BotMoves += ";";

        // Generate delays
        float minValue = GameManager.Instance.playerTime / 10;
        if (minValue < 1.5f) minValue = 1.5f;
        for (int i = 0; i < BotCount; i++)
        {
            BotMoves += (UnityEngine.Random.Range(minValue, GameManager.Instance.playerTime / 8)).ToString();
            if (i < BotCount - 1)
            {
                BotMoves += ",";
            }
        }
        Debug.Log("BotMoves   " + BotMoves);
        return BotMoves;
    }

    public void extractBotMoves(string data)
    {
        GameManager.Instance.botDiceValues = new List<int>();
        GameManager.Instance.botDelays = new List<float>();
        string[] d1 = data.Split(';');


        string[] diceValues = d1[0].Split(',');
        for (int i = 0; i < diceValues.Length; i++)
        {
            GameManager.Instance.botDiceValues.Add(int.Parse(diceValues[i]));
        }

        string[] delays = d1[1].Split(',');
        for (int i = 0; i < delays.Length; i++)
        {
            GameManager.Instance.botDelays.Add(float.Parse(delays[i]));
        }
    }

    public void OnLeftLobby()
    {
        //  isInLobby = false;
        //  isInMaster = false;
    }

    public IEnumerator TryToCreateGameAfterFailedToJoinRandom(RoomOptions roomOptions, ExitGames.Client.Photon.Hashtable expectedProps)
    {
        // ✅ STEP 1: Wait (room visibility delay fix)
        yield return new WaitForSeconds(1f);

        // ✅ STEP 2: Retry join first
        Debug.Log("Retrying JoinRandomRoom before creating room...");
        PhotonNetwork.JoinRandomRoom(expectedProps, 0);

        // Wait for result
        yield return new WaitForSeconds(1.5f);

        // ✅ STEP 3: If joined → STOP
        if (PhotonNetwork.InRoom)
        {
            Debug.Log("Joined existing room. No need to create.");
            yield break;
        }

        // ✅ STEP 4: Otherwise create room (your original logic)
        while (true)
        {
            if (isInLobby && isInMaster)
            {
                string roomName = "";

                for (int i = 0; i < 4; i++)
                {
                    roomName += UnityEngine.Random.Range(0, 10);
                }

                if (GameManager.Instance.isHancricket)
                    roomName = "CRIC" + roomName;
                else if (GameManager.Instance.isSankenLadder)
                    roomName = "SNAKE" + roomName;
                else
                    roomName = "LUDO" + roomName;

                Debug.Log("Creating Room: " + roomName);

                PhotonNetwork.CreateRoom(roomName, roomOptions, TypedLobby.Default);
                break;
            }

            yield return new WaitForSeconds(0.05f);
        }
    }


    private IEnumerator HandleReconnect()
    {
        Debug.Log("Disconnecting...");
        PhotonNetwork.Disconnect();
        yield return new WaitUntil(() => !PhotonNetwork.IsConnected);

        Debug.Log("Reconnecting...");
        PhotonNetwork.ConnectUsingSettings();
        yield return new WaitUntil(() => PhotonNetwork.IsConnectedAndReady);

        Debug.Log("Reconnected. Trying to join random room again...");
        StartCoroutine(TryToJoinRandomRoom(new ExitGames.Client.Photon.Hashtable()));
    }
    public override void OnJoinedRoom()
    {
        Debug.Log("OnJoinedRoom");

        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey("pc"))
        {
            GameManager.Instance.payoutCoins = int.Parse(PhotonNetwork.CurrentRoom.CustomProperties["pc"].ToString());
        }

        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey("firstPrize"))
        {
            GameManager.Instance.firstplaceprize = int.Parse(PhotonNetwork.CurrentRoom.CustomProperties["firstPrize"].ToString());
        }

        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey("secondPrize"))
        {
            GameManager.Instance.secondplaceprize = int.Parse(PhotonNetwork.CurrentRoom.CustomProperties["secondPrize"].ToString());
        }

        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey("bt"))
        {
            extractBotMoves(PhotonNetwork.CurrentRoom.CustomProperties["bt"].ToString());
        }

        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey("fp"))
        {
            GameManager.Instance.firstPlayerInGame = int.Parse(PhotonNetwork.CurrentRoom.CustomProperties["fp"].ToString());
        }
        else
        {
            GameManager.Instance.firstPlayerInGame = 0;
        }

        GameManager.Instance.avatarOpponent = null;
        Debug.Log("Players in room " + PhotonNetwork.CurrentRoom.PlayerCount);

        GameManager.Instance.currentPlayersCount = 1;
        // GameManager.Instance.controlAvatars.setCancelButton();

        if (PhotonNetwork.CurrentRoom.PlayerCount == 1)
        {
            GameManager.Instance.roomOwner = true;
            WaitForNewPlayer();
        }
        else if (PhotonNetwork.CurrentRoom.PlayerCount >= GameManager.Instance.requiredPlayers)
        {
            PhotonNetwork.CurrentRoom.IsOpen = false;
            PhotonNetwork.CurrentRoom.IsVisible = false;
        }

        if (!GameManager.Instance.roomOwner)
        {
            GameManager.Instance.backButtonMatchPlayers.SetActive(false);

            foreach (Player player in PhotonNetwork.PlayerListOthers)
            {
                int index = GetFirstFreeSlot();
                string otherID = player.NickName;
                string[] splitData = otherID.Split('|');
                if (splitData.Length > 1)
                {
                    string name = splitData[0];
                    string otherId = splitData[1];
                    getOpponentData(name, otherId, index);
                }
            }
        }
    }

    int mytupe;

    public void CreatePrivateRoom()
    {
        GameManager.Instance.JoinedByID = false;
        RoomOptions roomOptions = new RoomOptions();
        if (GameManager.Instance.Subtype == MyGameSubType.PrivateTwoPlayer)
        {
            roomOptions.MaxPlayers = 2;
            mytupe = 2;
        }

        if (GameManager.Instance.Subtype == MyGameSubType.PrivateFourPlayer)
        {
            roomOptions.MaxPlayers = 4;
            mytupe = 4;
        }



        string roomName = "";
        for (int i = 0; i < 8; i++)
        {
            roomName = roomName + UnityEngine.Random.Range(0, 10);
        }

        roomOptions.CustomRoomPropertiesForLobby = new String[] { "pc", "prize", "type" };
        roomOptions.CustomRoomProperties = new ExitGames.Client.Photon.Hashtable() {
            { "pc", GameManager.Instance.payoutCoins},
            { "prize", GameManager.Instance.firstplaceprize},
            { "type", mytupe}
         };
        GameManager.Instance.requiredPlayers = mytupe;
        Debug.Log("Private room name: " + roomName);
        PhotonNetwork.CreateRoom(roomName, roomOptions, TypedLobby.Default);
    }

    public string myroomid;

    public override void OnCreatedRoom()
    {
        Debug.Log("OnCreatedRoom");

        roomOwner = true;
        GameManager.Instance.roomOwner = true;
        GameManager.Instance.currentPlayersCount = 1;
        GameManager.Instance.controlAvatars.UpdateRoomID(PhotonNetwork.CurrentRoom.Name);
    }

    public override void OnLeftRoom()
    {
        Debug.Log("OnLeftRoom called");

        roomOwner = false;
        GameManager.Instance.roomOwner = false;
        GameManager.Instance.resetAllData();

    }

    public int GetFirstFreeSlot()
    {
        int index = 0;
        for (int i = 0; i < GameManager.Instance.opponentsIDs.Count; i++)
        {
            if (GameManager.Instance.opponentsIDs[i] == null)
            {
                index = i;
                break;
            }
        }
        return index;
    }



    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.Log("Failed to create room: " + message);
        CreatePrivateRoom();
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.Log("Failed to join room: " + message);

        if (GameManager.Instance.type == MyGameType.Private)
        {
            if (GameManager.Instance.controlAvatars != null)
            {
                GameManager.Instance.controlAvatars.ShowJoinFailed(message);
            }
        }
        else
        {
            GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
            GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().setBackButton(true);

            JoinRoomAndStartGame();
        }
    }


    private void GetPlayerDataRequest(string playerID)
    {

    }


    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        CancelInvoke("StartGameWithBots");


        Debug.Log("New Player: " + newPlayer.NickName);
        Debug.Log(PhotonNetwork.CurrentRoom.PlayerCount);

        if (PhotonNetwork.CurrentRoom.PlayerCount >= GameManager.Instance.requiredPlayers)
        {
            PhotonNetwork.CurrentRoom.IsOpen = false;
            PhotonNetwork.CurrentRoom.IsVisible = false;
        }

        if (PhotonNetwork.CurrentRoom.PlayerCount > 1)
        {
            GameManager.Instance.controlAvatars.startButtonPrivate.GetComponent<Button>().interactable = true;
        }
        else
        {
            GameManager.Instance.controlAvatars.startButtonPrivate.GetComponent<Button>().interactable = true;
        }

        int index = GetFirstFreeSlot();

        getOpponentData(newPlayer.NickName.Split('|')[0], newPlayer.NickName.Split('|')[1], index);
        // StartCoroutine(StartGameSceneWithDelay(2));

        SetupPlayerMapping();
    }

    public Dictionary<int, int> actorToUIIndex = new Dictionary<int, int>();

    public void SetupPlayerMapping()
    {
        actorToUIIndex.Clear();

        Player[] players = PhotonNetwork.PlayerList;

        int myActorNumber = PhotonNetwork.LocalPlayer.ActorNumber;

        int myIndex = Array.FindIndex(players, p => p.ActorNumber == myActorNumber);

        if (myIndex == -1)
        {
            Debug.LogError("Local player not found!");
            return;
        }

        int playerCount = players.Length;

        for (int i = 0; i < playerCount; i++)
        {
            int relativeIndex = (i - myIndex + playerCount) % playerCount;

            int uiIndex = relativeIndex;

            // ✅ 2 Player Diagonal Fix
            if (playerCount == 2)
            {
                uiIndex = (relativeIndex == 0) ? 0 : 2;
            }

            actorToUIIndex[players[i].ActorNumber] = uiIndex;
        }
    }

    private void getOpponentData(string playername, string id, int index)
    {
        if (GameManager.Instance.Name1.Length < 2)
        {
            GameManager.Instance.Name1 = playername;
        }

        if (GameManager.Instance.Name2.Length < 2)
        {
            GameManager.Instance.Name2 = playername;
        }
        if (GameManager.Instance.Name3.Length < 2)
        {
            GameManager.Instance.Name3 = playername;
        }
        GameManager.Instance.opponentsNames[index] = playername;

        GameManager.Instance.opponentsIDs[index] = id;

        string picurl = StaticStrings.baseURL + "storage/Profile/pp" + id + ".jpg";

        StartCoroutine(GetProPic(index, id));

    }
    public IEnumerator GetProPic(int index, string id)
    {

        WWWForm form = new WWWForm();
        string url = StaticStrings.baseURL + "api/player/details";
        form.AddField("playerid", id);

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            //   Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);


                if (jsonNode["message"] == "All Details Fetched Successfully")
                {
                    string photo = jsonNode["playerdata"]["photo"].Value;
                    StartCoroutine(loadImageOpponent(photo, index, id));
                    // Ensure the arrays in GameManager are properly initialized

                }
            }

        }
    }
    public void LoadGameWithDelay()
    {
        // FindObjectOfType<InitHome>().StartingWindow.SetActive(true);
        StartCoroutine(StartGameSceneWithDelay(1));
    }
    IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }

    public IEnumerator loadImageOpponent(string url, int index, string id)
    {
        Debug.Log(url);
        using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(url))
        {
            yield return www.SendWebRequest();

            if (www.isHttpError || www.isNetworkError || www.isNetworkError)
            {
                Debug.Log(www.error.ToString());
                int rand = UnityEngine.Random.Range(1, 28); // Gener
                string pic = StaticStrings.baseURL + "Avatar/" + rand + ".png";
                StartCoroutine(loadImageOpponent(pic, index, id));
            }
            else
            {
                Texture2D tex = ((DownloadHandlerTexture)www.downloadHandler).texture;
                Sprite Pic = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);

                GameManager.Instance.opponentsAvatars[index] = Pic;
                GameManager.Instance.controlAvatars.PlayerJoined(index, id);
            }
        }
    }
}
