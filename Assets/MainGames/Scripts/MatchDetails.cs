using AssemblyCSharp;
using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class MatchDetails : MonoBehaviour
{
    // Start is called before the first frame update
    public Text starttime, endtime, resulttime, totalspots, joined,playbuttontext,chancesused,dialofentryfee;
    public GameObject PlayButton,PlayAgainButton;
    public int status_league,league_entry;
    public GameObject cricketlistitemprefab, ranklistitemprefab;
    public Transform cricketlistitemHolder, ranklistitemHolder;

    private GameObject ritem,rankitem;
    private string lid;
    void Start()
    {
        GameManager.Instance.isLeague = true;
       
    }
    public void Rank()
    {
        StartCoroutine(LeagueprizeRank(lid));
    }
    public void Pool()
    {
        StartCoroutine(LeagueprizePool(lid));
    }
    public void getLeagueDetails(Text leagueid)
    {
        lid = leagueid.text;
          GameManager.Instance.league_id = lid;
        StartCoroutine(LeagueDetails(leagueid.text));
    }
    public IEnumerator LeagueDetails(string leagueid)
    {
       
        WWWForm form = new WWWForm();
        form.AddField("matchid", leagueid);
       
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        string url = StaticStrings.baseURL + "api/player/getleaguedetails";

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

                for (int i = 0; i < jsonNode["leaguedetails"].Count; i++)
                {
                    starttime.text = jsonNode["leaguedetails"][i]["start_time"];
                    endtime.text = jsonNode["leaguedetails"][i]["end_time"];
                    resulttime.text = jsonNode["leaguedetails"][i]["result_time"];
                    totalspots.text = jsonNode["leaguedetails"][i]["total_spots"];
                    joined.text = jsonNode["leaguedetails"][i]["joined"];
                    league_entry= jsonNode["leaguedetails"][i]["entry_fee"];
                    GameManager.Instance.payoutCoins = league_entry;
                    dialofentryfee.text = "₹ " + league_entry;
                    GameManager.Instance.Leagueprizepool= jsonNode["leaguedetails"][i]["prizepool"];
                    GameManager.Instance.leagechances = jsonNode["leaguedetails"][i]["total_chances"];
                    status_league = jsonNode["leaguedetails"][i]["status"];
                  
                }


                StartCoroutine(LeagueprizePool(leagueid));
                StartCoroutine(LeagueprizeRank(leagueid));



            }
        }

    }
    public IEnumerator LeagueprizePool(string leagueid)
    {
         MyExtension.ClearChildren(cricketlistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("matchid", leagueid);

        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        string url = StaticStrings.baseURL + "api/player/getleaguepool";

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
                
                for (int i = 0; i < jsonNode["leaguepool"].Count; i++)
                {
                    ritem = Instantiate(cricketlistitemprefab, cricketlistitemHolder);
                    if (jsonNode["leaguepool"][i]["rank_from"] == jsonNode["leaguepool"][i]["rank_to"])
                    {
                        ritem.transform.GetChild(0).GetComponent<Text>().text = "Rank " + jsonNode["leaguepool"][i]["rank_from"];
                    }
                    else
                    {
                        ritem.transform.GetChild(0).GetComponent<Text>().text = "Rank "+jsonNode["leaguepool"][i]["rank_from"]+ " To "+ jsonNode["leaguepool"][i]["rank_to"];
                    }
                    ritem.transform.GetChild(1).GetComponent<Text>().text = "₹ " + jsonNode["leaguepool"][i]["prize_amount"];
                }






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
    public IEnumerator LeagueprizeRank(string leagueid)
    {
        MyExtension.ClearChildren(ranklistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("matchid", leagueid);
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
                List<string> botList = new List<string>();
                List<int> botAvatarList = new List<int>();
                List<int> botChanceList = new List<int>();
                for (int i = 0; i < jsonNode["leagueleaderboard"].Count; i++)
                {
                    if (jsonNode["leagueleaderboard"][i]["is_bot"] == 1)
                    {
                        botList.Add(jsonNode["leagueleaderboard"][i]["player_name"].Value);
                        botAvatarList.Add(ExtractNumber(jsonNode["leagueleaderboard"][i]["pic_url"].Value));
                        botChanceList.Add(int.Parse(jsonNode["leagueleaderboard"][i]["chances_used"].Value));
                    }
                    GameObject rankitem = Instantiate(ranklistitemprefab, ranklistitemHolder);
                    if (jsonNode["leagueleaderboard"][i]["player_id"] != PlayerPrefs.GetString("PID"))
                    {
                       
                        rankitem.GetComponent<Image>().color = Color.white;
                    }
                    else
                    {
                        if (status_league == 1 && jsonNode["leagueleaderboard"][i]["chances_used"] < GameManager.Instance.leagechances)
                        {
                            if (jsonNode["leagueleaderboard"][i]["chances_used"] == 0)
                            {
                                PlayButton.SetActive(true);
                                PlayAgainButton.SetActive(false);
                              
                                GameManager.Instance.isLeagefirstgame = true;
                            }
                            else
                            {
                                PlayButton.SetActive(false);
                                PlayAgainButton.SetActive(true);
                                GameManager.Instance.isLeagefirstgame = false;
                              
                                
                            }
                           
                        }
                        else
                        {
                            PlayButton.SetActive(false);
                            PlayAgainButton.SetActive(false);
                        }
                        chancesused.text = jsonNode["leagueleaderboard"][i]["chances_used"] + "/" + GameManager.Instance.leagechances;
                        Debug.Log("Total Chance" + GameManager.Instance.leagechances);
                        Debug.Log("Chances Used" + jsonNode["leagueleaderboard"][i]["chances_used"]);
                    }

                    if (i < 3)
                    {
                        rankitem.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
                    }

                    // Use a local reference to the current rank item for the coroutine
                    GameObject currentRankItem = rankitem;
                    StartCoroutine(LoadPro_pic(jsonNode["leagueleaderboard"][i]["pic_url"], (sprite) =>
                    {
                        currentRankItem.transform.GetChild(0).GetComponent<Image>().sprite = sprite;
                    }));

                    rankitem.transform.GetChild(2).GetComponent<Text>().text = "";
                    rankitem.transform.GetChild(1).GetComponent<Text>().text = jsonNode["leagueleaderboard"][i]["player_name"];
                    rankitem.transform.GetChild(4).GetComponent<Text>().text = "";
                    rankitem.transform.GetChild(3).GetComponent<Text>().text = jsonNode["leagueleaderboard"][i]["points"];
                    rankitem.transform.GetChild(4).GetComponent<Text>().text = "#" + (i + 1);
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

    // Update is called once per frame
    void Update()
    {
        
    }
}

