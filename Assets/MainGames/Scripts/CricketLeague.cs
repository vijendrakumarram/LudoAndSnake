using AssemblyCSharp;
using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class CricketLeague : MonoBehaviour
{
    public GameObject cricketlistitemprefab;
    public GameObject NodataFound;
    public Transform cricketlistitemHolder;
    public Text LeagueID;
    private GameObject ritem;
    private int type = 0;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(LeagueList(0,2));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpComing(int game)
    {
        type = game;
        StartCoroutine(LeagueList(0, game));
    }
    public void Onging(int game)
    {
        type = game;
        StartCoroutine(LeagueList(1, game));
    }
    public void Finished(int game)
    {
        type = game;
        StartCoroutine(LeagueList(3, game));
    }
    public IEnumerator LeagueList(int status,int game)
    {
        MyExtension.ClearChildren(cricketlistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("status", status);
        form.AddField("game", game);
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        string url = StaticStrings.baseURL + "api/player/getleague";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url,form))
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


                if (jsonNode["leaguelist"].Count < 1)
                {
                    NodataFound.SetActive(true);
                }
                else
                {
                    NodataFound.SetActive(false);
                }



                for (int i = 0; i < jsonNode["leaguelist"].Count; i++)
                {
                    if (jsonNode["leaguelist"][i]["is_joined"] == 0 && jsonNode["leaguelist"][i]["status"] == 3)
                    {

                    }
                    else
                    {
                        Debug.Log("status" + jsonNode["leaguelist"][i]["status"]);
                        ritem = Instantiate(cricketlistitemprefab, cricketlistitemHolder);
                        ritem.transform.GetChild(1).GetComponent<Text>().text = jsonNode["leaguelist"][i]["league_id"];
                     //   ritem.GetComponent<TableData>().SetData(jsonNode["leaguelist"][i]["entry_fee"], 0, 0, "", jsonNode["leaguelist"][i]["league_id"],"","");
                        ritem.transform.GetChild(0).GetChild(0).GetChild(0).GetComponent<Text>().text = "₹ " + jsonNode["leaguelist"][i]["prizepool"];
                        ritem.transform.GetChild(0).GetChild(1).GetChild(0).GetComponent<Text>().text = "₹ " + jsonNode["leaguelist"][i]["entry_fee"];

                        ritem.transform.GetChild(0).GetChild(2).GetChild(0).GetChild(0).GetComponent<Text>().text = "₹ " + jsonNode["leaguelist"][i]["firstprize"];
                        int percentage = (int.Parse(jsonNode["leaguelist"][i]["prizepool"]) / int.Parse(jsonNode["leaguelist"][i]["totalrank"])) * 100;
                        ritem.transform.GetChild(0).GetChild(2).GetChild(1).GetChild(0).GetComponent<Text>().text = jsonNode["leaguelist"][i]["firstprize"] + " %";
                        ritem.transform.GetChild(0).GetChild(2).GetChild(2).GetChild(0).GetComponent<Text>().text = " League Match";

                        if (jsonNode["leaguelist"][i]["joined"] == 0)
                        {
                            ritem.transform.GetChild(0).GetChild(3).GetComponent<ProgressBar>().BarValue = 0;
                        }
                        else
                        {
                            double percentageJoined = 0.0;
                            int totalSpots = int.Parse(jsonNode["leaguelist"][i]["total_spots"]);
                            int joinedCount = int.Parse(jsonNode["leaguelist"][i]["joined"]);

                            if (joinedCount != 0)
                            {
                                percentageJoined = ((double)joinedCount / totalSpots) * 100;
                                percentageJoined = Math.Ceiling(percentageJoined); // Round up
                            }
                            Debug.Log("join%" + percentageJoined);
                            ritem.transform.GetChild(0).GetChild(3).GetComponent<ProgressBar>().BarValue = int.Parse(percentageJoined.ToString());
                        }
                        ritem.transform.GetChild(0).GetChild(4).GetComponent<Text>().text = int.Parse(jsonNode["leaguelist"][i]["total_spots"]) - int.Parse(jsonNode["leaguelist"][i]["joined"]) + " Spots Left";
                        ritem.transform.GetChild(0).GetChild(5).GetComponent<Text>().text = jsonNode["leaguelist"][i]["total_spots"] + " Spots";
                        if (jsonNode["leaguelist"][i]["is_joined"] > 0)
                        {
                            ritem.transform.GetChild(0).GetChild(6).gameObject.SetActive(false);
                            ritem.transform.GetChild(0).GetChild(7).gameObject.SetActive(true);
                        }
                        else
                        {
                            ritem.transform.GetChild(0).GetChild(6).gameObject.SetActive(true);
                            ritem.transform.GetChild(0).GetChild(7).gameObject.SetActive(false);
                        }


                    }
                }
            }
        }

    }
    public void JoinNow()
    {
        StartCoroutine(JoinLeague());
    }
    private IEnumerator JoinLeague()
    {

        WWWForm form = new WWWForm();
        form.AddField("league_id", LeagueID.text);
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("bidamount", PlayerPrefs.GetInt("EN", 0).ToString());
        Debug.Log("Bud amount" + PlayerPrefs.GetInt("EN", 0));
        string url = StaticStrings.baseURL + "api/join/handleague";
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
                    UpComing(type);

                }
            }
        }
    }
}
