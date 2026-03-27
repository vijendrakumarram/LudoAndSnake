using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotIntel : MonoBehaviour
{
    public GameObject[] Pawns;
    public enum BotDifficulty { Easy, Medium, Hard }
    public BotDifficulty botDifficulty = BotDifficulty.Easy;

    private int lastRoll = 0;

    public void GetSteps()
    {
        int myscore = GameManager.Instance.MyScore;
        int botscore = GameManager.Instance.BotScore;

        if (GameManager.Instance.botwinper > GameManager.Instance.playerwinper)
        {
            botDifficulty = BotDifficulty.Easy;
        }
        else
        {
            botDifficulty = (Random.Range(0, 2) == 0) ? BotDifficulty.Medium : BotDifficulty.Hard;
        }

        bool isHardMode = botDifficulty == BotDifficulty.Hard;
        bool isMediumMode = botDifficulty == BotDifficulty.Medium;

        GameManager.Instance.BotMoves1 = 100;
        GameManager.Instance.BotMoves2 = 100;
        GameManager.Instance.BotMoves3 = 100;

        if (GameManager.Instance.isSankenLadder)
        {
            for (int r = 0; r < 2; r++)
                Pawns[r].GetComponent<LudoPawnController>().IntelBotmove = false;
        }
        else
        {
            for (int r = 0; r < 8; r++)
                Pawns[r].GetComponent<LudoPawnController>().IntelBotmove = false;
        }

        bool foundMove = false;
        for (int i = 0; i < Pawns.Length; i++)
        {
            if (Pawns[i].activeInHierarchy && Pawns[i].GetComponent<LudoPawnController>().isBot)
            {
                int possibleMove = CalculateBotMove(i, isHardMode, isMediumMode);
                if (possibleMove != -1)
                {
                    GameManager.Instance.BotMoves1 = possibleMove;
                    Pawns[i].GetComponent<LudoPawnController>().IntelBotmove = true;
                    GameManager.Instance.IntelPlayerBot = Pawns[i].GetComponent<LudoPawnController>().GetPlayerIndex();
                    lastRoll = possibleMove;
                    foundMove = true;
                    break;
                }
            }
        }

        if (!foundMove)
        {
            for (int i = 0; i < Pawns.Length; i++)
                Pawns[i].GetComponent<LudoPawnController>().IntelBotmove = false;
        }
    }

    private int CalculateBotMove(int index, bool isHardMode, bool isMediumMode)
    {
        int boardPos = Pawns[index].GetComponent<LudoPawnController>().BoardPos;
        int randomFactor = Random.Range(1, 7);

        if (isHardMode)
        {
            return (Random.Range(1, 3) == 1) ? 6 : randomFactor;
        }
        else if (isMediumMode)
        {
            return (Random.Range(1, 4) == 1) ? randomFactor : 5;
        }
        else
        {
            return randomFactor;
        }
    }
}
