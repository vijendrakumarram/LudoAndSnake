//using AssemblyCSharp;
//using SimpleJSON;
//using System.Collections;
//using System.Collections.Generic;
//using TMPro;
//using UnityEngine;
//using UnityEngine.Networking;
//using UnityEngine.UI;
//using static UnityEngine.EventSystems.EventTrigger;

//public class ChallangeManager : MonoBehaviour
//{
//    public TMP_Dropdown gamemode;
//    public InputField entryfee, winamount;
//    public GameObject Dialog, ChallangeWindow;
//    public Text DialogText, ChallangeText;
//    public GameObject ludolistitemprefab;
//    public Transform ludolistitemHolder;
//    public GameObject noDataFound;
//    private GameObject ritem;
//    private int count = 0;

//    void Start()
//    {
//        // Start invoking the update method repeatedly every 10 seconds
//        InvokeRepeating("UpdateLudoContestList", 0f, 10f);
//    }

//    private void Awake()
//    {
//        // This can be empty if the Start method is handling the repeated calls
//    }

//    public void CalculateWinAmount()
//    {
//        try
//        {
//            int win = int.Parse(entryfee.text) * 2;
//            double percentage = win * (20.0 / 100); // Use 20.0 to perform floating-point division
//            int finalamount = win - (int)percentage; // Cast percentage to int if necessary
//            winamount.text = finalamount.ToString();
//            GameManager.Instance.payoutCoins = int.Parse(entryfee.text);
//        }
//        catch
//        {
//            // Handle potential parsing errors
//        }
//    }

//    void Update()
//    {
//        // Your update logic if needed
//    }

//    public void DropChallange()
//    {
//        if (string.IsNullOrEmpty(entryfee.text))
//        {
//            DialogText.text = "Please fill Entry Fee";
//            Dialog.SetActive(true);
//        }
//        else if (string.IsNullOrEmpty(gamemode.options[gamemode.value].text))
//        {
//            DialogText.text = "Please Select a Game Mode";
//            Dialog.SetActive(true);
//        }
//        else if (int.Parse(entryfee.text) < 10)
//        {
//            DialogText.text = "Please fill Entry Fee";
//            Dialog.SetActive(true);
//        }
//        else if (int.Parse(entryfee.text) > GameManager.Instance.TotalCoins)
//        {
//            DialogText.text = "You don't have enough Money";
//            Dialog.SetActive(true);
//        }
//        else
//        {
//            StartCoroutine(CreateChallange());
//        }
//    }

//    public void UpdateLudoContestList()
//    {
//        StartCoroutine(GetLudoContestList());
//    }

//    public IEnumerator GetLudoContestList()
//    {
//        // Create a dictionary to store existing items by their contest ID
//        Dictionary<string, GameObject> existingItems = new Dictionary<string, GameObject>();

//        // Populate the dictionary with existing items in the holder
//        foreach (Transform child in ludolistitemHolder.transform)
//        {
//            TableData tableData = child.GetComponent<TableData>();
//            if (tableData != null)
//            {
//                string contestId = tableData.ContestId;
//                if (!string.IsNullOrEmpty(contestId))
//                {
//                    existingItems[contestId] = child.gameObject;
//                }
//            }
//        }

//        WWWForm form = new WWWForm();
//        string url = StaticStrings.baseURL + "api/player/getchallanges";

//        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
//        {
//            yield return handshake.SendWebRequest();
//            Debug.Log(handshake.downloadHandler.text);

//            if (handshake.isHttpError || handshake.isNetworkError)
//            {
//                Debug.Log(handshake.error.ToString());
//            }
//            else
//            {
//                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);

//                try
//                {
//                    if (jsonNode["contest"].Count < 1)
//                    {
//                        noDataFound.SetActive(true);
//                    }
//                    else
//                    {
//                        noDataFound.SetActive(false);
//                    }
//                }
//                catch
//                {
//                    // Handle any parsing errors
//                }

//                for (int i = 0; i < jsonNode["contest"].Count; i++)
//                {
//                    string contestId = jsonNode["contest"][i]["id"];
//                    GameObject ritem;

