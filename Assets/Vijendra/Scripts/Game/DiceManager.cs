using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Photon.Pun;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine.UI;

public class DiceManager : MonoBehaviourPun
{
    public List<GameDiceController> diceList;
    public LudoGameController controller;

    public void RollAllDice(bool isBot = false)
    {
        if (!PhotonNetwork.IsConnected) return;

        List<int> results = new List<int>();

        foreach (var dice in diceList)
        {
            if (dice.gameObject.activeSelf)
            {
                int value = Random.Range(1, 7);

                // 🔥 BOT CONTROL (your old logic preserved)
                if (isBot)
                {
                    if (GameManager.Instance.botwinper > GameManager.Instance.playerwinper)
                    {
                        if (GameManager.Instance.BotScore > GameManager.Instance.MyScore + 12)
                        {
                            value = Random.Range(1, 4);
                        }
                    }
                }

                results.Add(value);
            }
        }

        controller.currentDiceValues = new List<int>(results);

        object[] data = new object[]
        {
            results.Cast<object>().ToArray(),
            controller.gUIController.GetCurrentPlayerIndex()
        };

        RaiseEventOptions options = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        SendOptions sendOptions = new SendOptions { Reliability = true };

        PhotonNetwork.RaiseEvent((byte)EnumGame.DiceRoll, data, options, sendOptions);
    }

    public Button button;
    public GameObject arrowObject;

    private bool isUsed = false;

    public void EnableShot()
    {
        if (isUsed) return;

        button.gameObject.SetActive(true);
        button.interactable = true;
        arrowObject.SetActive(true);
    }

    public void DisableShot()
    {
        button.gameObject.SetActive(false);
        button.interactable = false;
        arrowObject.SetActive(false);
    }
}