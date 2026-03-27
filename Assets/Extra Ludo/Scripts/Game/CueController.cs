using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;

public class CueController : MonoBehaviourPunCallbacks, IOnEventCallback
{
    [HideInInspector]
    public bool isServer;

    public GameObject youWonMessage;
    private bool canShowControllers = true;
    public GameObject prizeText;
    private AudioSource[] audioSources;
    public GameObject audioController;
    public GameObject invitiationDialog;
    public GameObject chatButton;
    public GameControllerScript gameControllerScript;

    void Start()
    {
        gameControllerScript = GameObject.Find("GameController").GetComponent<GameControllerScript>();

        if (GameManager.Instance.offlineMode)
        {
            chatButton.SetActive(false);
        }

        if (!GameManager.Instance.offlineMode)
            //GameManager.Instance.playfabManager.addCoinsRequest(-GameManager.Instance.payoutCoins);

            GameManager.Instance.audioSources = audioController.GetComponents<AudioSource>();
        audioSources = GetComponents<AudioSource>();

        GameManager.Instance.iWon = false;
        GameManager.Instance.iLost = false;
        GameManager.Instance.iDraw = false;

        setPrizeText();

        GameManager.Instance.cueController = this;

        isServer = PhotonNetwork.IsMasterClient;
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            RaiseEvent(151, 1);
            Debug.Log("Application paused");
        }
        else
        {
            RaiseEvent(152, 1);
            Debug.Log("Application resumed");
        }
    }

    private void setPrizeText()
    {
        int prizeCoins = GameManager.Instance.payoutCoins * 2;

        if (prizeCoins >= 1000)
        {
            if (prizeCoins >= 1000000)
                prizeText.GetComponent<Text>().text = (prizeCoins / 1000000.0f).ToString("0.#") + "M";
            else
                prizeText.GetComponent<Text>().text = (prizeCoins / 1000.0f).ToString("0.#") + "k";
        }
        else
        {
            prizeText.GetComponent<Text>().text = prizeCoins.ToString();
        }

        if (GameManager.Instance.offlineMode)
        {
            prizeText.GetComponent<Text>().text = "Practice";
        }
    }

    void OnEnable()
    {
        PhotonNetwork.AddCallbackTarget(this);
    }

    void OnDisable()
    {
        PhotonNetwork.RemoveCallbackTarget(this);
    }

    public void OnEvent(EventData photonEvent)
    {
        byte eventCode = photonEvent.Code;

        switch (eventCode)
        {
            case 19:
                ShowWinMessage(false);
                break;
            case 20:
                ShowWinMessage(true);
                break;
            case 21:
                ShowDrawMessage();
                break;
            case 151:
                GameManager.Instance.opponentActive = false;
                GameManager.Instance.stopTimer = true;
                gameControllerScript.showMessage("Waiting for opponent...");
                break;
            case 152:
                GameManager.Instance.opponentActive = true;
                GameManager.Instance.stopTimer = false;
                break;
        }
    }

    public void setOpponentTurn()
    {
        isServer = false;
        gameControllerScript.resetTimers(2, true);
        GameManager.Instance.miniGame.setOpponentTurn();
    }

    public void setMyTurn()
    {
        GameManager.Instance.myTurnDone = false;
        isServer = true;
        gameControllerScript.resetTimers(1, true);
        GameManager.Instance.miniGame.setMyTurn();
    }

    public void checkShot()
    {
        if (GameManager.Instance.iWon)
        {
            IWon();
        }
        else if (GameManager.Instance.iLost)
        {
            ILost();
        }
    }

    public void IWon()
    {
        GameManager.Instance.iWon = true;
        HideAllControllers();
        GameManager.Instance.audioSources[3].Play();
        youWonMessage.SetActive(true);
        youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        RaiseEvent(19, null);
    }

    public void Draw()
    {
        GameManager.Instance.iDraw = true;
        HideAllControllers();
        GameManager.Instance.audioSources[3].Play();
        youWonMessage.SetActive(true);
        youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        RaiseEvent(21, null);
    }

    public void ILost()
    {
        GameManager.Instance.iWon = false;
        HideAllControllers();
        GameManager.Instance.audioSources[3].Play();
        youWonMessage.SetActive(true);
        youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        RaiseEvent(20, null);
    }

    public void setTurnOffline(bool showTurnMessage)
    {
        if (showTurnMessage)
        {
            Debug.Log("Offline turn set");
        }
    }

    private void ShowWinMessage(bool won)
    {
        HideAllControllers();
        GameManager.Instance.audioSources[3].Play();
        youWonMessage.SetActive(true);
        youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        GameManager.Instance.iWon = won;
    }

    private void ShowDrawMessage()
    {
        HideAllControllers();
        GameManager.Instance.audioSources[3].Play();
        youWonMessage.SetActive(true);
        youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        GameManager.Instance.iDraw = true;
    }

    private void RaiseEvent(byte eventCode, object content)
    {
        PhotonNetwork.RaiseEvent(eventCode, content, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendReliable);
    }

    private void HideAllControllers()
    {
        if (canShowControllers)
        {
            Debug.Log("Hiding all controllers");
        }
    }
}
