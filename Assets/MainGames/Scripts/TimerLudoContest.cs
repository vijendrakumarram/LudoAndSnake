using AssemblyCSharp;
using Photon.Pun.Demo.PunBasics;
using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityEngine.UIElements;


public class TimerLudoContest : MonoBehaviour
{
    public GameObject ludolistitemprefab;
    public Transform ludolistitemHolder;
    public GameObject noDataFound;
    private GameObject ritem;
    private string type = "1";
    public UnityEngine.UI.Toggle All, OneWinner, TwoWinner, ThreeWinner;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(GetLudoContestList());
        All.onValueChanged.AddListener(OnToggleValueChangedALL);
        OneWinner.onValueChanged.AddListener(OnToggleValueChangedV1);
        TwoWinner.onValueChanged.AddListener(OnToggleValueChangedV2);


    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnToggleValueChangedALL(bool isOn)
    {
        if (isOn)
        {
            // Perform your desired action here when the toggle is turned on
            Debug.Log("Toggle is On");
            ALLContest();
        }
        else
        {
            // Optional: Perform some action when toggle is turned off
            Debug.Log("Toggle is Off");
        }
    }
    public void OnToggleValueChangedV1(bool isOn)
    {
        if (isOn)
        {
            // Perform your desired action here when the toggle is turned on
            Debug.Log("Toggle is On");
            V1Conterst();
        }
        else
        {
            // Optional: Perform some action when toggle is turned off
            Debug.Log("Toggle is Off");
        }
    }
    public void OnToggleValueChangedV2(bool isOn)
    {
        if (isOn)
        {
            // Perform your desired action here when the toggle is turned on
            Debug.Log("Toggle is On");
            V3Conterst();
        }
        else
        {
            // Optional: Perform some action when toggle is turned off
            Debug.Log("Toggle is Off");
        }
    }

