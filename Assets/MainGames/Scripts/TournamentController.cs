using AssemblyCSharp;
using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class TournamentController : MonoBehaviour
{
    public GameObject ludolistitemprefab,rankprefab;
    public Transform ludolistitemHolder,rankholder;
    public GameObject noDataFound,AlertDialog;
    private GameObject ritem,useritem;
    public Text Tournament_id,Entryfee,AlertText;
    public GameObject ConfirmDialog,TornamentDetailsWindow;
    public Text t_time, prize1, prize2, prize3,prize4, current_players, rounds,playbtntext;
    public Button Playbtn;

    void Start()
    {
        StartCoroutine(GetTournamentList(0));
    }

    void Update()
    {
    }
    public void Upcoming()
    {
        StartCoroutine(GetTournamentList(0));
    }
    public void Live()
    {
        StartCoroutine(GetTournamentList(1));
    }
    public void Completed()
    {
        StartCoroutine(GetTournamentList(2));
    }
    public IEnumerator GetTournamentList(int status)
    {
        MyExtension.ClearChildren(ludolistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        form.AddField("status", status);
        string url = StaticStrings.baseURL + "api/player/get_tournaments";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);

               
                if (jsonNode["tournamentlist"].Count !=0)
                {
                    noDataFound.SetActive(false);
                }
                else
                {
                    noDataFound.SetActive(true);
                }

                for (int i = 0; i < jsonNode["tournamentlist"].Count; i++)
                {
                    try {
                        ritem = Instantiate(ludolistitemprefab, ludolistitemHolder);

                        ritem.transform.GetChild(0).GetChild(0).GetComponent<Text>().text = "# " + jsonNode["tournamentlist"][i]["title"].Value;
                        int prizepool = int.Parse(jsonNode["tournamentlist"][i]["prize1"].Value) + int.Parse(jsonNode["tournamentlist"][i]["prize2"].Value) + int.Parse(jsonNode["tournamentlist"][i]["prize3"].Value) + int.Parse(jsonNode["tournamentlist"][i]["prize4"].Value);
                        ritem.transform.GetChild(0).GetChild(1).GetChild(0).GetComponent<Text>().text = "₹ " + prizepool;
                        ritem.transform.GetChild(0).GetChild(2).GetChild(0).GetComponent<Text>().text = "₹ " + jsonNode["tournamentlist"][i]["bit_amount"].Value;
                        ritem.transform.GetChild(0).GetChild(3).GetChild(0).GetChild(0).GetComponent<Text>().text = "1st: " + jsonNode["tournamentlist"][i]["prize1"].Value;
                        ritem.transform.GetChild(0).GetChild(3).GetChild(1).GetChild(0).GetComponent<Text>().text = jsonNode["tournamentlist"][i]["total_rounds"].Value + " Rounds";
                        string startTimeString;
                        if (int.Parse(jsonNode["tournamentlist"][i]["current_round"].Value) == 0)
                        { 
                            startTimeString = jsonNode["tournamentlist"][i]["start_time"].Value;
                        }
                        else
                        {
                             startTimeString = jsonNode["tournamentlist"][i]["next_round_time"].Value;
                        }
                        
                        int currentround = int.Parse(jsonNode["tournamentlist"][i]["current_round"].Value);
                        int ctotalround = int.Parse(jsonNode["tournamentlist"][i]["total_rounds"].Value);
                        DateTime startTime = DateTime.Parse(startTimeString);
                        Text countdownText = ritem.transform.GetChild(0).GetChild(3).GetChild(2).GetChild(0).GetComponent<Text>();

                        // Check if the Text object is still valid before starting the coroutine
                        if (countdownText != null)
                        {
                            StartCoroutine(UpdateCountdown(countdownText, startTime, currentround,ctotalround));
                        }
                        else
                        {
                            Debug.LogWarning("The countdownText object was destroyed before starting the coroutine.");
                        }

                        int joined = int.Parse(jsonNode["tournamentlist"][i]["joined"].Value);
                        int noOfPlayers = int.Parse(jsonNode["tournamentlist"][i]["no_of_player"].Value);
                        double percentage = ((double)joined / (double)noOfPlayers) * 100;
                        ritem.transform.GetChild(0).GetChild(4).GetComponent<ProgressBar>().BarValue = (int)percentage;

                        int spotleft = noOfPlayers - joined;
                        ritem.transform.GetChild(0).GetChild(5).GetComponent<Text>().text = spotleft + " Spots Left";
                        ritem.transform.GetChild(0).GetChild(6).GetComponent<Text>().text = noOfPlayers + " Spots";
                      
                        if (int.Parse(jsonNode["tournamentlist"][i]["is_joined"].Value) == 0)
                        {
                            Debug.Log("Is Joined" + jsonNode["tournamentlist"][i]["is_joined"].Value);
                            if (status == 1)
                            {
                                ritem.transform.GetChild(0).GetChild(7).gameObject.SetActive(false);
                                ritem.transform.GetChild(0).GetChild(8).gameObject.SetActive(false);
                            }
                            else
                            {
                                ritem.transform.GetChild(0).GetChild(7).gameObject.SetActive(true);
                                ritem.transform.GetChild(0).GetChild(8).gameObject.SetActive(false);
                            }
                               
                        }else
                        {
                            ritem.transform.GetChild(0).GetChild(7).gameObject.SetActive(false);
                            ritem.transform.GetChild(0).GetChild(8).gameObject.SetActive(true);
                        }
                        // Pass the tournament ID to the button click listener
                        int tournamentId = int.Parse(jsonNode["tournamentlist"][i]["id"].Value);
                        int entry = int.Parse(jsonNode["tournamentlist"][i]["bit_amount"].Value);
                        Button joinButton = ritem.transform.GetChild(0).GetChild(7).GetComponent<Button>();
                        joinButton.onClick.RemoveAllListeners(); // Clear any existing listeners
                        joinButton.onClick.AddListener(() => ShowConfirmDialog(tournamentId, entry));

                        string prize1 = jsonNode["tournamentlist"][i]["prize1"].Value;
                        string prize2 = jsonNode["tournamentlist"][i]["prize2"].Value;
                        string prize3 = jsonNode["tournamentlist"][i]["prize3"].Value;
                        string prize4 = jsonNode["tournamentlist"][i]["prize4"].Value;
                        string totalrounds = jsonNode["tournamentlist"][i]["total_rounds"].Value;
                        string currentrounds = jsonNode["tournamentlist"][i]["current_round"].Value;
                        int rounded_played= int.Parse(jsonNode["tournamentlist"][i]["rounds_played"].Value);
                        int round_woned = int.Parse(jsonNode["tournamentlist"][i]["rounds_played"].Value);
                        int status2= int.Parse(jsonNode["tournamentlist"][i]["status"].Value);
                        Button viewBtn = ritem.transform.GetChild(0).GetChild(8).GetComponent<Button>();
                        viewBtn.onClick.RemoveAllListeners(); // Clear any existing listeners
                        viewBtn.onClick.AddListener(() => ViewDetails(tournamentId.ToString(), startTimeString, prize1, prize2, prize3,prize4, joined.ToString(), totalrounds,currentrounds,rounded_played,int.Parse(totalrounds), round_woned,status2));

                        ritem.transform.GetChild(1).GetComponent<Text>().text = jsonNode["tournamentlist"][i]["id"].Value;
                    }
                    catch { }
                    }
                    
            }
        }
    }
    public void ShowConfirmDialog(int tid,int entry)
    {
        Tournament_id.text=tid.ToString();
        ConfirmDialog.SetActive(true);
        Entryfee.text= entry.ToString();
    }
    public void ViewDetails(string t_id, string start_time,string aprize1, string aprize2, string aprize3, string aprize4, string acurrent_players,string arounds,string acurrent_round,int round_played,int round_won, int btotal_round,int status)
    {
        Debug.Log("View Details Called");
        DateTime startTime = DateTime.Parse(start_time);
        StartCoroutine(UpdateCountdown(t_time, startTime,int.Parse(acurrent_round),btotal_round));
        prize1.text = "₹ " + aprize1;
        prize2.text = "₹ " + aprize2;
        prize3.text = "₹ " + aprize3;
        prize4.text = "₹ " + aprize4;
        int prizepool=int.Parse(aprize1)+ int.Parse(aprize2)+ int.Parse(aprize3)+ int.Parse(aprize4);
        GameManager.Instance.TournamentPrizepool=prizepool.ToString();
        current_players.text = acurrent_players + " Players";
        rounds.text = acurrent_round+"/"+ arounds +" Rounds";
       TornamentDetailsWindow.SetActive(true);
        if (status==2)
        {
            Playbtn.interactable = false;
            playbtntext.text = "Match Finished";
        }else {
           


                if (t_time.text == "Started Round 1")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 1 Now";
                }
                else if (t_time.text == "Started Round 2")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 2 Now";
                }
                else if (t_time.text == "Started Round 3")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 3 Now";
                }
                else if (t_time.text == "Started Round 4")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 4 Now";
                }
                else if (t_time.text == "Started Round 5")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 5 Now";
                }
                else if (t_time.text == "Started Round 6")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 6 Now";
                }
                else if (t_time.text == "Started Round 7")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 7 Now";
                }
                else if (t_time.text == "Started Round 8")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 8 Now";
                }
                else if (t_time.text == "Started Round 9")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 9 Now";
                }
                else if (t_time.text == "Started Round 10")
                {
                    Playbtn.interactable = true;
                    playbtntext.text = "Play Round 10 Now";
                }
                else
                {
                    if (int.Parse(acurrent_round) == 0)
                    {
                        Playbtn.interactable = false;
                        playbtntext.text = "Be Ready";
                    }
                    else
                    { if (round_played != 0 && round_won == 0)
                    {
                        Playbtn.interactable = false;
                        playbtntext.text = "You Lost";
                    }
                    else
                    {
                        if (round_played != int.Parse(acurrent_round))
                        {
                            Playbtn.interactable = true;
                            playbtntext.text = "Play Round " + acurrent_round;
                        }
                        else
                        {
                            Playbtn.interactable = true;
                            playbtntext.text = "Play Round " + acurrent_round;
                        }
                    }
                    }
                }
            
           
        }
        StartCoroutine(GetTournamentPlayers(int.Parse(t_id)));
        StartCoroutine(GetBots(int.Parse(t_id)));
        GameManager.Instance.Tournamentid= t_id;
    }

    private IEnumerator UpdateCountdown(Text countdownText, DateTime startTime, int round,int atotalround)
    {
        while (true)
        {
            // Check if countdownText is null or destroyed
            if (countdownText == null)
            {
                Debug.LogWarning("Countdown text object has been destroyed.");
                yield break; // Exit the coroutine
            }

            TimeSpan timeLeft = startTime - DateTime.Now;
            if (timeLeft.TotalSeconds <= 0)
            {
                if (round == atotalround)
                {
                    countdownText.text = "Finished";
                }
                else
                {
                    countdownText.text = "Started Round " + round;
                }
              
                yield break;
            }

            string countdownStr = "";
            if (timeLeft.Days > 0)
            {
                countdownStr += string.Format("{0:D2} days ", timeLeft.Days);
            }
            if (timeLeft.Hours > 0)
            {
                countdownStr += string.Format("{0:D2} hours ", timeLeft.Hours);
            }
            if (timeLeft.Minutes > 0)
            {
                countdownStr += string.Format("{0:D2} min ", timeLeft.Minutes);
            }
            if (timeLeft.Seconds > 0)
            {
                countdownStr += string.Format("{0:D2} secs", timeLeft.Seconds);
            }

            // If all units are zero, we can default to showing "0 secs"
            if (string.IsNullOrEmpty(countdownStr))
            {
                countdownStr = "0 secs";
            }

            countdownText.text = "Round " + (round + 1) + " starting in: " + countdownStr.Trim();
            yield return new WaitForSeconds(1);
        }
    }

    public void JoinTournamentNow()
    {
        if (GameManager.Instance.TotalCoins > int.Parse(Entryfee.text))
        {
            StartCoroutine(JoinTournament());
        }
        else
        {
            AlertText.text = "Don't have enought Balance";
            AlertDialog.SetActive(true);
        }
        
    }
    private IEnumerator JoinTournament()
    {

        WWWForm form = new WWWForm();
        form.AddField("league_id", Tournament_id.text);
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("bidamount", Entryfee.text);
        form.AddField("isbot", "0");

        string url = StaticStrings.baseURL + "api/join/tournament";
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
                    Upcoming();
                    AlertText.text = "Tournament Joined Success";
                    AlertDialog.SetActive(true);
                }
            }
        }
    }
    public IEnumerator GetTournamentPlayers(int tournamentid)
    {
        MyExtension.ClearChildren(rankholder);
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        form.AddField("league_id", tournamentid);
        string url = StaticStrings.baseURL + "api/player/get_tournament_player";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);

                List<string> botList = new List<string>();
                List<int> botAvatarList = new List<int>();
                List<int> botChanceList = new List<int>();

                for (int i = 0; i < jsonNode["playerlist"].Count; i++)
                {
                    useritem = Instantiate(rankprefab, rankholder);
                   
                  
                        if (jsonNode["playerlist"][i]["is_bot"] == 1)
                        {
                            botList.Add(jsonNode["playerlist"][i]["player_name"].Value);
                            botAvatarList.Add(ExtractNumber(jsonNode["playerlist"][i]["pic_url"].Value));
                            botChanceList.Add(int.Parse(jsonNode["playerlist"][i]["rounds_played"].Value));
                        }


                    // Use a local reference to the current rank item for the coroutine
                    GameObject currentRankItem = useritem;
                    StartCoroutine(LoadPro_pic(jsonNode["playerlist"][i]["pic_url"], (sprite) =>
                        {
                            currentRankItem.transform.GetChild(0).GetChild(0).GetChild(0).GetComponent<Image>().sprite = sprite;
                        }));

                       
                        useritem.transform.GetChild(1).GetComponent<Text>().text = jsonNode["playerlist"][i]["player_name"];
                       
                    }
                    GameManager.Instance.leaguebotsName = botList.ToArray();

                
            }
        }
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
    public static int ExtractNumber(string input)
    {
        // Regular expression to find one or more digits
        Regex regex = new Regex(@"\d+");
        Match match = regex.Match(input);

        if (match.Success)
        {
            // Convert the matched value to an integer
            return int.Parse(match.Value);
            return int.Parse(match.Value);
        }
        else
        {
            // Handle the case where no number is found
            throw new InvalidOperationException("No numeric value found in the input string.");
        }
    }
    public IEnumerator GetBots(int tournamentid)
    {
        WWWForm form = new WWWForm();
        string url = StaticStrings.baseURL + "api/player/get_tournament_bots";
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        form.AddField("league_id", tournamentid);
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
                int botsCount = jsonNode["playerlist"].Count;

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
                    Debug.Log("Get Bot " + jsonNode["playerlist"][i]["player_name"]);

                    if (jsonNode["playerlist"][i]["player_name"] != null && jsonNode["playerlist"][i]["pic_url"] != null)
                    {
                        GameManager.Instance.botsName[i] = jsonNode["playerlist"][i]["player_name"].ToString();
                        GameManager.Instance.botid[i] = jsonNode["playerlist"][i]["playerid"].Value;
                        string photoUrl = jsonNode["playerlist"][i]["pic_url"];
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
}
