using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;
using static BotIntel;
using Newtonsoft.Json.Linq;

public class GameDiceController : MonoBehaviourPun
{
    public Sprite[] diceValueSprites;
    public GameObject arrowObject;
    public GameObject diceValueObject;
    public GameObject diceAnim;
    public bool isMyDice = false;
    public GameObject LudoController;
    public LudoGameController controller;
    public int player = 1;
    private Button button;
    public GameObject notInteractable;

    private PhotonView pv;
    private int diceIndex = 0;
    private int nextSixAppearnce = 0;
    private int steps = 0;
    public int usercurrentwinper;


    List<int> PriorityCheck;
    List<int> UpPriority = new List<int> { 0, 1, 2, 3, 4, 5, 11, 12, 13, 19, 20, 21, 22, 23, 24 };
    List<int> DownPriority = new List<int> { 26, 27, 28, 29, 30, 31, 37, 38, 39, 45, 46, 47, 48, 49, 50 };

    void Awake()
    {
        PriorityCheck = new List<int> { 0, 1, 2, 3, 4, 5, 19, 20, 21, 22, 23, 24, 26, 27, 28, 29, 30, 31, 45, 46, 47, 48, 49, 50 };
        button = GetComponent<Button>();
        controller = LudoController.GetComponent<LudoGameController>();

        button.interactable = false;

        // Assign PhotonView
        pv = GetComponent<PhotonView>();
        if (pv == null)
        {
            Debug.LogError("PhotonView is missing on GameDiceController!");
        }
    }

    void Start()
    {
        nextSixAppearnce = Random.Range(3, 8);

        if (GameManager.Instance.playertotalplayedamount > 0)
        {
            usercurrentwinper = (GameManager.Instance.playertotalwinamount / GameManager.Instance.playertotalplayedamount) * 100;
        }
        else
        {
            usercurrentwinper = 0; // Handle divide by zero case
        }
    }

    public void SetDiceValue()
    {
        diceValueObject.GetComponent<Image>().sprite = diceValueSprites[steps - 1];
        diceValueObject.SetActive(true);
        diceAnim.SetActive(false);
        controller.gUIController.restartTimer();
        button.interactable = false;

        if (isMyDice)
            controller.HighlightPawnsToMove(player, steps);
        if (GameManager.Instance.currentPlayer.isBot)
        {
            controller.HighlightPawnsToMove(player, steps);
        }
    }

    public void EnableShot()
    {

        if (GameManager.Instance.currentPlayer.isBot)
        {
            GameManager.Instance.miniGame.BotTurn(false);
            if (GameManager.Instance.isLocalPLay)
            {
                button.interactable = true;
                GameManager.Instance.MadeLocalMove = false;
            }
            notInteractable.SetActive(false);

        }
        else
        {
            if (PlayerPrefs.GetInt("VIB", 0) == 0)
            {
#if UNITY_ANDROID || UNITY_IOS
                Handheld.Vibrate();
#endif
            }
            controller.gUIController.myTurnSource.Play();
            notInteractable.SetActive(false);

            button.interactable = true;
            arrowObject.SetActive(true);
        }
    }

    public void DisableShot()
    {
        if (!GameManager.Instance.isTournament) { 
        notInteractable.SetActive(true);
        button.interactable = false;
        if (GameManager.Instance.isLocalPLay)
        {
            GameManager.Instance.MadeLocalMove = false;
        }
        arrowObject.SetActive(false);
        }
    }

    public void EnableDiceShadow()
    {
        arrowObject.SetActive(false);
        notInteractable.SetActive(true);
        button.interactable = false;
    }

    public void DisableDiceShadow()
    {
        notInteractable.SetActive(false);
        if (GameManager.Instance.isLocalPLay)
        {
            button.interactable = true;
            GameManager.Instance.MadeLocalMove = false;
        }
    }

    public void RollDice()
    {
        if (GameManager.Instance.isLocalPLay && !isMyDice)
            return;

        if (isMyDice)
        {
            steps = Random.Range(1, 7);
            if (steps == 6 || diceIndex == nextSixAppearnce)
            {
                ResetPredictOutcome();
            }

            controller.nextShotPossible = false;
            controller.gUIController.PauseTimers();
            button.interactable = false;
            arrowObject.SetActive(false);

            RollDiceStart(steps);
            string data = steps + ";" + controller.gUIController.GetCurrentPlayerIndex();

            RaiseEventOptions eventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
            SendOptions sendOptions = new SendOptions { Reliability = true };

            PhotonNetwork.RaiseEvent((byte)EnumGame.DiceRoll, data, eventOptions, sendOptions);
            diceIndex++;
        }
    }

    void ResetPredictOutcome()
    {
        nextSixAppearnce = Random.Range(4, 8);
        steps = 6;
        diceIndex = 0;
    }

    public void RollDiceLocal()
    {
        if (!GameManager.Instance.isLocalPLay)
            return;
        GameManager.Instance.MadeLocalMove = false;
        RollDiceBot(Random.Range(1, 7));
    }

    public void RollDiceBot(int value)
    {
        if (GameManager.Instance.botwinper > GameManager.Instance.playerwinper)
        {

            if (GameManager.Instance.BotScore > GameManager.Instance.MyScore + 12)
            {
                value = Random.Range(1, 4);
            }
          
        }
        if (!PhotonNetwork.IsConnected)
        {
            Debug.LogError("PhotonNetwork is not connected, cannot roll bot dice.");
            return;
        }
        if (pv == null)
        {
            Debug.LogError("PhotonView is null in RollDiceBot, cannot sync roll.");
            return;
        }

        if (PhotonNetwork.IsMasterClient)
        {
            pv.RPC("SyncBotRoll", RpcTarget.All, value);
        }
    }

    [PunRPC]
    public void SyncBotRoll(int value)
    {
        Debug.Log("Bot Rolled: " + value);
        GameManager.Instance.BotScore += value;
        controller.nextShotPossible = false;
        controller.gUIController.PauseTimers();
        RollDiceStart(value);
    }

    public void RollDiceStart(int steps)
    {
        if (GameManager.Instance.botwinper > GameManager.Instance.playerwinper)
        {

            if (GameManager.Instance.BotScore > GameManager.Instance.MyScore + 12)
            {
                steps = Random.Range(4, 7);
            }

        }
        GetComponent<AudioSource>().Play();
        this.steps = steps;
        diceValueObject.SetActive(false);
        diceAnim.SetActive(true);
        diceAnim.GetComponent<Animator>().Play("RollDiceAnimation");
    }
}
