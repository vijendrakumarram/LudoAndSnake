using AssemblyCSharp;
using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class HistoryController : MonoBehaviour
{
    public GameObject gamehistoryprefab,trasactionhistoryprefab,withdrawhistoryprefab;
    public Transform gamehistorylistitemHolder, tanshistorylistitemHolder,withdrawhistorylistitemHolder;
    private GameObject ghitem,thitem,whitem;
    public GameObject NoDataFund,HistoryDetailsWindow;
    public Text detailstext;
    // Start is called before the first frame update
    void Start()
    {
        CallGameHistory("all");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void CallGameHistory(string status)
    {
        StartCoroutine(GameHistoryList(status));
    }
    public IEnumerator GameHistoryList(string status)
    {
        Debug.Log("GameHistory Called");
        MyExtension.ClearChildren(gamehistorylistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        string url = StaticStrings.baseURL + "api/player/gamehistory";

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

                if (jsonNode["gamedata"].Count < 1)
                {
                    NoDataFund.SetActive(true);
                }
                else
                {
                    NoDataFund.SetActive(false);
                }




                for (int i = 0; i < jsonNode["gamedata"].Count; i++)
                {
                  

                    if (status == "all")
                    {
                        ghitem = Instantiate(gamehistoryprefab, gamehistorylistitemHolder);
                        ghitem.transform.GetChild(1).GetComponent<Text>().text = jsonNode["gamedata"][i]["playtime"];
                        ghitem.transform.GetChild(2).GetComponent<Text>().text = "₹" + jsonNode["gamedata"][i]["bid_amount"];
                        string data = "";

                        if (jsonNode["gamedata"][i]["status"].Value!="win" && jsonNode["gamedata"][i]["status"].Value != "loss")
                        {
                            Debug.Log("String is null");
                            data = "Date: " + jsonNode["gamedata"][i]["playtime"] + "\n Entry: " + "₹" + jsonNode["gamedata"][i]["bid_amount"] + "\n Status: " + "Joined a Match \n Game Name: " + jsonNode["gamedata"][i]["game_name"] + "\n *Note: If you see two consecutive joined statuses, it means you closed the app in the middle of a game!";
                        }
                        else
                        {
                            Debug.Log("String is"+ jsonNode["gamedata"][i]["status"].Value);
                            data = "Date: " + jsonNode["gamedata"][i]["playtime"] + "\n Entry: " + "₹" + jsonNode["gamedata"][i]["bid_amount"] + "\n Status: " + jsonNode["gamedata"][i]["status"] + "\n Win Amount: " + jsonNode["gamedata"][i]["Win_amount"] + "\n Game Type: " + jsonNode["gamedata"][i]["seat_limit"] + " Players \n Game Name: " + jsonNode["gamedata"][i]["game_name"]+"\n Room Code:"+ jsonNode["gamedata"][i]["roomcode"];
                        }

                        ghitem.transform.GetChild(3).GetComponent<Button>().onClick.AddListener(() => ShowDetails(data));
                    }
                    else
                    {
                        if (jsonNode["gamedata"][i]["status"] == status)
                        {
                            ghitem = Instantiate(gamehistoryprefab, gamehistorylistitemHolder);
                            ghitem.transform.GetChild(1).GetComponent<Text>().text = jsonNode["gamedata"][i]["playtime"];
                            ghitem.transform.GetChild(2).GetComponent<Text>().text = "₹" + jsonNode["gamedata"][i]["bid_amount"];
                            string data = "Date: " + jsonNode["gamedata"][i]["playtime"] + "\n Entry: " + "₹" + jsonNode["gamedata"][i]["bid_amount"] + "\n Status: " + jsonNode["gamedata"][i]["status"] + "\n Win Amount: " + jsonNode["gamedata"][i]["Win_amount"]+ "\n Game Type: "+ jsonNode["gamedata"][i]["seat_limit"] +"Players \n Game Name: "+ jsonNode["gamedata"][i]["game_name"] + "\n Room Code:" + jsonNode["gamedata"][i]["roomcode"];
                            ghitem.transform.GetChild(3).GetComponent<Button>().onClick.AddListener(() => ShowDetails(data));
                        }

                    }




                }
            }
        }

    }

    public void CallDepositHistory()
    {
       StartCoroutine(DepositHistoryList());
    }
    public IEnumerator DepositHistoryList()
    {
        Debug.Log("DepositHistory Called");
        MyExtension.ClearChildren(tanshistorylistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        string url = StaticStrings.baseURL + "api/player/trxhistory";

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



                if (jsonNode["gamedata"].Count < 1)
                {
                    NoDataFund.SetActive(true);
                }
                else
                {
                    NoDataFund.SetActive(false);

                    for (int i = 0; i < jsonNode["gamedata"].Count; i++)
                    {
                        thitem = Instantiate(trasactionhistoryprefab, tanshistorylistitemHolder);

                        thitem.transform.GetChild(1).GetComponent<Text>().text = jsonNode["gamedata"][i]["trans_date"];
                        thitem.transform.GetChild(2).GetComponent<Text>().text = "₹" + jsonNode["gamedata"][i]["amount"];
                        string data = "Date: " + jsonNode["gamedata"][i]["trans_date"] +"\n Deposit Amount: "+ "₹" + jsonNode["gamedata"][i]["amount"] +"\n Trsaction ID: "+ jsonNode["gamedata"][i]["txn_id"]+"\n Status: "+ jsonNode["gamedata"][i]["status"];
                        thitem.transform.GetChild(3).GetComponent<Button>().onClick.AddListener(() => ShowDetails(data));


                    }
                }
            }
        }

    }
    public void ShowDetails(string data)
    {
        detailstext.text = data;
        HistoryDetailsWindow.SetActive(true);
    }
    public void CallWithdrawHistorY() {
       StartCoroutine(WithdrawHistoryList());
    }
    string MaskAccountNumber(string accountNumber)
    {
        if (accountNumber.Length <= 7)
        {
            // If account number is too short, do not mask
            return accountNumber;
        }

        string firstThree = accountNumber.Substring(0, 3);
        string lastFour = accountNumber.Substring(accountNumber.Length - 4);
        string maskedMiddle = new string('X', accountNumber.Length - 7);

        return firstThree + maskedMiddle + lastFour;
    }
    public IEnumerator WithdrawHistoryList()
    {
        Debug.Log("Withdraw History Called");
        MyExtension.ClearChildren(withdrawhistorylistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        string url = StaticStrings.baseURL + "api/player/wthhistory";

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
                if (jsonNode["gamedata"].Count < 1)
                {
                    NoDataFund.SetActive(true);
                }
                else
                {
                    NoDataFund.SetActive(false);
                    for (int i = 0; i < jsonNode["gamedata"].Count; i++)
                    {
                        whitem = Instantiate(withdrawhistoryprefab, withdrawhistorylistitemHolder);

                        whitem.transform.GetChild(1).GetComponent<Text>().text = jsonNode["gamedata"][i]["created_at"];
                        whitem.transform.GetChild(2).GetComponent<Text>().text = "₹" + jsonNode["gamedata"][i]["amount"];
                        string status;
                        if (jsonNode["gamedata"][i]["status"] == "0")
                        {
                            status = "Processing";
                        }
                        else if (jsonNode["gamedata"][i]["status"] == "1")
                        {
                            status = "Success";
                        }
                        else
                        {
                            status = "Failed";
                        }

                        string data = "Date: " + jsonNode["gamedata"][i]["created_at"] + "\nAmount: " + "₹" + jsonNode["gamedata"][i]["amount"] + "\n Trsaction ID: " + jsonNode["gamedata"][i]["transaction_id"] + "\n Status: " + status +"\n Payment Method: "+ jsonNode["gamedata"][i]["payment_method"] + "\n Id/Number: "+ jsonNode["gamedata"][i]["account_number"];
                        whitem.transform.GetChild(3).GetComponent<Button>().onClick.AddListener(() => ShowDetails(data));

                    }
                }
            }
        }

    }
}
