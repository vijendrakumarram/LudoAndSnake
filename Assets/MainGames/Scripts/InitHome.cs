using AssemblyCSharp;
using SimpleJSON;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Android;
using System;
using static System.Net.WebRequestMethods;
using TMPro;
using Photon.Pun;


public class InitHome : MonoBehaviour

{
    public GameObject HistoryDetailsWindow;
    public Text detailstext, NoticeText;
    public Text Homebtn;
    public Toggle Home;
    public Image PlayerMatchAvtar, ProfileMenuImg;
    public Text online1, online2, online3;
    public GameObject LoadingScreen, HandCricketWindow, LudoWindoww;
    public GameObject botTimer, botNotice;
    public GameObject CopiedBtn;
    public GameObject managerdialog;
    public Text Coins, Name, WalletBalance, DepositBalance, BonusBalance, WinBalance, ReferrelBalance, topbarbalance, LudoListbalance, handcricketListBalance;
    public TMP_Text ReferrelCode;
    public string Profilepic;
    public string[] DataArray = new string[7];
    private int referralicome;
    ShareController shareController;
    public GameObject referrallistitemprefab;
    public Transform referraltlistitemHolder;
    private GameObject ritem;

    public Text StartingTimer;
    public int botEnebal;
    public GameObject StartingWindow, NointernetWindow;
    public static InitHome inst;
    // Start is called before the first frame update
    private void Start()
    {
        inst = this;
        StartCoroutine(HandlePhotonConnection());

        //ChangeHomeTextColor("#FFEF00");
        //  Home.isOn = true;
        GameManager.Instance.dialog = managerdialog;
        Application.runInBackground = true;
        PlayerMatchAvtar.sprite = GameManager.Instance.avatarMy;
        ProfileMenuImg.sprite = GameManager.Instance.avatarMy;
        LoadingScreen.SetActive(true);
        shareController = GetComponent<ShareController>();
        StartCoroutine(Details());
    }

