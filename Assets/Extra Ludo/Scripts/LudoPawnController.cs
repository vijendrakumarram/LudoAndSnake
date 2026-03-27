using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class LudoPawnController : MonoBehaviour
{
    public AudioSource killedPawnSound;
    public AudioSource inHomeSound;
    private int totalkill;
    public GameObject pawnTop;
    public GameObject pawnTopMultiple;

    public GameObject dice;
    private GameDiceController diceController;
    public GameObject pawnInJoint = null;
    public bool mainInJoint = false;
    public GameObject highlight;
    public bool isOnBoard = false;
    public bool isBot = false;
    private List<int> fixedOpponentPositions;
    private LudoGameController ludoController;

    public RectTransform[] path;
    public int currentPosition = -1;

    private float singlePathSpeed = 0.13f;
    private float MoveToStartPositionSpeed = 0.25f;
    private RectTransform rect;
    private Vector3 initScale;
    public bool IntelBotmove = false;
    private HashSet<int> usedNumbers = new HashSet<int>();
    public bool isMinePawn = false;

    public int index;
    public bool myTurn;
    public AudioSource killedbysnake, gotladder;

    [HideInInspector]
    private int playerIndex;
    public AudioSource[] sound;
    public Vector2 initPosition;
    private bool canMakeJoint = false;

    public PlayerAvatarController PAC;
    private int currentAudioSource = 0;

    void Start()
    {
        int check = PlayerPrefs.GetInt("SoundEnabled");
        fixedOpponentPositions = null;

        diceController = dice.GetComponent<GameDiceController>();
        PAC = diceController.gameObject.transform.parent.GetComponent<PlayerAvatarController>();
        ludoController = GameObject.Find("GameSpecific").GetComponent<LudoGameController>();
        rect = GetComponent<RectTransform>();
        initScale = rect.localScale;
        initPosition = rect.anchoredPosition;

        GetComponent<Button>().interactable = false;

        if (GameManager.Instance.mode == MyGameMode.Master)
        {
            canMakeJoint = false;
        }

        // 🚫 Classic Ludo: do NOT auto-place
        if (GameManager.Instance.classicMode)
        {
            Debug.Log("Classic mode: not calling AddInstantly.");
            return; // or remove this line if you have code below you still want to run
        }

        // ✅ Non-classic flows
        if (GameManager.Instance.isSnakeTournament)
        {
            if (isMinePawn)
            {
                AddInstantly(0);
            }
            else
            {
                int assignedPos = GetStoredOrNewSnakeLadderPos(index);
                Debug.Log("Assigned SnakeLadder position for pawn " + index + ": " + assignedPos);
                AddInstantly(assignedPos);
            }
        }
        else if (GameManager.Instance.isTournament)
        {
            if (isMinePawn)
            {
                AddInstantly(0);
            }
            else
            {
                int assignedPos = GetStoredOrNewOpponentPosition(index);
                Debug.Log("Assigned Classic Tournament position for pawn " + index + ": " + assignedPos);
                AddInstantly(assignedPos);
            }
        }
        else
        {
            // Non-classic, non-tournament default
            AddInstantly(0);
        }
    }




    private int GetStoredOrNewSnakeLadderPos(int pawnIndex)
    {
        string key = "SnakePawnPos_" + pawnIndex;

        // Check if this pawn already has a position saved
        if (PlayerPrefs.HasKey(key))
        {
            return PlayerPrefs.GetInt(key);
        }

        // Define 12 unique positions only once
        List<int> fixedPositions = new List<int> {
        3, 7, 12, 16, 22, 26, 33, 38, 44, 52, 61, 69
    };

        // Check which positions are already used by other pawns
        List<int> takenPositions = new List<int>();
        for (int i = 0; i < 12; i++)
        {
            string otherKey = "SnakePawnPos_" + i;
            if (i != pawnIndex && PlayerPrefs.HasKey(otherKey))
            {
                takenPositions.Add(PlayerPrefs.GetInt(otherKey));
            }
        }

        // Find the first available position not already taken
        int assignedPos = fixedPositions.FirstOrDefault(pos => !takenPositions.Contains(pos));

        if (assignedPos == 0 || assignedPos == default)
        {
            Debug.LogWarning("All Snake & Ladder fixed positions are taken. Fallback used.");
            assignedPos = fixedPositions.First();
        }

        PlayerPrefs.SetInt(key, assignedPos);
        PlayerPrefs.Save();

        return assignedPos;
    }

    public static void ResetSnakeLadderPawnPositions()
    {
        for (int i = 0; i < 12; i++)
        {
            PlayerPrefs.DeleteKey("SnakePawnPos_" + i);
        }
        PlayerPrefs.Save();
    }



    private int GetStoredOrNewOpponentPosition(int pawnIndex)
    {
        string key = "PawnFixedPos_" + pawnIndex;

        if (PlayerPrefs.HasKey(key))
        {
            return PlayerPrefs.GetInt(key);
        }

        // Assign new from list
        if (GameManager.Instance.assignedOpponentPositions.Count == 0)
        {
            GameManager.Instance.assignedOpponentPositions.AddRange(GameManager.Instance.isSnakeTournament
                ? new List<int> { 8, 15, 20, 22, 26, 30, 35, 37, 40, 43, 48, 51, 65, 70, 75, 99 }
                : new List<int> { 4, 7, 15, 22, 23, 27, 32, 35, 37, 40, 43, 48, 5, 9, 16, 21 });
        }

        List<int> taken = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            string tempKey = "PawnFixedPos_" + i;
            if (PlayerPrefs.HasKey(tempKey))
                taken.Add(PlayerPrefs.GetInt(tempKey));
        }

        int assignedPos = GameManager.Instance.assignedOpponentPositions
            .FirstOrDefault(p => !taken.Contains(p));

        PlayerPrefs.SetInt(key, assignedPos);
        PlayerPrefs.Save();

        return assignedPos;
    }

    public void ResetPosition()
    {

        transform.position = initPosition; // Reset to initial position
        Debug.Log($"{gameObject.name} reset to starting position.");

    }
    public void setPlayerIndex(int index)
    {
        this.playerIndex = index;
        if (GameManager.Instance.type == MyGameType.FourPlayer)
        {
            if (playerIndex == 0)
                BoardPos = 41;

            if (playerIndex == 1)
                BoardPos = 2;

            if (playerIndex == 2)
                BoardPos = 15;
            if (playerIndex == 3)
                BoardPos = 28;
        }
        if (GameManager.Instance.type == MyGameType.TwoPlayer)
        {
            if (playerIndex == 0)
                BoardPos = 2;

            if (playerIndex == 1)
                BoardPos = 28;
        }
    }

    public int GetPlayerIndex()
    {
        return this.playerIndex;
    }

    public int BoardPos = 0;

    public void setBoardPos(int e)
    {
        BoardPos = e;

    }

    private bool YesHome = false;

    public bool CheckHomePossibilty()
    {
        YesHome = false;
        if (isBot)
        {
            int steps = (path.Length - 1) - CurrentPosition;
            if (steps > 0 && steps < 18)
            {
                YesHome = true;
                IntelBotmove = true;
                if (steps <= 6)
                {
                    GameManager.Instance.BotMoves1 = steps;
                    GameManager.Instance.BotMoves2 = 100;
                    GameManager.Instance.BotMoves3 = 100;
                }
                if (steps > 6 && steps < 12)
                {
                    GameManager.Instance.BotMoves1 = 6;
                    GameManager.Instance.BotMoves2 = steps - 6;
                    GameManager.Instance.BotMoves3 = 100;
                }

                if (steps >= 12 && steps < 18)
                {
                    GameManager.Instance.BotMoves1 = 6;
                    GameManager.Instance.BotMoves2 = 6;
                    GameManager.Instance.BotMoves3 = steps - 12;
                }
            }
        }
        else
        {
            GameManager.Instance.BotMoves1 = 100;
            GameManager.Instance.BotMoves2 = 100;
            YesHome = false;
            GameManager.Instance.BotMoves3 = 100;
        }

        return YesHome;
    }

    public void Highlight(bool active)
    {
        if (GameManager.Instance.currentPlayer.isBot)
        {
            if (active)
            {
                GetComponent<Button>().interactable = false;
                GetComponent<Button>().enabled = false;

                if (GameManager.Instance.isLocalPLay)
                {
                    GetComponent<Button>().interactable = true;
                    GetComponent<Button>().enabled = true;
                }
                highlight.SetActive(true);
                rect.localScale = new Vector3(initScale.x, initScale.y, initScale.z);
            }
            else
            {
                GetComponent<Button>().interactable = false;
                GetComponent<Button>().enabled = false;
                highlight.SetActive(false);
                if (currentPosition >= 0)
                {
                    CheckIfPawnInJoint();
                }
            }
        }
        else
        {
            if (active)
            {
                GetComponent<Button>().interactable = true;
                GetComponent<Button>().enabled = true;
                highlight.SetActive(true);
                rect.localScale = new Vector3(initScale.x, initScale.y, initScale.z);
            }
            else
            {
                GetComponent<Button>().interactable = false;
                GetComponent<Button>().enabled = false;
                highlight.SetActive(false);
                if (currentPosition >= 0)
                {
                    CheckIfPawnInJoint();
                }
            }
        }
    }

    public int GetMoveScore(int steps)
    {
        if (steps == 6 && !isOnBoard)
        {
            return 300;
        }
        else
        {
            if (isOnBoard)
            {
                if (GameManager.Instance.mode == MyGameMode.Quick && GameManager.Instance.currentPlayer.canEnterHome)
                {
                    return 500;
                }

                if (pawnInJoint != null)
                {
                    steps = steps / 2;
                }

                if (currentPosition + steps == path.Length - 1)
                {
                    return 1000;
                }

                if (!path[currentPosition].GetComponent<LudoPathObjectController>().isProtectedPlace && path[currentPosition + steps].GetComponent<LudoPathObjectController>().isProtectedPlace)
                {
                    return 400;
                }

                LudoPathObjectController pathControl = path[currentPosition + steps].GetComponent<LudoPathObjectController>();
                if (pathControl.pawns.Count > 0)
                {
                    for (int i = 0; i < pathControl.pawns.Count; i++)
                    {
                        if (pathControl.pawns[i].GetComponent<LudoPawnController>().playerIndex == playerIndex)
                        {
                            return 700;
                        }
                    }
                }

                if (pathControl.pawns.Count > 0)
                {
                    for (int i = 0; i < pathControl.pawns.Count; i++)
                    {
                        if (pathControl.pawns[i].GetComponent<LudoPawnController>().playerIndex != playerIndex)
                        {
                            return 500;
                        }
                    }
                }

                if (path[currentPosition].GetComponent<LudoPathObjectController>().isProtectedPlace)
                {
                    return -100;
                }
            }
        }
        return 0;
    }

    public bool CheckIfCanMove(int steps)
    {
        if (steps == 6 && !isOnBoard)
        {
            Highlight(true);
            return true;
        }
        else
        {
            if (isOnBoard)
            {

                if (pawnInJoint != null)
                {
                    if (steps % 2 != 0)
                        return false;
                    else
                    {
                        steps = steps / 2;
                    }
                }

                if (currentPosition + steps < path.Length)
                {
                    LudoPathObjectController pathControl = path[currentPosition + steps].GetComponent<LudoPathObjectController>();

                    //                    Debug.Log("pawns count on destination: " + pathControl.pawns.Count);
                    if (pathControl.pawns.Count == 2 && pathControl.pawns[0].GetComponent<LudoPawnController>().pawnInJoint != null)
                    {
                        Debug.Log("im inside");
                        if (pawnInJoint != null)
                        {
                            Debug.Log("return true");
                            if (pathControl.pawns[0].GetComponent<LudoPawnController>().playerIndex != playerIndex)
                            {
                                Highlight(true);
                                return true;
                            }
                            else return false;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }


                for (int i = 1; i < steps + 1; i++)
                {
                    if (currentPosition + i < path.Length)
                    {
                        //                        Debug.Log("check count: " + path[currentPosition + i].GetComponent<LudoPathObjectController>().pawns.Count);
                        if (path[currentPosition + i].GetComponent<LudoPathObjectController>().pawns.Count > 1)
                        {
                            Debug.Log("more than 1");
                            if (path[currentPosition + i].GetComponent<LudoPathObjectController>().pawns[0].GetComponent<LudoPawnController>().pawnInJoint != null)
                            {
                                Debug.Log("blockade");
                                return false;
                            }
                        }
                    }
                }


                if (currentPosition == path.Length - 1 || currentPosition + steps > path.Length - 1)
                {
                    return false;
                }

                if ((currentPosition + steps > path.Length - 1 - 6) &&
                    GameManager.Instance.needToKillOpponentToEnterHome &&
                !GameManager.Instance.playerObjects[playerIndex].canEnterHome)
                {
                    return false;
                }


                Highlight(true);
                return true;
            }
        }
        return false;
    }


    public void GoToStartPosition()
    {
        rect.SetAsLastSibling();
        currentPosition = 0;
        isOnBoard = true;
        StartCoroutine(MoveDelayed(0, initPosition, path[currentPosition].anchoredPosition, MoveToStartPositionSpeed, true, true));

        if (pawnInJoint != null)
        {
            pawnInJoint.GetComponent<LudoPawnController>().pawnInJoint = null;
            pawnInJoint.GetComponent<LudoPawnController>().GoToStartPosition();
            pawnInJoint = null;
        }
    }

    public void GoToInitPosition(bool callEnd)
    {

        Debug.Log("goto Init Position called");

        int check = PlayerPrefs.GetInt("SoundEnabled");
        if (check == 1)
        {
            killedPawnSound.Play();
            Debug.Log("Kill");
        }
        rect.SetAsLastSibling();
        isOnBoard = false;
        currentPosition = 0;
        pawnTop.SetActive(true);
        pawnTopMultiple.SetActive(false);
        StartCoroutine(MoveDelayed(0, rect.anchoredPosition, initPosition, MoveToStartPositionSpeed, true, false));
        if (pawnInJoint != null)
        {
            pawnInJoint.GetComponent<LudoPawnController>().pawnInJoint = null;
            pawnInJoint.GetComponent<LudoPawnController>().GoToInitPosition(true);
            pawnInJoint = null;
        }

    }

    public void MoveBySteps(int steps)
    {
        LudoPathObjectController controller = path[currentPosition].GetComponent<LudoPathObjectController>();

        controller.RemovePawn(this.gameObject);

        RepositionPawns(controller.pawns.Count, currentPosition);

        rect.SetAsLastSibling();
        PAC.Score += steps;

        for (int i = 0; i < steps; i++)
        {
            bool last = false;
            if (i == steps - 1) last = true;

            currentPosition++;
            StartCoroutine(MoveDelayed(i, path[currentPosition - 1].anchoredPosition, path[currentPosition].anchoredPosition, singlePathSpeed, last, true));

            // Check for Snakes and Ladders

        }
    }

    void CheckIfPawnInJoint()
    {
        LudoPathObjectController pathController = path[currentPosition].GetComponent<LudoPathObjectController>();

        if (pathController.pawns.Count > 1)
        {
            RepositionPawns(pathController.pawns.Count, currentPosition);
        }
    }

    public int CurrentPosition
    {
        get
        {
            return currentPosition;
        }
    }

    public void MakeMove()
    {

        if (!isMinePawn && GameManager.Instance.isLocalPLay)
            return;
        string data = index + ";" + ludoController.gUIController.GetCurrentPlayerIndex() + ";" + ludoController.steps;

        // Define event options (send to others, but not self)
        RaiseEventOptions eventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
        SendOptions sendOptions = new SendOptions { Reliability = true };

        // Raise event in PUN 2
        PhotonNetwork.RaiseEvent((byte)EnumGame.PawnMove, data, eventOptions, sendOptions);


        if (pawnInJoint != null) ludoController.steps /= 2;
        GameManager.Instance.diceShot = true;
        myTurn = true;
        ludoController.gUIController.PauseTimers();
        ludoController.Unhighlight();



        if (!isOnBoard)
        {
            GoToStartPosition();

        }
        else
        {
            if (pawnInJoint != null)
            {
                pawnInJoint.GetComponent<LudoPawnController>().MoveBySteps(ludoController.steps);
            }
            MoveBySteps(ludoController.steps);
        }

        isOnBoard = true;
    }

    public void MakeMovePC()
    {
        if (GameManager.Instance.isLocalPLay)
        {
            MakeLocalMove();
            return;
        }

        if (pawnInJoint != null) ludoController.steps /= 2;

        myTurn = false;
        ludoController.gUIController.PauseTimers();

        if (!isOnBoard)
        {
            GoToStartPosition();
        }
        else
        {
            if (pawnInJoint != null)
            {
                pawnInJoint.GetComponent<LudoPawnController>().MoveBySteps(ludoController.steps);
            }
            MoveBySteps(ludoController.steps);
        }

        isOnBoard = true;
    }

    public void MakeLocalMove()
    {
        if (GameManager.Instance.isLocalPLay)
        {
            if (GameManager.Instance.MadeLocalMove)
                return;
            else
                GameManager.Instance.MadeLocalMove = true;

            ludoController.Unhighlight();
        }
        if (pawnInJoint != null) ludoController.steps /= 2;

        myTurn = false;
        ludoController.gUIController.PauseTimers();

        if (!isOnBoard)
        {
            GoToStartPosition();
        }
        else
        {
            if (pawnInJoint != null)
            {
                pawnInJoint.GetComponent<LudoPawnController>().MoveBySteps(ludoController.steps);
            }
            MoveBySteps(ludoController.steps);
        }

        isOnBoard = true;
    }

    private IEnumerator MoveDelayed(int delay, Vector2 from, Vector2 to, float time, bool last, bool playSound)
    {
        rect.localScale = new Vector3(initScale.x * 1.2f, initScale.y * 1.2f, initScale.z);

        yield return new WaitForSeconds(delay * singlePathSpeed);

        if (playSound)
        {

            sound[currentAudioSource % sound.Length].Play();
            currentAudioSource++;

        }

        if (last)
        {
            iTween.ValueTo(gameObject, iTween.Hash("from", from, "to", to, "time", time, "easetype", iTween.EaseType.easeOutExpo, "onupdate", "UpdatePosition", "oncomplete", "MoveFinished"));
        }
        else
        {
            iTween.ValueTo(gameObject, iTween.Hash("from", from, "to", to, "time", time, "easetype", iTween.EaseType.easeOutExpo, "onupdate", "UpdatePosition"));
        }
    }

    private void resetScale()
    {
        rect.localScale = initScale;
    }

    private void MoveFinished()
    {
        resetScale();
        Debug.Log("Move Finished Called");

        if (currentPosition >= 0)
        {
            bool canSendFinishTurn = true;

            LudoPathObjectController pathController = path[currentPosition].GetComponent<LudoPathObjectController>();

            pathController.AddPawn(this.gameObject);

            if (pawnInJoint == null || (pawnInJoint != null && mainInJoint))
            {
                int otherCount = pathController.pawns.Count;

                if (!pathController.isProtectedPlace)
                {
                    if (otherCount > 1)
                    {
                        for (int i = otherCount - 2; i >= 0; i--)
                        {
                            if (pathController.pawns[i].GetComponent<LudoPawnController>().playerIndex != playerIndex)
                            {
                                int color = pathController.pawns[i].GetComponent<LudoPawnController>().playerIndex;

                                int pawnsInColor = 0;
                                for (int k = 0; k < otherCount; k++)
                                {
                                    if (pathController.pawns[k].GetComponent<LudoPawnController>().playerIndex == color)
                                    {
                                        pawnsInColor++;
                                    }
                                }

                                if (pawnsInColor == 1 || canMakeJoint)
                                {
                                    ludoController.nextShotPossible = true;
                                    GameManager.Instance.playerObjects[playerIndex].canEnterHome = true;
                                    GameManager.Instance.playerObjects[playerIndex].homeLockObjects.SetActive(false);
                                    GameManager.Instance.totalkill = currentPosition + GameManager.Instance.totalkill;
                                    GameManager.Instance.killrecord = GameManager.Instance.killrecord + "+ " + currentPosition + ", ";
                                    Debug.Log("Kill=" + GameManager.Instance.totalkill);
                                    if (GameManager.Instance.isTournament)
                                    {

                                        FindAnyObjectByType<GameGUIController>().KillText.text = GameManager.Instance.totalkill + "";
                                        FindAnyObjectByType<GameGUIController>().KillScore.text = GameManager.Instance.killrecord;
                                    }

                                    PlayerAvatarController OtherPAC = pathController.pawns[i].GetComponent<LudoPawnController>().PAC;
                                    LudoPawnController OtherLPC = pathController.pawns[i].GetComponent<LudoPawnController>();
                                    int check = PlayerPrefs.GetInt("SoundEnabled");

                                    killedPawnSound.Play();

                                    if (isBot)
                                    {
                                        FindObjectOfType<BotIntel>().GetSteps();
                                    }
                                    OtherPAC.Score -= OtherLPC.currentPosition;
                                    OtherPAC.ScoreText.text = OtherPAC.Score.ToString();
                                    OtherLPC.AddInstantly(0);

                                    pathController.RemovePawn(pathController.pawns[i]);
                                }
                            }
                            else
                            {
                                if (canMakeJoint && pawnInJoint == null)
                                {
                                    pawnInJoint = pathController.pawns[i];
                                    mainInJoint = true;
                                    pathController.pawns[i].GetComponent<LudoPawnController>().mainInJoint = false;
                                    pathController.pawns[i].GetComponent<LudoPawnController>().pawnInJoint = this.gameObject;
                                    pawnTop.SetActive(false);
                                    pawnTopMultiple.SetActive(true);
                                    pathController.pawns[i].GetComponent<LudoPawnController>().pawnTop.SetActive(false);
                                    pathController.pawns[i].GetComponent<LudoPawnController>().pawnTopMultiple.SetActive(true);
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (pawnInJoint != null)
                    {
                        canSendFinishTurn = false;
                        pawnTop.SetActive(true);
                        pawnTopMultiple.SetActive(false);
                        pawnInJoint.GetComponent<LudoPawnController>().pawnTop.SetActive(true);
                        pawnInJoint.GetComponent<LudoPawnController>().pawnTopMultiple.SetActive(false);

                        pawnInJoint.GetComponent<LudoPawnController>().pawnInJoint = null;
                        pawnInJoint = null;
                    }
                }

                otherCount = pathController.pawns.Count;

                if (pawnInJoint == null)
                    RepositionPawns(otherCount, currentPosition);

                if (currentPosition == path.Length - 1)
                {
                    int check = PlayerPrefs.GetInt("SoundEnabled");

                    inHomeSound.Play();

                    PAC.Score += 50;
                }

                if ((myTurn || GameManager.Instance.currentPlayer.isBot) && currentPosition == path.Length - 1)
                {
                    if (GameManager.Instance.isSankenLadder)
                    {
                        if (GameManager.Instance.isSnakeTournament)
                        {
                            if (GameManager.Instance.currentPlayer.finishedPawns == 2)
                            {
                                ludoController.gUIController.GameOver();
                                return;
                            }
                            else
                            {
                                if (GameManager.Instance.currentPlayer.finishedPawns == 1)
                                {
                                    ludoController.gUIController.GameOver();
                                    return;
                                }
                            }
                        }

                    }

                    GameManager.Instance.currentPlayer.finishedPawns++;
                    if (GameManager.Instance.mode == MyGameMode.Quick)
                    {
                        if (GameManager.Instance.currentPlayer.finishedPawns == 1)
                        {
                            ludoController.gUIController.FinishedGame();
                            return;
                        }
                    }
                    else
                    {
                        if (GameManager.Instance.currentPlayer.finishedPawns == 4)
                        {
                            ludoController.gUIController.FinishedGame();
                            return;
                        }
                    }
                    ludoController.nextShotPossible = true;
                }

                if (((myTurn && GameManager.Instance.diceShot) || GameManager.Instance.currentPlayer.isBot) && canSendFinishTurn)
                {
                    if (ludoController.nextShotPossible)
                    {
                        GameManager.Instance.currentPlayer.dice.GetComponent<GameDiceController>().EnableShot();
                        ludoController.gUIController.restartTimer();
                    }
                    else
                    {
                        StartCoroutine(CheckTurnDelay());
                    }
                }
                else
                {
                    ludoController.gUIController.restartTimer();
                }
            }
            PAC.ScoreText.text = PAC.Score.ToString();
        }

        // Call CheckForSnakeOrLadder after movement has stopped
        Invoke("CheckForSnakeOrLadder", 0.5f);
        //  CheckForSnakeOrLadder();



    }


    private IEnumerator CheckTurnDelay()
    {
        if (GameManager.Instance.currentPlayer.isBot)
        {
            ludoController.Unhighlight();
        }
        yield return new WaitForSeconds(1.0f);
        ludoController.gUIController.SendFinishTurn();
    }

    private void RepositionPawns(int otherCount, int currentPosition)
    {

        LudoPathObjectController pathController = path[currentPosition].GetComponent<LudoPathObjectController>();

        float scale = 0.8f;
        float offset = 20f / otherCount;
        float startPos = 0;

        startPos = (-offset / 2) * otherCount + offset / 2;
        scale = 1 - 0.05f * otherCount + 0.05f;

        List<int> orderPawns = new List<int>();

        for (int i = 0; i < otherCount; i++)
        {
            if (pathController.pawns[i].GetComponent<LudoPawnController>().playerIndex == GameManager.Instance.myPlayerIndex)
            {
                orderPawns.Add(i);
            }
            else
            {
                orderPawns.Insert(0, i);
            }
        }

        for (int i = 0; i < otherCount; i++)
        {
            RectTransform rT = pathController.pawns[orderPawns[i]].GetComponent<RectTransform>();
            pathController.pawns[orderPawns[i]].GetComponent<RectTransform>().anchoredPosition = new Vector2(
                path[currentPosition].GetComponent<RectTransform>().anchoredPosition.x + startPos + i * offset,
                path[currentPosition].GetComponent<RectTransform>().anchoredPosition.y);
            pathController.pawns[orderPawns[i]].GetComponent<RectTransform>().localScale = new Vector2(initScale.x * scale, initScale.y * scale);

            pathController.pawns[orderPawns[i]].GetComponent<RectTransform>().SetAsLastSibling();
        }
    }

    private void UpdatePosition(Vector2 pos)
    {
        rect.anchoredPosition = pos;
    }

    void Update()
    {
    }

    public int SiblingIndex
    {
        get
        {
            return path[CurrentPosition].GetComponent<LudoPathObjectController>().SiblingIndex;
        }
    }

    public void AddInstantly(int currentPos)
    {
        Debug.Log("Add Instantly Called");
        currentPosition = currentPos;
        if (currentPosition != -1)
        {
            isOnBoard = true;
            rect.anchoredPosition = path[CurrentPosition].anchoredPosition;

        }
        LudoPathObjectController pathController = path[currentPosition].GetComponent<LudoPathObjectController>();


        pathController.AddPawn(this.gameObject);
        int otherCount = pathController.pawns.Count;


        RepositionPawns(otherCount, currentPosition);
    }

    private void CheckForSnakeOrLadder()
    {
        if (!GameManager.Instance.isSankenLadder) return;

        int oldPosition = currentPosition; // Store the old position
        int newPosition = currentPosition;
        bool moved = false;
        int check = PlayerPrefs.GetInt("SoundEnabled");

        // Check for Ladders
        switch (currentPosition)
        {
            case 3: newPosition = 55; moved = true; break;
            case 11: newPosition = 49; moved = true; break;
            case 13: newPosition = 54; moved = true; break;
            case 21: newPosition = 57; moved = true; break;
            case 40: newPosition = 78; moved = true; break;
            case 53: newPosition = 87; moved = true; break;
        }

        // Check for Snakes
        switch (currentPosition)
        {
            case 27: newPosition = 9; moved = true; break;
            case 36: newPosition = 2; moved = true; break;
            case 47: newPosition = 15; moved = true; break;
            case 74: newPosition = 31; moved = true; break;
            case 93: newPosition = 70; moved = true; break;
            case 95: newPosition = 41; moved = true; break;
        }

        if (moved)
        {
            // Remove pawn from old position before updating
            if (path[oldPosition] != null)
            {
                LudoPathObjectController oldPathController = path[oldPosition].GetComponent<LudoPathObjectController>();
                oldPathController.RemovePawn(this.gameObject);
            }

            // Update to new position
            currentPosition = newPosition;
            rect.anchoredPosition = path[currentPosition].anchoredPosition;

            // Add pawn to new position
            if (path[currentPosition] != null)
            {
                LudoPathObjectController newPathController = path[currentPosition].GetComponent<LudoPathObjectController>();
                newPathController.AddPawn(this.gameObject);
                RepositionPawns(newPathController.pawns.Count, currentPosition);
            }

            int stepDifference = Math.Abs(newPosition - oldPosition); // Get absolute step difference
            if (newPosition > oldPosition)
                PAC.Score += stepDifference; // Ladder: Increase score
            else
                PAC.Score -= stepDifference; // Snake: Decrease score
            PAC.ScoreText.text = PAC.Score.ToString();

            // Play sound if enabled
            if (check == 1)
            {
                if (newPosition > oldPosition) gotladder.Play(); // If climbing a ladder
                else killedbysnake.Play(); // If hit by a snake
            }
        }
    }




    private void UpdatePawnIndex(int newIndex)
    {
        index = newIndex;
        Debug.Log("Update Pwn Index" + index);
    }
}
