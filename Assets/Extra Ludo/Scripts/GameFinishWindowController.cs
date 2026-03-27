using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SimpleJSON;
using UnityEngine.Networking;
using AssemblyCSharp;
using Photon.Pun;
using Photon.Realtime;

public class GameFinishWindowController : MonoBehaviourPunCallbacks
{
    public GameObject Window;
    public GameObject[] AvatarsMain;
    public GameObject[] AvatarsImage;
    public GameObject[] Names;
    public GameObject[] Backgrounds;
    public GameObject[] PrizeMainObjects;
    public GameObject[] prizeText;
    public GameObject[] placeIndicators;
    public bool WonApicalled = false;
    private string Wintype = "twoplayerwin";
    private int WinM = 0;
    string status = "";
    int finalamount;

    void Start()
    {
        finalamount = GameManager.Instance.previousamount;
        foreach (var avatar in AvatarsMain)
        {
            avatar.SetActive(false);
        }
    }

    public void showWindow(List<PlayerObject> playersFinished, List<PlayerObject> otherPlayers, int firstPlacePrize, int secondPlacePrize, List<PlayerObject> playerObjects)
    {
        finalamount = GameManager.Instance.previousamount;
        if (secondPlacePrize == 0)
        {
            //PrizeMainObjects[1].SetActive(false);
        }

        if (GameManager.Instance.isLeague)
        {
            prizeText[0].GetComponent<Text>().text = "0";
            prizeText[1].GetComponent<Text>().text = "0";
        }
        else
        {
            prizeText[0].GetComponent<Text>().text = firstPlacePrize.ToString();
            prizeText[1].GetComponent<Text>().text = secondPlacePrize.ToString();
        }

        Window.SetActive(true);
        for (int i = 0; i < playersFinished.Count; i++)
        {
            AvatarsMain[i].SetActive(true);
            AvatarsImage[i].GetComponent<Image>().sprite = playersFinished[i].avatar;
            Names[i].GetComponent<Text>().text = playersFinished[i].name;

            if (playersFinished[i].id.Equals(PhotonNetwork.NickName.Split('|')[1]))
            {
                Backgrounds[i].SetActive(true);
            }
        }

        int counter = 0;
        for (int i = playersFinished.Count; i < playersFinished.Count + otherPlayers.Count; i++)
        {
            AvatarsMain[i].SetActive(true);
            AvatarsImage[i].GetComponent<Image>().sprite = otherPlayers[counter].avatar;
            Names[i].GetComponent<Text>().text = otherPlayers[counter].name;

            if (otherPlayers[counter].id.Equals(PhotonNetwork.NickName.Split('|')[1]))
            {
                Backgrounds[i].SetActive(true);
            }

            if (otherPlayers.Count > 1)
                placeIndicators[i].SetActive(false);
            counter++;
        }

        status = "win";
        WinM = PlayerPrefs.GetInt("WINAMT");
        if (Names[0].GetComponent<Text>().text != GameManager.Instance.nameMy)
        {
            WinM = 0;
            status = "loss";
            if (GameManager.Instance.isTournament)
            {
                FindAnyObjectByType<GameGUIController>().GameFinishTitle.text = "Game Finished, wait for Result to out";
            }
            else
            {
                FindAnyObjectByType<GameGUIController>().GameFinishTitle.text = "You Loss this Match!";
            }

            Debug.Log(status);
        }
        else
        {
            if (!GameManager.Instance.WonApicalled && !GameManager.Instance.isTournament)
            {
                StartCoroutine(WinAmount(WinM, true));
            }
            status = "win";
            if (GameManager.Instance.isTournament)
            {
                FindAnyObjectByType<GameGUIController>().GameFinishTitle.text = "Game Finished, wait for Result to out";
            }
            else
            {
                FindAnyObjectByType<GameGUIController>().GameFinishTitle.text = "You Win this Match!";
            }

            Debug.Log(status);
        }
       
        if (GameManager.Instance.OpponentLeft)
        {
            status = "win";
            WinM = PlayerPrefs.GetInt("WINAMT");
            FindAnyObjectByType<GameGUIController>().GameFinishTitle.text = "Opponent Left So You Win this Match!";
        }
        if (!GameManager.Instance.Historycalled && !GameManager.Instance.isTournament)
        {
            StartCoroutine(History());
        }

    }

    public IEnumerator History()
    {


        if (WinM == 0)
        {
            finalamount = finalamount - GameManager.Instance.payoutCoins;
        }
        else
        {
            finalamount = finalamount - GameManager.Instance.payoutCoins;
            finalamount = finalamount + WinM;
        }
        int totalwinamount = WinM + GameManager.Instance.payoutCoins;
        Debug.Log("Final Amount" + finalamount);
        GameManager.Instance.Historycalled = true;
        string seat = GameManager.Instance.type == MyGameType.TwoPlayer ? "2" : "4";
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("status", status);
        form.AddField("bid_amount", GameManager.Instance.isLeague ? "0" : GameManager.Instance.payoutCoins.ToString());

        form.AddField("Win_amount", GameManager.Instance.isLeague ? "0" : totalwinamount.ToString());
        form.AddField("loss_amount", GameManager.Instance.isLeague ? "0" : GameManager.Instance.payoutCoins.ToString());

        form.AddField("seat_limit", seat);
        form.AddField("oppo1", GameManager.Instance.Name1);
        form.AddField("oppo2", GameManager.Instance.Name2);
        form.AddField("oppo3", GameManager.Instance.Name3);
        form.AddField("finalamount", finalamount);
        string gameName = GameManager.Instance.isSankenLadder ? "Snake & Ladder" :
                   (GameManager.Instance.classicMode ? "Ludo Classic" : "Ludo Timer");

        if (GameManager.Instance.isTournament)
        {
            gameName += " Tournament";
        }

        form.AddField("game_name", gameName);

        using (UnityWebRequest handshake = UnityWebRequest.Post(StaticStrings.baseURL + "api/player/playerhistory", form))
        {
            yield return handshake.SendWebRequest();
            if (handshake.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(handshake.error);
            }
        }
    }

    private IEnumerator WinAmount(int win, bool status)
    {
        Debug.Log("WinAmount called2");
        GameManager.Instance.WonApicalled = true;
        string entrycoin = GameManager.Instance.payoutCoins.ToString();
        string wincoin = win.ToString();
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("entrycoin", entrycoin);
        form.AddField("winamount", wincoin);
        form.AddField("status", "win");
        form.AddField("wintype", Wintype);

        using (UnityWebRequest handshake = UnityWebRequest.Post(StaticStrings.baseURL + "api/gameplay/status", form))
        {
            yield return handshake.SendWebRequest();
            if (handshake.result != UnityWebRequest.Result.Success)
            {
                Debug.Log("Error");
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "User Win Status Update")
                {
                    Debug.Log("Won Amount added !");
                    PlayerPrefs.SetInt("Coins", int.Parse(jsonNode["totalcoin"].Value));
                    WonApicalled = true;
                }
            }
        }
    }

    public void ResetGame()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
    }

    public override void OnLeftRoom()
    {
        Debug.Log("Left Room. Leaving lobby...");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("Successfully rejoined the lobby.");
    }
}
