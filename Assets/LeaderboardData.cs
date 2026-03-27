using AssemblyCSharp;
using SimpleJSON;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class LeaderboardData : MonoBehaviour
{
    public Text rank;
    public Text coins;
    public Text name;
    public Text firstpname, secondpname, thriedpname;
    public TMP_Text firstwon, secoundwon, thiredwon;
    public Image fimage, simage, timage;
    public GameObject profileImage;
    public GameObject background;
    public GameObject leaderboardItem;
    public GameObject parentObject;
    public List<Sprite> avatars;

    private string cacheDirectory;
    private string cacheDataFile;

    void Start()
    {
        cacheDirectory = Path.Combine(Application.persistentDataPath, "LeaderboardCache");
        cacheDataFile = Path.Combine(cacheDirectory, "leaderboardData.json");

        if (!Directory.Exists(cacheDirectory))
        {
            Directory.CreateDirectory(cacheDirectory);
        }
        StartCoroutine(Leaderboardlist());
    }

    public IEnumerator Leaderboardlist()
    {
        string url = StaticStrings.baseURL + "api/player/leaderboard";
        using (UnityWebRequest handshake = UnityWebRequest.Get(url))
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
                string newLeaderboardData = jsonNode["leaderboard"].ToString();
                string cachedLeaderboardData = File.Exists(cacheDataFile) ? File.ReadAllText(cacheDataFile) : "";

                if (newLeaderboardData == cachedLeaderboardData)
                {
                    Debug.Log("No new leaderboard data, using cached data");
                    yield break;
                }
                File.WriteAllText(cacheDataFile, newLeaderboardData);

                Debug.Log("Updating leaderboard with new data");
                foreach (Transform child in parentObject.transform)
                {
                    Destroy(child.gameObject);
                }

                for (int i = 0; i < jsonNode["leaderboard"].Count; i++)
                {
                    GameObject obj = Instantiate(leaderboardItem, parentObject.transform);
                    obj.transform.GetChild(2).GetComponent<Text>().text = "Rank - " + (i + 1).ToString();
                    obj.transform.GetChild(1).GetComponent<Text>().text = jsonNode["leaderboard"][i]["username"];
                    obj.transform.GetChild(4).GetComponent<Text>().text = "Won ₹" + jsonNode["leaderboard"][i]["game_win_amount"];
                    obj.transform.GetChild(3).GetComponent<Text>().text = "" + jsonNode["leaderboard"][i]["GamePlayed"];

                    if (i == 0)
                    {
                        firstpname.text = jsonNode["leaderboard"][i]["username"];
                        firstwon.text = jsonNode["leaderboard"][i]["game_win_amount"];
                    }
                    if (i == 1)
                    {
                        secondpname.text = jsonNode["leaderboard"][i]["username"];
                        secoundwon.text = jsonNode["leaderboard"][i]["game_win_amount"];
                    }
                    if (i == 2)
                    {
                        thriedpname.text = jsonNode["leaderboard"][i]["username"];
                        thiredwon.text = jsonNode["leaderboard"][i]["game_win_amount"];
                    }

                    if (jsonNode["leaderboard"][i]["photo"] == null)
                    {
                        obj.transform.GetChild(0).GetComponent<Image>().sprite = avatars[Random.Range(0, avatars.Count - 1)];
                    }
                    else
                    {
                        string mediaUrl = jsonNode["leaderboard"][i]["photo"];
                        UnityWebRequest request = UnityWebRequestTexture.GetTexture(mediaUrl);
                        yield return request.SendWebRequest();

                        if (request.isNetworkError || request.isHttpError)
                        {
                            Debug.Log(request.error);
                        }
                        else
                        {
                            Texture2D tex = ((DownloadHandlerTexture)request.downloadHandler).texture;
                            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                            obj.transform.GetChild(0).GetChild(0).GetChild(0).GetComponent<Image>().overrideSprite = sprite;
                            if (i == 0) fimage.sprite = sprite;
                            if (i == 1) simage.sprite = sprite;
                            if (i == 2) timage.sprite = sprite;
                        }
                    }
                }
            }
        }
    }
}
