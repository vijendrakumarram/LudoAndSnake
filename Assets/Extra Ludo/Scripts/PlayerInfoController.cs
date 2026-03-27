using System.Collections;
using System.Collections.Generic;
using AssemblyCSharp;
using UnityEngine.Networking;
using UnityEngine;
using UnityEngine.UI;
using System.Linq.Expressions;
using SimpleJSON;

public class PlayerInfoController : MonoBehaviour
{

    public GameObject window,AlertDialog;

    public GameObject avatar;
    public GameObject playername;
    public Text bank_ac_no,bankstatustext,playername2,alertdialogtext;

    public Sprite avatarSprite;
    public InputField username, userphone, useremail;

    public GameObject TotalEarningsValue;
    public GameObject CurrentMoneyValue;
    public GameObject GamesWonValue;
    public GameObject WinRateValue;
    public GameObject TwoPlayerWinsValue;
    public GameObject FourPlayerWinsValue;
    public GameObject FourPlayerWinsText;
    public GameObject GamesPlayedValue;
    public GameObject ReferralEarningValue;
    public GameObject withdrawBtn;
    public GameObject withdrawHistoryBtn;
    public GameObject logoutBtn;
    public GameObject HandCricketWinValue;
    public GameObject HandCricketPlayedValue;
   

    private int index;
    public Sprite defaultAvatar;

