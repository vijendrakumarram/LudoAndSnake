using AssemblyCSharp;
using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class TournamentDetails : MonoBehaviour
{
    public Text tournament_id, start_time, end_time, result_time, prizepool, entryfee, joined,list_title;
    public GameObject listitemprefab;
    public Transform listitemHolder;
   

    
  
    private GameObject item;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void Awake()
    {
       
    }
    public void GetDetailsShow(string mid)
    {
        StartCoroutine(GetDetails(mid));
        GetPrizepool();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void GetPrizepool() {
        StartCoroutine(GetPrizepoolList());
      
    }
    public void TLeaderboard()
    {
        StartCoroutine(GetLeaderBoard());
    }
    public IEnumerator GetDetails(string mid)
    {
        Debug.Log("Get League Details Called"+ mid);
        MyExtension.ClearChildren(listitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("matchid", mid);
        form.AddField("playerid", PlayerPrefs.GetString("PID"));

        string url = StaticStrings.baseURL + "api/player/getleaguedetails";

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
                var leagueDetails = jsonNode["leaguedetails"][0]; // Access the first element in the array

                Debug.Log("League ID: " + leagueDetails["league_id"].Value);

                tournament_id.text = "Tournament #ID: " + leagueDetails["league_id"].Value;
                start_time.text = "Start Time: " + leagueDetails["start_time"];
                end_time.text = "End Time: " + leagueDetails["end_time"];
                result_time.text = "Result Time: " + leagueDetails["result_time"];
                prizepool.text = "Prizepool: " + leagueDetails["prizepool"];
                entryfee.text = "Entry: " + leagueDetails["entry_fee"];
                joined.text = "Joined: " + leagueDetails["joined"] + " / " + leagueDetails["total_spots"];
            }
        }
    }

    public IEnumerator GetPrizepoolList()
    {
        MyExtension.ClearChildren(listitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("matchid", PlayerPrefs.GetString("MID"));
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
       
        string url = StaticStrings.baseURL + "api/player/getleaguepool";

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

               

                for (int i = 0; i < jsonNode["leaguepool"].Count; i++)
                {
                    Debug.Log("-->" + jsonNode["leaguepool"][i]["entry_fee"]);
                    GameObject ritem = Instantiate(listitemprefab, listitemHolder);
                    string data1 = "";
                    if(jsonNode["leaguepool"][i]["rank_from"].Value== jsonNode["leaguepool"][i]["rank_to"].Value)
                    {
                        data1 = "# Rank" + jsonNode["leaguepool"][i]["rank_from"];
                    }
                    else
                    {
                        data1 = "# Rank" + jsonNode["leaguepool"][i]["rank_from"] +" to "+ jsonNode["leaguepool"][i]["rank_to"];
                    }
                    string data2 = " Prize: " + jsonNode["leaguepool"][i]["prize_amount"];
                    ritem.transform.GetChild(0).GetComponent<Text>().text = data1;
                    ritem.transform.GetChild(1).GetComponent<Text>().text = data2;

                }
            }
        }
    }
    public IEnumerator GetLeaderBoard()
    {
        MyExtension.ClearChildren(listitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("matchid", PlayerPrefs.GetString("MID"));
        form.AddField("playerid", PlayerPrefs.GetString("PID"));

        string url = StaticStrings.baseURL + "api/player/getleagueusers";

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



                for (int i = 0; i < jsonNode["leagueleaderboard"].Count; i++)
                {
                    Debug.Log("-->" + jsonNode["leagueleaderboard"][i]["entry_fee"]);
                    GameObject ritem = Instantiate(listitemprefab, listitemHolder);
                    string data1 = $"Rank #{i + 1}  {jsonNode["leagueleaderboard"][i]["player_name"]}";

                    string data2 ="Score: " + jsonNode["leagueleaderboard"][i]["points"];
                    ritem.transform.GetChild(0).GetComponent<Text>().text = data1;
                    ritem.transform.GetChild(1).GetComponent<Text>().text = data2;

                }
            }
        }
    }
    
}