    public void ALLContest()
    {
        type = "ALL";
        try
        {
            StartCoroutine(GetLudoContestList());
        }
        catch
        {

        }


    }
    public void V1Conterst()
    {
        GameManager.Instance.type = MyGameType.TwoPlayer;
        GameManager.Instance.Subtype = MyGameSubType.PrivateTwoPlayer;

        type = "1";
        StartCoroutine(GetLudoContestList());

    }
    public void V3Conterst()
    {
        GameManager.Instance.type = MyGameType.FourPlayer;
        GameManager.Instance.Subtype = MyGameSubType.PrivateFourPlayer;
        type = "3";
        StartCoroutine(GetLudoContestList());

    }
    public IEnumerator GetLudoContestList()
    {
        MyExtension.ClearChildren(ludolistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("type", type);
        string url = StaticStrings.baseURL + "api/player/getludocontest";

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

                try
                {
                    if (jsonNode["ludobidlist"].Count < 1)
                    {
                        noDataFound.SetActive(true);
                    }
                    else
                    {
                        noDataFound.SetActive(false);
                    }
                }
                catch
                {
                    // Handle exception
                }

                for (int i = 0; i < jsonNode["ludobidlist"].Count; i++)
                {
                    Debug.Log("-->" + jsonNode["ludobidlist"][i]["entry_fee"]);
                    GameObject ritem = Instantiate(ludolistitemprefab, ludolistitemHolder);
                    ritem.transform.GetChild(3).GetComponent<Text>().text = UnityEngine.Random.Range(0, 50) +" Joined";
                    ritem.transform.GetChild(0).GetChild(0).GetComponent<Text>().text = "" + jsonNode["ludobidlist"][i]["entry_fee"];
                    ritem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "" + (int.Parse(jsonNode["ludobidlist"][i]["first_prize"]) + int.Parse(jsonNode["ludobidlist"][i]["second_prize"]));
                    int gametype = int.Parse(jsonNode["ludobidlist"][i]["game_type"]);
                    if (gametype == 1)
                    {
                        ritem.transform.GetChild(4).GetComponent<Text>().text = "2 Player";
                    }
                    else
                    {
                        ritem.transform.GetChild(4).GetComponent<Text>().text = "4 Player";
                    }

                    // Generate a random timer between 00:30 and 4:59
                    int randomMinutes = UnityEngine.Random.Range(0, 5);  // Random minutes between 0 and 4
                    int randomSeconds = UnityEngine.Random.Range(0, 60); // Random seconds between 0 and 59

                    // Format the timer string
                    string randomTimer = string.Format("{0:00}:{1:00}", randomMinutes, randomSeconds);

                    // Start countdown
                    TextMeshProUGUI timerText = ritem.transform.GetChild(2).GetComponent<TextMeshProUGUI>();
                    StartCoroutine(StartCountdown(randomMinutes, randomSeconds, timerText, ritem));
                    UnityEngine.UI.Button button = ritem.transform.GetChild(0).GetComponent<UnityEngine.UI.Button>();
                    string entryfee = jsonNode["ludobidlist"][i]["entry_fee"].Value;
                    string first = jsonNode["ludobidlist"][i]["first_prize"].Value;
                    string second = jsonNode["ludobidlist"][i]["second_prize"].Value;
                    // Check if the Button component exists

                    // Add a listener to the onClick event
                    button.onClick.AddListener(() => StartGame(
entryfee,
first,
 gametype
));
                }
            }
        }
    }

    private IEnumerator StartCountdown(int minutes, int seconds, TextMeshProUGUI timerText, GameObject ritem)
    {
        while (minutes > 0 || seconds > 0)
        {
            // Update the timer text
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            // Wait for 1 second
            yield return new WaitForSeconds(1f);

            // Decrease the time
            if (seconds == 0)
            {
                if (minutes > 0)
                {
                    minutes--;
                    seconds = 59;
                }
            }
            else
            {
                seconds--;
            }
        }

        // Set the timer text to 00:00 once the countdown ends
        timerText.text = "00:00";

        // Delete the ritem GameObject when the countdown ends
        Destroy(ritem);
    }
    public void StartGame(string entry, string firstp, int secondp)
    {
        Debug.Log("IS Callsic Mode" + GameManager.Instance.classicMode);
        Debug.Log("IS Snake & Ladder" + GameManager.Instance.classicMode);
        Debug.Log("Private Game" + GameManager.Instance.isPrivateLudoCheck);
        if (GameManager.Instance.isPrivateLudoCheck)
        {
            GameManager.Instance.type = MyGameType.Private;
            GameManager.Instance.JoinedByID = false;
            Debug.Log("Game Type" + GameManager.Instance.type);
        }
        GameManager.Instance.playfabManager.roomOwner = false;
        GameManager.Instance.roomOwner = false;
        if (secondp == 1)
        {
            GameManager.Instance.Subtype = MyGameSubType.PrivateTwoPlayer;
            GameManager.Instance.type = MyGameType.TwoPlayer;
        }
        else
        {
            GameManager.Instance.Subtype = MyGameSubType.PrivateFourPlayer;
            GameManager.Instance.type = MyGameType.FourPlayer;
        }
        GameManager.Instance.resetAllData();

        PlayerPrefs.SetInt("EN", int.Parse(entry));
        PlayerPrefs.SetInt("WINAMT", int.Parse(firstp));
        PlayerPrefs.SetInt("WINAMT2", 0);
        GameManager.Instance.payoutCoins = int.Parse(entry);
        GameManager.Instance.firstplaceprize = int.Parse(firstp);
        GameManager.Instance.secondplaceprize = 0;

        Debug.Log("Start GAme Entry" + GameManager.Instance.payoutCoins + "/firs" + GameManager.Instance.firstplaceprize);
        if (GameManager.Instance.TotalCoins >= GameManager.Instance.payoutCoins)
        {
            // GameManager.Instance.initMenuScript.BackgroundSound.Stop();
            if (!GameManager.Instance.isPrivateLudoCheck)
            {
                Debug.Log("Not Pricate");
                InitMenuScript.inst.startTimer();
                GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
                FindAnyObjectByType<PlayFabManager>().JoinRoomAndStartGame();
            }
            else
            {
                Debug.Log("Pricate");
                InitMenuScript.inst.botTimer.SetActive(false);

                if (GameManager.Instance.JoinedByID)
                {
                    Debug.Log("Joined by id!");
                    GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
                }
                else
                {
                    Debug.Log("Joined and created");
                    GameManager.Instance.playfabManager.CreatePrivateRoom();
                    GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
                }
            }
        }
        else
        {
            GameManager.Instance.dialog.SetActive(true);
        }

    }
}