//                    if (existingItems.ContainsKey(contestId))
//                    {
//                        // Update the existing item
//                        ritem = existingItems[contestId];
//                        existingItems.Remove(contestId);
//                    }
//                    else
//                    {
//                        // Create a new item if it doesn't exist
//                        ritem = Instantiate(ludolistitemprefab, ludolistitemHolder);
//                    }

//                    ritem.GetComponent<TableData>().SetData(
//                        jsonNode["contest"][i]["entry_fee"],
//                        jsonNode["contest"][i]["win_amount"],
//                        0,
//                        jsonNode["contest"][i]["game_mode"],
//                        "",
//                        jsonNode["contest"][i]["room_id"],
//                        contestId
//                    );

//                    ritem.transform.GetChild(0).GetComponent<Text>().text = "₹ " + jsonNode["contest"][i]["win_amount"];
//                    ritem.transform.GetChild(1).GetComponent<Text>().text = "₹ " + jsonNode["contest"][i]["entry_fee"];
//                    ritem.transform.GetChild(2).GetComponent<Text>().text = jsonNode["contest"][i]["room_owner_id"];
//                    ritem.transform.GetChild(3).GetComponent<Text>().text = jsonNode["contest"][i]["game_mode"];

//                    if (jsonNode["contest"][i]["room_owner_id"] == PlayerPrefs.GetString("PID"))
//                    {
//                        ritem.transform.GetChild(5).GetChild(0).GetComponent<Text>().text = "Waiting for Opponent";
//                        ritem.transform.GetChild(5).GetComponent<Button>().interactable = false;
//                    }

//                    if (jsonNode["contest"][i]["staus"].Value == "1" &&
//                        jsonNode["contest"][i]["room_owner_id"] == PlayerPrefs.GetString("PID"))
//                    {
//                        Debug.Log("Sanjay Room ID" + jsonNode["contest"][i]["room_id"].Value);
//                        PlayerPrefs.SetString("RoomID", jsonNode["contest"][i]["room_id"].Value);
//                        PlayerPrefs.SetInt("EN", jsonNode["contest"][i]["entry_fee"]);
//                        PlayerPrefs.SetInt("WINAMT", jsonNode["contest"][i]["win_amount"]);
//                        GameManager.Instance.Challangeid = jsonNode["contest"][i]["id"];
//                        ChallangeText.text = "PlayerID: " + jsonNode["contest"][i]["opoonent_id"] + " Accepted Your Challenge";
//                        ChallangeWindow.SetActive(true);
//                    }
//                }

//                // Remove items that are no longer present in the data
//                foreach (var item in existingItems.Values)
//                {
//                    Destroy(item);
//                }
//            }
//        }
//    }

//    public IEnumerator CreateChallange()
//    {
//        WWWForm form = new WWWForm();
//        form.AddField("game_mode", gamemode.options[gamemode.value].text);
//        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
//        form.AddField("bidamount", entryfee.text);
//        form.AddField("win_amount", winamount.text);
//        form.AddField("roomid", "");
//        string url = StaticStrings.baseURL + "api/player/createchallange";

//        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
//        {
//            yield return handshake.SendWebRequest();
//            Debug.Log(handshake.downloadHandler.text);

//            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
//            {
//                Debug.Log(handshake.error.ToString());
//            }
//            else
//            {
//                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
//                if (jsonNode["message"] == "Success")
//                {
//                    DialogText.text = "Challenge Dropped Successfully";
//                    Dialog.SetActive(true);
//                    StartCoroutine(GetLudoContestList());
//                }
//            }
//        }
//    }

//    public void CancleTournament()
//    {
//        StartCoroutine(ENdChallange());
//    }

//    public IEnumerator ENdChallange()
//    {
//        Debug.Log("End Challenge Called");
//        WWWForm form = new WWWForm();
//        form.AddField("id", GameManager.Instance.Challangeid);

//        string url = StaticStrings.baseURL + "api/player/endchallange";

//        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
//        {
//            yield return handshake.SendWebRequest();
//            Debug.Log(handshake.downloadHandler.text);

//            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
//            {
//                Debug.Log(handshake.error.ToString());
//            }
//            else
//            {
//                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
//                if (jsonNode["message"] == "Success")
//                {
//                    // Handle the success case
//                }
//            }
//        }
//    }
//}