    private IEnumerator HandlePhotonConnection()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            yield return new WaitUntil(() => !PhotonNetwork.InRoom);
        }

        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect();
            yield return new WaitUntil(() => !PhotonNetwork.IsConnected);
        }

        if (!PhotonNetwork.IsConnected)
        {
            // Automatically sync scene changes across networked players
            PhotonNetwork.AutomaticallySyncScene = true;

            // Connect to Photon with the default settings from PhotonServerSettings
            PhotonNetwork.ConnectUsingSettings();
            Debug.Log("Connecting to Photon...");
        }
    }

    private void Awake()
    {
        GameManager.Instance.isoppoennetBot = false;
        StartCoroutine(Details());

    }
    public void getDetails()
    {
        StartCoroutine(Details());
    }
    public void ReferHistory()
    {
        StartCoroutine(GetReferral());
    }
    public void ChangeHomeTextColor(string color_code)
    {
        Color customColor;
        ColorUtility.TryParseHtmlString(color_code, out customColor); // Orange color
                                                                      // Homebtn.color = customColor;
    }

    public void ClearRoomData()
    {

        //   PhotonNetwork.LeaveRoom();
        //  PhotonNetwork.LeaveLobby();



    }

    // Update is called once per frame
    void Update()
    {
        CheckInternetConnection();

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
            //  Debug.Log("Connected via carrier data network.");
            NointernetWindow.SetActive(false);
        }
        else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
        {
            //  Debug.Log("Connected via WiFi or LAN.");
            NointernetWindow.SetActive(false);
        }
    }
    public IEnumerator LoadPro_pic(string url)
    {
        Debug.Log("Load pro pic called");
        using (UnityWebRequest handshake = UnityWebRequestTexture.GetTexture(url))
        {
            yield return handshake.SendWebRequest();

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {

                Texture2D tex = DownloadHandlerTexture.GetContent(handshake);
                Sprite Pic = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);

                GameManager.Instance.avatarMy = Pic;
                PlayerMatchAvtar.sprite = Pic;
                ProfileMenuImg.sprite = Pic;
            }
        }
    }
    public void OpenHandCricket()
    {
        LudoWindoww.SetActive(false);

        StartCoroutine(StartHandGameWithDelay(0));

    }
    private IEnumerator StartHandGameWithDelay(int delay)
    {
        int timer = delay;

        while (timer > 0)
        {
            StartingTimer.text = timer.ToString(); // Update the UI with the timer
            yield return new WaitForSeconds(1); // Wait for 1 second
            timer--; // Decrease the timer
        }

        // Now the timer has finished, so proceed with loading the scene
        HandCricketWindow.SetActive(true);
        //  StartingWindow.SetActive(false);
    }
    private IEnumerator StartLudoGameWithDelay(int delay)
    {
        int timer = delay;

        while (timer > 0)
        {
            StartingTimer.text = timer.ToString(); // Update the UI with the timer
            yield return new WaitForSeconds(1); // Wait for 1 second
            timer--; // Decrease the timer
        }

        // Now the timer has finished, so proceed with loading the scene
        LudoWindoww.SetActive(true);
        StartingWindow.SetActive(false);
    }
    public void OpenLudo()
    {
        HandCricketWindow.SetActive(false);

        StartCoroutine(StartLudoGameWithDelay(0));
    }
    public IEnumerator Details()
    {
        online1.text = UnityEngine.Random.Range(5000, 15000).ToString("N0") + " Playing";
        Debug.Log("Playerid: " + PlayerPrefs.GetString("PID", ""));

        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        string url = StaticStrings.baseURL + "api/player/details";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);
            LoadingScreen.SetActive(false); // Hide loading screen immediately after receiving response

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error);
                NointernetWindow.SetActive(true);
                yield break; // Stop execution
            }

            NointernetWindow.SetActive(false);
            JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
            Debug.Log("Response: " + handshake.downloadHandler.text);

            ProcessPlayerData(jsonNode);
            float nextUpdateTime = Mathf.Max(1f, handshake.downloadHandler.text.Length / 500f);
            yield return new WaitForSeconds(nextUpdateTime);
        }

        // Reduce unnecessary delay
        yield return new WaitForSeconds(5f);
        StartCoroutine(Details());
    }

    void ProcessPlayerData(JSONNode jsonNode)
    {
        if (jsonNode["message"] != "All Details Fetched Successfully")
            return;

        // Ensure "playerdata" is an array and has at least one element
        if (!jsonNode["playerdata"].IsArray || jsonNode["playerdata"].Count == 0)
        {
            Debug.LogError("Player data is missing or empty.");
            return;
        }

        // Access the first player in the array
        JSONNode playerData = jsonNode["playerdata"][0];

        string playerName = playerData["username"].Value;
        string playerEmail = playerData["useremail"].Value;
        string playerPhone = playerData["userphone"].Value;
        string kycStatus = playerData["kyc_status"].Value;
        string playerPhoto = playerData["photo"].Value;

        GameManager.Instance.nameMy = playerName;
        Debug.Log("Game Played Amount: " + playerName);

        int gamePlayedAmount = playerData["game_played_amount"].AsInt;
        int gameWinAmount = playerData["game_win_amount"].AsInt;
        int userWinPer = (gamePlayedAmount > 0) ? (gameWinAmount * 100) / gamePlayedAmount : 0;

        GameManager.Instance.playerwinper = userWinPer;
        int totalCoins = playerData["playcoin"].AsInt;
        int referCode = playerData["refer_code"].AsInt;

        ReferrelCode.text = referCode.ToString();

        // Ensure "gameconfig" exists
        if (!jsonNode["gameconfig"].IsNull)
        {
            int signupBonus = jsonNode["gameconfig"]["signup_bonus"].AsInt;
            int gameTimer = jsonNode["gameconfig"]["game_time"].AsInt;
            string gameName = jsonNode["gameconfig"]["website_name"];
            int minWithdraw = jsonNode["gameconfig"]["min_withdraw"].IsNull ? 50 : jsonNode["gameconfig"]["min_withdraw"].AsInt;
            int commission = jsonNode["gameconfig"]["comission"].IsNull ? 50 : jsonNode["gameconfig"]["bot_win_per"].AsInt;
            NoticeText.text = jsonNode["gameconfig"]["notification"].Value;
            GameManager.Instance.botwinper = commission;

            PlayerPrefs.SetInt("SignupBonus", signupBonus);
            PlayerPrefs.SetInt("GameTimer", gameTimer);
            PlayerPrefs.SetString("GameName", gameName);
            PlayerPrefs.SetInt("MW", minWithdraw);
            PlayerPrefs.SetFloat("Comm", commission);
        }
        else
        {
            Debug.LogError("Game config is missing.");
        }

        // Handling referral coin
        string referralCoin = playerData["refrelCoin"].IsNull ? "0" : playerData["refrelCoin"].Value;
        PlayerPrefs.SetString("refrelCoin", referralCoin);

        // Balances
        WalletBalance.text = totalCoins.ToString();
        topbarbalance.text = totalCoins.ToString();
        Debug.Log("Balance Updated");

        int deposit = totalCoins - playerData["wincoin"].AsInt - int.Parse(referralCoin);
        DepositBalance.text = deposit.ToString();
        BonusBalance.text = referralCoin;
        WinBalance.text = playerData["wincoin"].Value;

        // Saving Player Data in PlayerPrefs
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.SetString("PlayerEmail", playerEmail);
        PlayerPrefs.SetString("PlayerPhone", playerPhone);
        PlayerPrefs.SetString("KYC", kycStatus);
        PlayerPrefs.SetString("Coins", totalCoins.ToString());
        PlayerPrefs.SetInt("ReferCode", referCode);

        // Setting game-related values
        GameManager.Instance.playertotalplayedamount = gamePlayedAmount;
        GameManager.Instance.playertotalwinamount = gameWinAmount;
        GameManager.Instance.TotalCoins = totalCoins;

        // Bank details
        if (!playerData["accountHolder"].IsNull && playerData["accountHolder"].Value != "null")
        {
            GameManager.Instance.holdername = playerData["accountHolder"].Value;
            GameManager.Instance.ac_no = playerData["accountNumber"].Value;
            GameManager.Instance.ifsc = playerData["ifsc"].Value;
            GameManager.Instance.bankname = playerData["bankname"].Value;

            PlayerPrefs.SetString("HN", GameManager.Instance.holdername);
            PlayerPrefs.SetString("AN", GameManager.Instance.ac_no);
            PlayerPrefs.SetString("IFSC", GameManager.Instance.ifsc);
            PlayerPrefs.SetString("Bank", "YES");
        }
        else
        {
            PlayerPrefs.SetString("Bank", "NO");
        }

        // Load Player Profile Image
        if (!string.IsNullOrEmpty(playerPhoto) && playerPhoto != "null")
        {
            Debug.Log("Loading Profile Image: " + playerPhoto);
            PlayerPrefs.SetString("pic_name", playerPhoto);
            PlayerPrefs.SetString("pic_url", playerPhoto);
            FindObjectOfType<EditProfileController>().LoadImageProfile();
        }

        // Game Stats
        PlayerPrefs.SetInt("GamePlayed", playerData["GamePlayed"].AsInt);
        int totalWin = playerData["twoPlayWin"].AsInt + playerData["FourPlayWin"].AsInt;
        PlayerPrefs.SetInt("total_win", totalWin);

        // Bot enable check
        if (!jsonNode["gameconfig"]["bot_status"].IsNull)
        {
            botEnebal = jsonNode["gameconfig"]["bot_status"].AsInt;
        }

        Debug.Log($"Game Played: {playerData["GamePlayed"].Value}");
        Debug.Log($"Total Win: {totalWin}");

        StartCoroutine(GetReferral());
        StartCoroutine(GetBots());
        StartCoroutine(UpdateIP());
    }



    public void Logout()
    {
        PlayerPrefs.SetString("PID", "");
        SceneManager.LoadScene("Authentication");
    }
    public void CopyToClipboard(string text)
    {
        // Create a temporary text editor
        TextEditor te = new TextEditor();
        te.text = text;
        te.OnFocus();
        te.Copy();

        Debug.Log("Text copied to clipboard: " + text);
    }
    public void CopyReferrelCode()
    {
        CopyToClipboard(ReferrelCode.text);

        CopiedBtn.gameObject.SetActive(true);
        Invoke("DisableCopied", 2);

    }
    public void DisableCopied()
    {
        CopiedBtn.gameObject.SetActive(false);
    }
    public void ShareReferrelCode()
    {
        string textToShare = "Hey! Want to make money online? Join me on Khelmasters Ludo . It’s a secure and amazing app. Trust me, it’s incredible. Use my referral code " + ReferrelCode.text + ", and Get Bonus \r\nDownload the app now: " + "https://ludo.metaaidevelopment.com/";
        ShareText(textToShare);
    }
    public IEnumerator GetReferral()
    {
        Debug.Log("Refer History Called");
        MyExtension.ClearChildren(referraltlistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        string url = StaticStrings.baseURL + "api/player/referhistory";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);






                for (int i = 0; i < jsonNode["referraldata"].Count; i++)
                {
                    //  Debug.Log("-->" + jsonNode["referraldata"][i]["username"]);
                    ritem = Instantiate(referrallistitemprefab, referraltlistitemHolder);
                    GameObject currentRankItem = ritem;

                    ritem.transform.GetChild(1).GetComponent<Text>().text = jsonNode["referraldata"][i]["date"];
                    ritem.transform.GetChild(2).GetComponent<Text>().text = "+ ₹ " + jsonNode["referraldata"][i]["amount"];
                    string data = "You got " + " + ₹ " + jsonNode["referraldata"][i]["amount"] + " from Userid: " + jsonNode["referraldata"][i]["referred_user_id"];
                    ritem.transform.GetChild(3).GetComponent<Button>().onClick.AddListener(() => ShowDetails(data));


                }

            }
        }

    }
    public IEnumerator UpdateIP()
    {
        Debug.Log("Update IP");
        MyExtension.ClearChildren(referraltlistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("ip", PlayerPrefs.GetString("IP", ""));
        form.AddField("location", PlayerPrefs.GetString("Location", ""));
        string url = StaticStrings.baseURL + "api/player/update";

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







            }
        }

    }
    public void ShowDetails(string data)
    {
        detailstext.text = data;
        HistoryDetailsWindow.SetActive(true);
    }
    internal void startTimer()
    {
        if (GameManager.Instance.type == MyGameType.Private)
        {
            botTimer.SetActive(false);

        }
        else
        {
            botTimer.SetActive(true);

        }
        value = 60;
        botTimer.GetComponent<Text>().text = "Waiting for Opponent 60 sec.";
        CancelInvoke("startTimerForOTP");
        InvokeRepeating("startTimerForOTP", 1, 1);

    }
    internal int value = 60;
    internal void startTimerForOTP()
    {
        value--;
        TimeSpan timeSpanLeft = TimeSpan.FromSeconds(value);
        botTimer.GetComponent<Text>().text = "Waiting for Opponent " + timeSpanLeft.ToString(@"ss") + " sec.";
        if (value <= 0)
        {
            botNotice.SetActive(true);
            CancelInvoke("startTimerForOTP");

        }

    }

    public void ShareText(string text)
    {
        // Check if the device supports sharing
        if (!Application.isMobilePlatform)
        {
            Debug.LogWarning("Sharing is only supported on mobile platforms.");
            return;
        }

        // Create an intent to share text
        AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent");
        AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent");
        intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
        intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), text);
        intentObject.Call<AndroidJavaObject>("setType", "text/plain");

        // Get the Unity player activity
        AndroidJavaClass unityPlayerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject unityActivity = unityPlayerClass.GetStatic<AndroidJavaObject>("currentActivity");

        // Start the activity for sharing
        AndroidJavaObject chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intentObject, "Share via");
        unityActivity.Call("startActivity", chooser);
    }
    public IEnumerator LoadPro_pic(string url, Action<Sprite> callback)
    {

        using (UnityWebRequest handshake = UnityWebRequestTexture.GetTexture(url))
        {
            yield return handshake.SendWebRequest();

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
                callback(null); // Return null in case of error
            }
            else
            {
                Texture2D tex = DownloadHandlerTexture.GetContent(handshake);
                Sprite pic = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                callback(pic); // Return the loaded sprite
            }
        }
    }
    public IEnumerator GetBots()
    {
        MyExtension.ClearChildren(referraltlistitemHolder);
        WWWForm form = new WWWForm();
        string url = StaticStrings.baseURL + "api/player/getbots";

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


                int botsCount = jsonNode["bots"].Count;

                // Ensure the arrays in GameManager are properly initialized
                GameManager.Instance.botsName = new string[botsCount];
                GameManager.Instance.botsImage = new string[botsCount];
                GameManager.Instance.botid = new string[botsCount];

                for (int i = 0; i < botsCount; i++)
                {
                    // Safeguard against missing fields
                    if (jsonNode["bots"][i]["username"] != null && jsonNode["bots"][i]["photo"] != null)
                    {
                        GameManager.Instance.botsName[i] = jsonNode["bots"][i]["username"].Value.ToString();
                        GameManager.Instance.botsImage[i] = jsonNode["bots"][i]["photo"].Value.ToString();
                        GameManager.Instance.botid[i] = jsonNode["bots"][i]["playerid"].Value.ToString();
                    }
                    else
                    {
                        // Handle cases where the expected fields are missing
                        Debug.LogWarning($"Bot at index {i} is missing username or photo.");
                        GameManager.Instance.botsName[i] = string.Empty;
                        GameManager.Instance.botsImage[i] = string.Empty;
                        GameManager.Instance.botid[i] = string.Empty;
                    }

                }
            }

        }
    }
    public void ContactUS()
    {
        InAppBrowser.OpenURL("https://ludo.metaaidevelopment.com/contact-us");
    }
}

