using AssemblyCSharp;
using SimpleJSON;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class MyProfileController : MonoBehaviour
{
    public Text totalmatch, wonmatch, moneyearned;
    public TMP_Text playername, playernumber, playerrank;
    public Image PlayerAvtar;

    void Start()
    {
        StartCoroutine(Details());
    }

    // ---------- Helpers ----------
    int ToInt(JSONNode n, int fallback = 0)
    {
        if (n == null || n.IsNull) return fallback;
        int v;
        return int.TryParse(n.Value, out v) ? v : n.AsInt;
    }
    string ToStr(JSONNode n, string fallback = "")
    {
        return (n == null || n.IsNull) ? fallback : n.Value;
    }

    public IEnumerator Details()
    {
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));

        string url = StaticStrings.baseURL + "api/player/details";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error);
                yield break;
            }

            JSONNode root = null;
            try
            {
                root = JSON.Parse(handshake.downloadHandler.text);
            }
            catch
            {
                Debug.LogError("Failed to parse JSON for profile details.");
                yield break;
            }

            if (root == null || root["message"].Value != "All Details Fetched Successfully")
            {
                Debug.LogError("Unexpected response or message missing.");
                yield break;
            }

            // Handle playerdata as array OR single object
            JSONNode pdNode = root["playerdata"];
            if (pdNode == null || pdNode.IsNull)
            {
                Debug.LogError("playerdata missing.");
                yield break;
            }
            JSONNode playerData = pdNode.IsArray ? pdNode[0] : pdNode;
            if (playerData == null || playerData.Count == 0)
            {
                Debug.LogError("playerdata empty.");
                yield break;
            }

            // ----- Read fields safely -----
            string uname = ToStr(playerData["username"]);
            string uphone = ToStr(playerData["userphone"]);
            string photoUrl = ToStr(playerData["photo"]);
            string rankStr = ToStr(playerData["rank"], ToStr(playerData["user_rank"], "0")); // fallback

            int gamePlayed = ToInt(playerData["GamePlayed"]);
            int twoPlayWin = ToInt(playerData["twoPlayWin"]);
            int fourPlayWin = ToInt(playerData["FourPlayWin"]);
            int winsTotal = twoPlayWin + fourPlayWin;
            int gameWinAmount = ToInt(playerData["game_win_amount"]);

            // ----- Bind to UI -----
            if (moneyearned) moneyearned.text = gameWinAmount.ToString();
            if (playername) playername.text = uname;
            if (playernumber) playernumber.text = string.IsNullOrEmpty(uphone) ? "" : "+91 " + uphone;
            if (totalmatch) totalmatch.text = gamePlayed.ToString();
            if (wonmatch) wonmatch.text = winsTotal.ToString();
            if (playerrank) playerrank.text = "Rank: " + rankStr;

            // ----- Avatar logic -----
            // 1) If GameManager already has avatar, use it
            if (GameManager.Instance != null && GameManager.Instance.avatarMy != null)
            {
                PlayerAvtar.sprite = GameManager.Instance.avatarMy;
            }
            else
            {
                // 2) Try PlayerPrefs pic_url
                string cached = PlayerPrefs.GetString("pic_url", "");
                if (!string.IsNullOrEmpty(cached) && cached.Length > 12)
                {
                    StartCoroutine(LoadPro_pic(cached));
                }
                else if (!string.IsNullOrEmpty(photoUrl) && photoUrl != "null")
                {
                    // 3) Fallback to server photo from playerData
                    StartCoroutine(LoadPro_pic(photoUrl));
                }
            }
        }
    }

    public IEnumerator LoadPro_pic(string url)
    {
        if (string.IsNullOrEmpty(url))
            yield break;

        using (UnityWebRequest handshake = UnityWebRequestTexture.GetTexture(url))
        {
            yield return handshake.SendWebRequest();

            if (handshake.isHttpError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error);
            }
            else
            {
                Texture2D tex = DownloadHandlerTexture.GetContent(handshake);
                if (tex != null)
                {
                    Sprite pic = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                    if (pic != null)
                    {
                        if (GameManager.Instance != null) GameManager.Instance.avatarMy = pic;
                        if (PlayerAvtar) PlayerAvtar.sprite = pic;
                    }
                }
            }
        }
    }

    public void OnOpenWebView(string pageToOpen)
    {
        if (!string.IsNullOrEmpty(pageToOpen))
            Application.OpenURL(pageToOpen);
    }
}