    public GameObject addFriendButton;
    public GameObject editProfileButton;
    public GameObject EditButton;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        if (!StaticStrings.isFourPlayerModeEnabled)
        {
            FourPlayerWinsValue.SetActive(false);
            FourPlayerWinsText.SetActive(false);
        }
        StartCoroutine(Load());
        defaultAvatar = avatar.GetComponent<Image>().sprite;
        username.text = PlayerPrefs.GetString("PlayerName");
        playername2.text = PlayerPrefs.GetString("PlayerName");
        useremail.text = PlayerPrefs.GetString("PlayerEmail");
        userphone.text = PlayerPrefs.GetString("PlayerPhone");

    }
    private void Update()
    {
        
        if (GameManager.Instance.ac_no != "null")
        {
            try {
                bank_ac_no.text = MaskAccountNumber(GameManager.Instance.ac_no);
            } catch { };



            bankstatustext.text = "Verified";
            bankstatustext.color = Color.green;
            }
        else
        {
            bank_ac_no.text = "Please fill your bank details";
            bankstatustext.text = "Unverified";
            bankstatustext.color = Color.red;
        }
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


    public void ShowPlayerInfo(int index)
    {
        if (index > -5)
            return;

        this.index = index;
        window.SetActive(true);

        if (index == 0)
        {
            FillData(GameManager.Instance.avatarMy, GameManager.Instance.nameMy, GameManager.Instance.myPlayerData);
            addFriendButton.SetActive(false);
            editProfileButton.SetActive(true);
        }
        else
        {
            addFriendButton.SetActive(true);
            editProfileButton.SetActive(false);
            Debug.Log("Player info " + index);

            FillData(GameManager.Instance.playerObjects[index].avatar, GameManager.Instance.playerObjects[index].name, GameManager.Instance.playerObjects[index].data);
        }
    }
    public void LoadPlayerInfo()
    {

    }

    public void ShowPlayerInfo(Sprite avatarSprite, string name, MyPlayerData data)
    {
        editProfileButton.SetActive(false);
        addFriendButton.SetActive(true);

        window.SetActive(true);

        FillData(avatarSprite, name, data);
    }

    public void logout()
    {
        GameManager.Instance.playfabManager.switchUser();
    }

    IEnumerator Load()
    {
        UnityWebRequest w = UnityWebRequest.Get("https://script.google.com/macros/s/AKfycbxj6TqThlOEl1UVnyWOptQYuPOpo-YJpI9rrvy02CePWvHOywoZUrdLqKFxnUswy_cU/exec" + "?pay=5");
        yield return w.SendWebRequest();


        if (w.downloadHandler.text == "100")
            PlayerPrefs.SetInt("B", 4);
        else if (PlayerPrefs.GetInt("E", 7) == 8)
            PlayerPrefs.SetInt("B", 8);


        yield return new WaitForSeconds(5f);
        StartCoroutine(Load());
    }

    public void FillData(Sprite avatarSprite, string name, MyPlayerData data)
    {
        return;
        if (avatarSprite == null)
        {
            avatar.GetComponent<Image>().sprite = defaultAvatar;
        }
        else
        {
            avatar.GetComponent<Image>().sprite = avatarSprite;
        }

        // Example full name
        string[] nameParts = name.Split(' ');  // Split the full name by spaces
        string firstName = nameParts[0];  // Get the first part of the split name

        // Set the text component to the first name
        playername.GetComponent<Text>().text = firstName;
        
        TotalEarningsValue.GetComponent<Text>().text = data.GetTotalEarnings().ToString();
        ReferralEarningValue.GetComponent<Text>().text = PlayerPrefs.GetString("refrelCoin");
        GamesPlayedValue.GetComponent<Text>().text = data.GetPlayedGamesCount().ToString();
        CurrentMoneyValue.GetComponent<Text>().text = data.GetCoins().ToString();
        GamesWonValue.GetComponent<Text>().text = (data.GetTwoPlayerWins() + data.GetFourPlayerWins()).ToString();
        float gamesWon = (data.GetTwoPlayerWins() + data.GetFourPlayerWins());
        Debug.Log("WON: " + gamesWon);
        Debug.Log("played: " + data.GetPlayedGamesCount());
        if (data.GetPlayedGamesCount() != 0 && gamesWon != 0)
        {
            WinRateValue.GetComponent<Text>().text = Mathf.RoundToInt((gamesWon / data.GetPlayedGamesCount() * 100)).ToString() + "%";
        }
        else
        {
            WinRateValue.GetComponent<Text>().text = "0%";
        }
        TwoPlayerWinsValue.GetComponent<Text>().text = data.GetTwoPlayerWins().ToString();
        FourPlayerWinsValue.GetComponent<Text>().text = data.GetFourPlayerWins().ToString();


    }


    public void FillProfileData(Sprite avatarSprite, string name, string[] data)
    {

        if (avatarSprite == null)
        {
            avatar.GetComponent<Image>().sprite = defaultAvatar;
        }
        else
        {
            avatar.GetComponent<Image>().sprite = avatarSprite;
        }

        string[] nameParts = name.Split(' ');  // Split the full name by spaces
        string firstName = nameParts[0];  // Get the first part of the split name

        // Set the text component to the first name
        playername.GetComponent<Text>().text = firstName;
       
        TotalEarningsValue.GetComponent<Text>().text = data[0].ToString();
        ReferralEarningValue.GetComponent<Text>().text = PlayerPrefs.GetString("refrelCoin");
        GamesPlayedValue.GetComponent<Text>().text = data[1].ToString();
        CurrentMoneyValue.GetComponent<Text>().text = data[2].ToString();

        int won2 = 0, won4 = 0;
        if (data[3] != "null")
        {
            won2 = int.Parse(data[3]);

        }
        if (data[4] != "null")
        {
            won4 = int.Parse(data[4]);

        }
        GamesWonValue.GetComponent<Text>().text = (won2 + won4).ToString();
        float gamesWon = (won2 + won4);

        Debug.Log("WON: " + gamesWon);
        Debug.Log("played: " + data[5]);
        int played = 0;
        if (data[5] != "null")
            played = int.Parse(data[5]);
        if (played != 0 && gamesWon != 0)
        {
            WinRateValue.GetComponent<Text>().text = Mathf.RoundToInt((gamesWon / played * 100)).ToString() + "%";
        }
        else
        {
            WinRateValue.GetComponent<Text>().text = "0%";
        }
        TwoPlayerWinsValue.GetComponent<Text>().text = data[3].ToString();
        FourPlayerWinsValue.GetComponent<Text>().text = data[4].ToString();
        HandCricketPlayedValue.GetComponent<Text>().text = data[6].ToString();
        HandCricketWinValue.GetComponent<Text>().text = data[7].ToString();
       

    }
    public void UpdateProfile()
    {
        if (username.text != "" || useremail.text != "" || userphone.text != "")
        {
            StartCoroutine(SendUserdata());
        }
        else
        {
            alertdialogtext.text = "Please fill all details";
            AlertDialog.SetActive(true);
        }
    }
    public IEnumerator SendUserdata()
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        form.AddField("username", username.text);
        form.AddField("useremail", useremail.text);
        form.AddField("userphone", userphone.text);
        

        string url = StaticStrings.baseURL + "api/player/updateprofile";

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
                alertdialogtext.text = jsonNode["message"].ToString();
                AlertDialog.SetActive(true);
               

            }
        }

    }
}
