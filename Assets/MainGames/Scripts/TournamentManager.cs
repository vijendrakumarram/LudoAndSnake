using AssemblyCSharp;
using SimpleJSON;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TournamentManager : MonoBehaviour
{
    public GameObject ludolistitemprefab;
    public Transform ludolistitemHolder;
    public GameObject noDataFound;

    private GameObject ritem;
    private string type = "1";

    public Toggle UpComing, Live, Finished;
    public GameObject tournamentDetailsWindow;

    public GameObject JoinDialog;
    public Text TournamentDialogText;

    public GameObject AllinoneDialog;
    public Text dialogtext;

    private const string KEY_JOINED = "LEAGUE_JOINED";
    private const string KEY_TOTAL = "LEAGUE_TOTAL_SPOTS";

    // Start is called before the first frame update
    void Start()
    {
        UpComing.onValueChanged.AddListener(OnToggleValueChangedALL);
        Live.onValueChanged.AddListener(OnToggleValueChangedV1);
        Finished.onValueChanged.AddListener(OnToggleValueChangedV2);
        UpComingMatch();
    }

    public void Play(string matchid, int game)
    {
        if (game == 1)
        {
            GameManager.Instance.isTournament = true;
            GameManager.Instance.GameScene = "TournamentMode";
        }
        else
        {
            GameManager.Instance.isTournament = true;
            GameManager.Instance.isSnakeTournament = true;
            GameManager.Instance.isSankenLadder = true;
            GameManager.Instance.GameScene = "SnakeTournamentMode";
        }

        PlayerPrefs.SetString("MID", matchid);
        GameManager.Instance.generatedNumbers = null;
        GameManager.Instance.totalkill = 0;
        GameManager.Instance.type = MyGameType.FourPlayer;
        GameManager.Instance.offlineMode = true;
        GameManager.Instance.isLocalMultiplayer = true;
        GameManager.Instance.isLocalPLay = false;

        GameManager.Instance.isPlayingWithComputer = true;
        GameManager.Instance.roomOwner = true;
        GameManager.Instance.playfabManager.PlayofflineMode();
    }

    public void GetTournament()
    {
        StartCoroutine(GetLudoContestList());
    }

    public void OnToggleValueChangedALL(bool isOn)
    {
        if (isOn) UpComingMatch();
    }

    public void OnToggleValueChangedV1(bool isOn)
    {
        if (isOn) LiveMatch();
    }

    public void OnToggleValueChangedV2(bool isOn)
    {
        if (isOn) FinishedMatch();
    }

    public void UpComingMatch()
    {
        type = "0";
        StartCoroutine(GetLudoContestList());
    }

    public void LiveMatch()
    {
        GameManager.Instance.type = MyGameType.TwoPlayer;
        type = "1";
        StartCoroutine(GetLudoContestList());
    }

    public void FinishedMatch()
    {
        GameManager.Instance.type = MyGameType.FourPlayer;
        type = "3";
        StartCoroutine(GetLudoContestList());
    }

    public IEnumerator GetLudoContestList()
    {
        MyExtension.ClearChildren(ludolistitemHolder);

        WWWForm form = new WWWForm();
        form.AddField("status", type);
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        form.AddField("game", "1");

        string url = StaticStrings.baseURL + "api/player/getleague";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
                yield break;
            }

            JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
            Debug.Log("Tournament Data: " + handshake.downloadHandler.text);
            try
            {
               // noDataFound.SetActive(jsonNode["leaguelist"].Count == 0);
            }
            catch
            {
               // noDataFound.SetActive(true);
            }

            for (int i = 0; i < jsonNode["leaguelist"].Count; i++)
            {
                var node = jsonNode["leaguelist"][i];

                string mid = node["league_id"].Value;
                string entry = node["entry_fee"].Value;

                int joined = node["joined"].AsInt;
                int totalSpots = node["total_spots"].AsInt;
                bool spotsLeft = joined < totalSpots;

                int status = node["status"].AsInt;          // 0=upcoming, 1=live, 3=finished
                int game = node["game"].AsInt;            // 1=ludo, else snake&ladder
                bool isJoined = node["is_joined"].AsInt != 0;  // already joined?

                string chances = node["chances_used"].Value;    // "0", "null", "1", etc.
                bool canPlayNow = string.IsNullOrEmpty(chances) || chances == "0" || chances.ToLower() == "null";

                GameObject ritem = Instantiate(ludolistitemprefab, ludolistitemHolder);

                // Basic fills
                ritem.transform.GetChild(3).GetComponent<Text>().text = $"Joined: {joined} / {totalSpots}";
                ritem.transform.GetChild(5).GetComponent<TextMeshProUGUI>().text = node["entry_fee"].Value;
                ritem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = node["prizepool"].Value;
                ritem.transform.GetChild(4).GetComponent<Text>().text = "1st* " + node["firstprize"].Value;

                ritem.transform.GetChild(6).GetComponent<Button>().onClick.AddListener(() => ShowDetailsLeageWindow(mid));

                if (game == 1)
                    ritem.transform.GetChild(8).GetComponent<TextMeshProUGUI>().text = $"Match ID:#{mid} Game: Ludo";
                else
                    ritem.transform.GetChild(8).GetComponent<TextMeshProUGUI>().text = $"Match ID:#{mid} Game: Snake & Ladder";

                // Primary action button (index 0)
                var primaryBtn = ritem.transform.GetChild(0).GetComponent<Button>();
                var primaryTxt = ritem.transform.GetChild(0).GetChild(0).GetComponent<Text>();

                // Timer/status text
                TextMeshProUGUI timerText = ritem.transform.GetChild(2).GetComponent<TextMeshProUGUI>();

                if (status == 0) // UPCOMING
                {
                    if (isJoined)
                    {
                        primaryTxt.text = "Joined";
                        primaryBtn.interactable = false;
                    }
                    else if (!spotsLeft)
                    {
                        primaryTxt.text = "Full";
                        primaryBtn.interactable = false;
                    }
                    else
                    {
                        primaryTxt.text = "Join";
                        primaryBtn.onClick.AddListener(() => ShowConfirm(mid, entry, game, joined, totalSpots));
                        primaryBtn.interactable = true;
                    }

                    string startTimeStr = node["start_time"].Value;
                    if (DateTime.TryParse(startTimeStr, out DateTime startTime))
                        StartCoroutine(UpdateCountdownTimer(startTime, timerText));
                    else
                        timerText.text = "Invalid Time";
                }
                else if (status == 1) // LIVE
                {
                    if (isJoined && canPlayNow)
                    {
                        primaryTxt.text = "Play";
                        primaryBtn.onClick.AddListener(() => Play(mid, game));
                        primaryBtn.interactable = true;
                    }
                    else if (!isJoined)
                    {
                        if (!spotsLeft)
                        {
                            primaryTxt.text = "Full";
                            primaryBtn.interactable = false;
                        }
                        else
                        {
                            primaryTxt.text = "Join";
                            primaryBtn.onClick.AddListener(() => ShowConfirm(mid, entry, game, joined, totalSpots));
                            primaryBtn.interactable = true;
                        }
                    }
                    else
                    {
                        primaryTxt.text = "Played";
                        primaryBtn.interactable = false;
                    }

                    ritem.transform.GetChild(7).GetComponent<TextMeshProUGUI>().text = "Match Live";
                    timerText.text = "Started";
                }
                else // FINISHED or others
                {
                    primaryTxt.text = "Finished";
                    primaryBtn.interactable = false;

                    ritem.transform.GetChild(7).GetComponent<TextMeshProUGUI>().text = "Match Finished";
                    timerText.text = "Result Out & Prize Given";
                }
            }
        }
    }

    public void ShowDetailsLeageWindow(string mid)
    {
        PlayerPrefs.SetString("MID", mid);
        if (!string.IsNullOrEmpty(PlayerPrefs.GetString("MID")))
        {
            tournamentDetailsWindow.SetActive(true);
            FindAnyObjectByType<TournamentDetails>().GetDetailsShow(mid);
        }
        Debug.Log("Show Tournament Details Called " + PlayerPrefs.GetString("MID"));
    }

    // SINGLE confirm method (removes the older 3-arg overload)
    public void ShowConfirm(string mid, string entryfee, int game, int joined, int totalSpots)
    {
        // Persist counts for guard in JoinTournment()
        PlayerPrefs.SetInt(KEY_JOINED, joined);
        PlayerPrefs.SetInt(KEY_TOTAL, totalSpots);

        if (joined >= totalSpots)
        {
            dialogtext.text = $"Match #{mid} is already full.";
            AllinoneDialog.SetActive(true);
            return;
        }

        PlayerPrefs.SetString("MID", mid);
        GameManager.Instance.isSnakeTournament = (game != 1);

        if (!int.TryParse(entryfee, out int entryInt)) entryInt = 0;
        PlayerPrefs.SetInt("TEN", entryInt);

        TournamentDialogText.text = $"Are you sure want to join Match #{mid} with entry fee {entryfee} ?";
        JoinDialog.SetActive(true);
    }

    private IEnumerator UpdateCountdownTimer(DateTime startTime, TextMeshProUGUI timerText)
    {
        while (true)
        {
            TimeSpan remainingTime = startTime - DateTime.Now;

            if (remainingTime.TotalSeconds <= 0)
            {
                timerText.text = "Started!";
                break;
            }

            timerText.text = string.Format("{0} hours {1} mins {2} secs",
                (int)remainingTime.TotalHours,
                remainingTime.Minutes,
                remainingTime.Seconds);

            yield return new WaitForSeconds(1);
        }
    }

    public void JoinTournment()
    {
        JoinDialog.SetActive(false);

        int joined = PlayerPrefs.GetInt(KEY_JOINED, 0);
        int total = PlayerPrefs.GetInt(KEY_TOTAL, 0);

        if (joined >= total)
        {
            dialogtext.text = $"No spots left in Match #{PlayerPrefs.GetString("MID")}.";
            AllinoneDialog.SetActive(true);
            return;
        }

        if (GameManager.Instance.TotalCoins < PlayerPrefs.GetInt("TEN"))
        {
            dialogtext.text = "You don't have enough balance to join.";
            AllinoneDialog.SetActive(true);
            return;
        }

        StartCoroutine(JoinTournamentMain());
    }

    public IEnumerator JoinTournamentMain()
    {
        WWWForm form = new WWWForm();
        form.AddField("league_id", PlayerPrefs.GetString("MID"));
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        form.AddField("bidamount", PlayerPrefs.GetInt("TEN").ToString());

        string gameLabel = GameManager.Instance.isSnakeTournament
            ? "Snake and Ladder Tournament"
            : "Ludo Tournament";
        form.AddField("game", gameLabel);

        string url = StaticStrings.baseURL + "api/join/handleague";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                dialogtext.text = "Network error. Please try again.";
                AllinoneDialog.SetActive(true);
                yield break;
            }

            JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);

            string notice = (jsonNode["notice"] != null) ? jsonNode["notice"].Value : "";
            string message = (jsonNode["message"] != null) ? jsonNode["message"].Value : "";

            if (!string.IsNullOrEmpty(notice) && notice.Equals("Coin Updated", StringComparison.OrdinalIgnoreCase))
            {
                dialogtext.text = "You successfully joined this tournament.";
                AllinoneDialog.SetActive(true);
                FindAnyObjectByType<InitHome>().getDetails();
                GetTournament();
                yield break;
            }

            // Fallback: show server message if present (e.g., full, already joined, etc.)
            if (!string.IsNullOrEmpty(notice))
            {
                dialogtext.text = notice;
                AllinoneDialog.SetActive(true);
            }
            else if (!string.IsNullOrEmpty(message))
            {
                dialogtext.text = message;
                AllinoneDialog.SetActive(true);
            }
            else
            {
                dialogtext.text = "Unable to join the tournament. Please try again.";
                AllinoneDialog.SetActive(true);
            }
        }
    }
}
