using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon;
using UnityEngine.SceneManagement;
using SimpleJSON;
using UnityEngine.Networking;
using AssemblyCSharp;
using System;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices.WindowsRuntime;
using Photon.Pun;
using Photon.Realtime;

public class HandCricketController : MonoBehaviourPunCallbacks
{
    public GameObject ranklistitemprefab;
    public AudioSource countsound, tap_sound, warningsound, win_sound, loss_sound, timer_sound, skip_sound, tie_sound;
    public Button r1, r2, r3, r4, r5, r6;
    public int countr1 = 0, countr2 = 0, countr3 = 0, countr4 = 0, countr5 = 0, countr6 = 0;
    public int bot_countr1 = 0, bot_countr2 = 0, bot_countr3 = 0, bot_countr4 = 0, bot_countr5 = 0, bot_countr6 = 0;
    public Transform ranklistitemHolder;
    public GameObject myimage, myimage2, myimage3, myresultimage, opponentresultimage;
    private GameObject rankitem;
    public Text StartingTimer;
    public GameObject StartingWindow;
    public GameObject botTimer;
    public GameObject botNotice;
    public GameObject matchPlayer;
    public GameObject backButtonMatchPlayers;
    public GameObject MatchPlayersCanvas;
    public Text Confirm_entry_text, leaderboard_prizepool, prizepool, PingText, handblue, handred, player1_status, player2_status, OutText, ResultText, r_1_score, r_p2_score, opponent_name, resultopponentname;
    public GameObject PlayButton, LeaderBoardBt, WinObjetc, LossObject, YouCI, YouSI, OCI, OSI, ConfirmDialog, StaringWindow, ResultWindow, OpponentImage, BattingAnimation, BallingAnimation, ResultWinCelebration, SixAni, Ani4, Ani5, Ani3, Ani2, Ani1, OutAni;
    public GameObject[] player1_ball;
    public GameObject[] player2_ball;
    public Button b1, b2, b3, b4, b5, b6;
    public Sprite green_round, yellow_round, Perple_round, greay_round, red_round, white_round, win_crown, loss_crown, bat, ball;
    public Sprite[] bluehand, redhand;
    public Image BlueHand, RedHand, ResultCrown, p1_icon, p2_icon;
    private float timer = 5f;
    public PhotonView photonView;
    public int player1_score, player2_score, player1_ball_count = 0, player2_ball_count = 0;
    public bool time_on = false, isplayer1batting, isplayer2batting;
    public Text timer_text, BattinAniText, BallingAniText;
    private int p1_final_score, p2_final_score, inningscount = 1;
    public Animator hand_animator, blue_hand_animator, red_hand_animator;
    public ProgressBar startprogreessbar;
    public int toss = 1;
    void Start()
    {
        if (!GameManager.Instance.isLeague)
        {
            StartCoroutine(JoinFees());
        }
        else
        {
            if (!GameManager.Instance.isLeagefirstgame)
            {
                StartCoroutine(JoinFees());
            }
        }

        startprogreessbar.BarValue = 0;
        StaringWindow.SetActive(true);
        opponent_name.text = GameManager.Instance.opponentsNames[0];
        OpponentImage.GetComponentInChildren<Image>().sprite = GameManager.Instance.opponentsAvatars[0];
        myimage.GetComponentInChildren<Image>().sprite = GameManager.Instance.avatarMy;
        myimage2.GetComponentInChildren<Image>().sprite = GameManager.Instance.avatarMy;
        myimage3.GetComponentInChildren<Image>().sprite = GameManager.Instance.avatarMy;
        timer_text.text = Mathf.CeilToInt(timer).ToString();
        Invoke("StartwithDelay", 3);
        if (GameManager.Instance.isLeague)
        {
            prizepool.text = GameManager.Instance.Leagueprizepool.ToString();

            leaderboard_prizepool.text = GameManager.Instance.Leagueprizepool.ToString();
        }
        else
        {

            prizepool.text = GameManager.Instance.firstplaceprize.ToString();
            if (GameManager.Instance.firstplaceprize != null)
            {
                GameManager.Instance.previousprizepool = GameManager.Instance.firstplaceprize;
            }

            PlayerPrefs.SetInt("WINAMT", int.Parse(prizepool.text));
            PlayerPrefs.SetString("WINAMT", prizepool.text);
        }

    }

    public void SoundOnOff()
    {


    }
    public void StartwithDelay()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            photonView.RPC("StartGameForAll", RpcTarget.All);
        }
    }
    public void PlayBlueHandAnimation(string animationName)
    {
        if (blue_hand_animator != null)
        {
            blue_hand_animator.Play(animationName);
        }
        else
        {
            Debug.LogWarning("Blue hand animator is not assigned.");
        }
    }

    // Method to play an animation on the red hand animator
    public void PlayRedHandAnimation(string animationName)
    {
        if (red_hand_animator != null)
        {
            red_hand_animator.Play(animationName);
        }
        else
        {
            Debug.LogWarning("Red hand animator is not assigned.");
        }
    }
    [PunRPC]
    public void StartGameForAll()
    {
        // Resetting all variables for game start
        StaringWindow.SetActive(false);
        player1_ball_count = 0;
        player2_ball_count = 0;
        RedHand.sprite = redhand[0];
        BlueHand.sprite = bluehand[0];
        handblue.text = "";
        handred.text = "";

        // Reset the initial game state
        player1_score = 0;
        player2_score = 0;
        p1_final_score = 0;
        p2_final_score = 0;
        inningscount = 1;
        timer = 10f;
        timer_text.text = timer.ToString();

        // Reset ball visuals
        foreach (var ball in player1_ball)
        {
            ball.GetComponentInChildren<Text>().text = "";
            ball.GetComponentInChildren<Image>().sprite = white_round;
        }

        foreach (var ball in player2_ball)
        {
            ball.GetComponentInChildren<Text>().text = "";
            ball.GetComponentInChildren<Image>().sprite = white_round;
        }
        toss = UnityEngine.Random.Range(1, 3);

        // Set initial roles based on whether the current player is the master client
        if (toss == 1)
        {
            player1_status.text = "Batting";
            player2_status.text = "Bowling";
            isplayer1batting = true;
            isplayer2batting = false;

            BattingAnimation.SetActive(true);
            BattinAniText.text = "1st Innings";
        }
        else
        {
            player1_status.text = "Bolwing";
            player2_status.text = "Batting";
            isplayer1batting = false;
            isplayer2batting = true;

            BallingAnimation.SetActive(true);
            BallingAniText.text = "1st Innings";
        }
        Invoke("CallRPC_NextBall", 3f);
    }

    void Update()
    {
        startprogreessbar.BarValue = startprogreessbar.BarValue + 1;
        int ping = PhotonNetwork.GetPing();

        // Update the text component with the ping value
        PingText.text = $"{ping}ms";
        if (time_on)
        {
            if (timer <= 0)
            {
                time_on = false;
                timer = 5f;
                if (PhotonNetwork.IsMasterClient)
                {
                    photonView.RPC("RPC_ShowResult", RpcTarget.All);
                }
                timer_sound.Pause();
            }
            else
            {
                timer -= Time.deltaTime;
                timer_text.text = Mathf.Round(timer).ToString();
                timer_sound.Play();
            }

            // Keep the clock and ball counts in sync

        }
    }
    [PunRPC]
    private void RPC_ShowResult()
    {
        ShowResult();
    }
    private int BoTRun()
    {
        while (true)
        {
            int run = UnityEngine.Random.Range(1, 7);

            if (run == 1 && bot_countr1 < 2)
            {
                bot_countr1++;
                return run;
            }
            else if (run == 2 && bot_countr2 < 2)
            {
                bot_countr2++;
                return run;
            }
            else if (run == 3 && bot_countr3 < 2)
            {
                bot_countr3++;
                return run;
            }
            else if (run == 4 && bot_countr4 < 2)
            {
                bot_countr4++;
                return run;
            }
            else if (run == 5 && bot_countr5 < 2)
            {
                bot_countr5++;
                return run;
            }
            else if (run == 6 && bot_countr6 < 2)
            {
                bot_countr6++;
                return run;
            }
        }
    }
    private void ShowResult()
    {
        hand_animator.speed = 0f;
        if (player1_ball_count < 6)
        {
            Debug.Log("Ball Count" + player1_ball_count);
            if (GameManager.Instance.opponentsIDs[0].Contains("BOT"))
            {
                Debug.Log("Opponent is bot");


                player2_score = BoTRun();
            }

            if (player1_score != player2_score)
            {
                if (!isplayer1batting)
                {
                    Debug.Log("Score:" + player2_score);
                    p2_final_score += player2_score;
                }
                if (isplayer1batting)
                {
                    p1_final_score += player1_score;
                }

                if (isplayer1batting)
                {

                    HandlePlayer1BattingResult();
                }
                else
                {
                    HandlePlayer2BattingResult();
                }
                countsound.Play();
            }
            else
            {
                HandleOut();
            }

        }
        else
        {
            time_on = false;
            hand_animator.speed = 0f;
            HandleEndOfInnings();
        }
    }

    private void HandlePlayer1BattingResult()
    {
        player1_ball[player1_ball_count].GetComponentInChildren<Text>().text = player1_score.ToString();
        BlueHand.sprite = bluehand[player1_score];
        PlayBlueHandAnimation("run" + player1_score);
        PlayRedHandAnimation("run" + player2_score);
        RedHand.sprite = redhand[player2_score];
        player1_ball[player1_ball_count].GetComponentInChildren<Image>().sprite = (player1_score == 6 || player1_score == 4) ? green_round : Perple_round;


        if (player1_score == 6)
        {
            SixAni.SetActive(true);
        }
        if (player1_score == 5)
        {
            Ani5.SetActive(true);
        }
        if (player1_score == 4)
        {
            Ani4.SetActive(true);
        }
        if (player1_score == 3)
        {
            Ani3.SetActive(true);
        }
        if (player1_score == 2)
        {
            Ani2.SetActive(true);
        }
        if (player1_score == 1)
        {
            Ani1.SetActive(true);
        }
        if (player1_score == 0)
        {
            skip_sound.Play();
        }

        handblue.text = player1_score.ToString();
        handred.text = player2_score.ToString();




        player1_ball_count++;
        player2_ball_count++;

        hand_animator.speed = 0f;
        if (player1_ball_count == 6)
        {
            time_on = false;
            hand_animator.speed = 0f;
            HandleEndOfInnings();
        }
        else
        {
            Invoke("CallRPC_NextBall", 3f);
        }

    }

    private void HandlePlayer2BattingResult()
    {
        PlayBlueHandAnimation("run" + player1_score);
        Debug.Log("Animation Playerd" + "run" + player1_score);
        PlayRedHandAnimation("run" + player2_score);
        player2_ball[player2_ball_count].GetComponentInChildren<Text>().text = player2_score.ToString();
        player2_ball[player2_ball_count].GetComponentInChildren<Image>().sprite = (player2_score == 6 || player2_score == 4) ? green_round : yellow_round;

        if (player2_score == 6)
        {
            SixAni.SetActive(true);
        }
        if (player2_score == 5)
        {
            Ani5.SetActive(true);
        }
        if (player2_score == 4)
        {
            Ani4.SetActive(true);
        }
        if (player2_score == 3)
        {
            Ani3.SetActive(true);
        }
        if (player2_score == 2)
        {
            Ani2.SetActive(true);
        }
        if (player2_score == 1)
        {
            Ani1.SetActive(true);
        }
        RedHand.sprite = redhand[player2_score];
        BlueHand.sprite = bluehand[player1_score];
        handblue.text = player1_score.ToString();
        handred.text = player2_score.ToString();


        player1_ball_count++;
        player2_ball_count++;

        hand_animator.speed = 0f;
        if (player2_ball_count == 6)
        {
            time_on = false;
            hand_animator.speed = 0f;
            HandleEndOfInnings();
        }
        else
        {
            Invoke("CallRPC_NextBall", 3f);
        }
    }

    private void HandleOut()
    {
        countr1 = 0; countr2 = 0; countr3 = 0; countr4 = 0; countr4 = 0; countr6 = 0;
        bot_countr1 = 0; bot_countr2 = 0; bot_countr3 = 0; bot_countr4 = 0; bot_countr4 = 0; bot_countr6 = 0;
        OutAni.SetActive(true);
        //OutSound.Play();
        if (isplayer1batting)
        {
            MarkPlayerOut(player1_ball, ref player1_ball_count);
            inningscount++;
        }
        else
        {
            MarkPlayerOut(player2_ball, ref player2_ball_count);
            inningscount++;
        }

        if (inningscount == 2)
        {
            countr1 = 0; countr2 = 0; countr3 = 0; countr4 = 0; countr4 = 0; countr6 = 0;
            bot_countr1 = 0; bot_countr2 = 0; bot_countr3 = 0; bot_countr4 = 0; bot_countr4 = 0; bot_countr6 = 0;
            hand_animator.speed = 0f;
            Invoke("ShitchDelay", 7);

        }
        else
        {
            Invoke("EndGame", 4);
        }
    }

    private void MarkPlayerOut(GameObject[] balls, ref int ballCount)
    {
        balls[ballCount].GetComponentInChildren<Text>().text = "W";
        balls[ballCount].GetComponentInChildren<Image>().sprite = red_round;

        hand_animator.speed = 0f;
        OutText.text = "";
    }
    private IEnumerator JoinFees()
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("bidamount", PlayerPrefs.GetInt("EN", 0).ToString());
        if (!GameManager.Instance.isLeagefirstgame)
        {
            form.AddField("status", "Played a Leage Match  ID#" + GameManager.Instance.league_id);
        }
        else
        {
            form.AddField("status", "Played Head to Head");
        }

        Debug.Log("Bud amount" + PlayerPrefs.GetInt("EN", 0));
        string url = StaticStrings.baseURL + "api/join/handgame";
        Debug.Log(url);
        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text); // there ?

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "Coin Updated")
                {
                    Debug.Log("Entry Charged !");
                    PlayerPrefs.SetInt("Coins", int.Parse(jsonNode["totalcoin"].Value));

                }
            }
        }
    }
    private void SwitchRoles()
    {
        countr1 = 0; countr2 = 0; countr3 = 0; countr4 = 0; countr4 = 0; countr6 = 0;
        bot_countr1 = 0; bot_countr2 = 0; bot_countr3 = 0; bot_countr4 = 0; bot_countr4 = 0; bot_countr6 = 0;

        if (isplayer1batting)
        {

            p1_icon.sprite = ball;
            p2_icon.sprite = bat;
            isplayer1batting = false;

            player1_status.text = "Bowling";
            player2_status.text = "Batting";
            if (inningscount > 1)
            {

                BallingAniText.text = "You need " + p1_final_score + " runs to win";

            }
            else
            {
                BallingAniText.text = "1st Innings";
            }
            BallingAnimation.SetActive(true);
        }
        else
        {
            if (inningscount > 1)
            {


                BattinAniText.text = "You need defeat " + p2_final_score + " runs to win";



            }
            else
            {
                BattinAniText.text = "1st Innings";
            }
            p1_icon.sprite = bat;
            p2_icon.sprite = ball;

            isplayer1batting = true;
            player1_status.text = "Batting";
            player2_status.text = "Bowling";
            BattingAnimation.SetActive(true);

        }

        player1_ball_count = 0;
        player2_ball_count = 0;
    }

    private void HandleEndOfInnings()
    {
        inningscount++;
        if (inningscount == 2)
        {
            hand_animator.speed = 0f;
            countr1 = 0; countr2 = 0; countr3 = 0; countr4 = 0; countr5 = 0; countr6 = 0;
            Invoke("ShitchDelay", 3);
        }
        else
        {
            Invoke("EndGame", 4);
        }
    }
    public void InactiveALlBtn(int a)
    {
        timer_sound.Pause();
        if (a == 1)
        {

            r2.interactable = false;
            r3.interactable = false;
            r4.interactable = false;
            r5.interactable = false;
            r6.interactable = false;
        }
        if (a == 2)
        {
            r1.interactable = false;

            r3.interactable = false;
            r4.interactable = false;
            r5.interactable = false;
            r6.interactable = false;
        }
        if (a == 3)
        {
            r1.interactable = false;
            r2.interactable = false;

            r4.interactable = false;
            r5.interactable = false;
            r6.interactable = false;
        }
        if ((a == 4))
        {
            r1.interactable = false;
            r2.interactable = false;
            r3.interactable = false;

            r5.interactable = false;
            r6.interactable = false;
        }
        if (a == 5)
        {
            r1.interactable = false;
            r2.interactable = false;
            r3.interactable = false;
            r4.interactable = false;

            r6.interactable = false;
        }
        if (a == 6)
        {
            r1.interactable = false;
            r2.interactable = false;
            r3.interactable = false;
            r4.interactable = false;
            r5.interactable = false;

        }

    }
    public void EnableRunBtn()
    {
        r1.interactable = true;

        r2.interactable = true;

        r3.interactable = true;

        r4.interactable = true;
        r5.interactable = true;
        r6.interactable = true;
    }
    public void ShitchDelay()
    {
        countr1 = 0; countr2 = 0; countr3 = 0; countr4 = 0; countr4 = 0; countr6 = 0;
        bot_countr1 = 0; bot_countr2 = 0; bot_countr3 = 0; bot_countr4 = 0; bot_countr4 = 0; bot_countr6 = 0;
        SwitchRoles();
        Invoke("CallRPC_NextBall", 3f);

    }
    public void PlayTapSound()
    {
        tap_sound.Play();

    }
    private void EndGame()
    {
        PlayerPrefs.SetInt("WINAMT", int.Parse(prizepool.text));

        time_on = false;
        ResultWindow.SetActive(true);
        myresultimage.GetComponentInChildren<Image>().sprite = GameManager.Instance.avatarMy;
        opponentresultimage.GetComponentInChildren<Image>().sprite = GameManager.Instance.opponentsAvatars[0];
        if (p1_final_score > p2_final_score)
        {
            //  ResultWinCelebration.SetActive(true);
            ResultCrown.sprite = win_crown;
            WinObjetc.SetActive(true);
            LossObject.SetActive(false);
            YouCI.SetActive(true);
            YouSI.SetActive(false);
            OSI.SetActive(true);
            OCI.SetActive(false);
            r_1_score.text = p1_final_score + " runs";
            resultopponentname.text = opponent_name.text;
            r_p2_score.text = p2_final_score + " runs";
            if (!GameManager.Instance.isLeague)
            {
                StartCoroutine(WinAmount(GameManager.Instance.firstplaceprize, true));


                LeaderBoardBt.SetActive(false);
            }
            else
            {

                LeaderBoardBt.SetActive(true);
                StartCoroutine(UpdatePoints());
                if (GameManager.Instance.opponentsIDs[0].Contains("BOT"))
                {
                    StartCoroutine(UpdatePointsBot());
                }
            }
            win_sound.Play();
        }
        else if (p1_final_score < p2_final_score)
        {
            WinObjetc.SetActive(false);
            LossObject.SetActive(true);
            YouCI.SetActive(false);
            YouSI.SetActive(true);
            OSI.SetActive(false);
            OCI.SetActive(true);
            ResultCrown.sprite = loss_crown;
            //  ResultWinCelebration.SetActive(false);
            ResultText.text = "You Lost!";
            r_1_score.text = p1_final_score + " runs";
            resultopponentname.text = opponent_name.text;
            r_p2_score.text = p2_final_score + " runs";
            if (!GameManager.Instance.isLeague)
            {
                StartCoroutine(LeaveHistory("0", false));
                //PlayButton.SetActive(true);
                LeaderBoardBt.SetActive(false);
            }
            else
            {
                PlayButton.SetActive(false);
                LeaderBoardBt.SetActive(true);
                StartCoroutine(UpdatePoints());
                if (GameManager.Instance.opponentsIDs[0].Contains("BOT"))
                {
                    StartCoroutine(UpdatePointsBot());
                }
            }
            loss_sound.Play();
        }
        else
        {
            // Add logic for a tie if needed
            ResultText.text = "It's a tie!";
            timer_sound.Play();
            r_1_score.text = p1_final_score + " runs";
            r_p2_score.text = p2_final_score + " runs";
            StartCoroutine(WinAmount(GameManager.Instance.firstplaceprize, true));

        }
    }
    private void CallRPC_NextBall()
    {
        photonView.RPC("RPC_NextBall", RpcTarget.All);
    }
    [PunRPC]
    private void RPC_NextBall()
    {
        NextBall();
    }
    private void NextBall()
    {
        warningsound.Play();
        EnableRunBtn();
        SixAni.SetActive(false);
        Ani5.SetActive(false);
        Ani4.SetActive(false);
        Ani3.SetActive(false);
        Ani2.SetActive(false);
        Ani1.SetActive(false);

        OutAni.SetActive(false);
        b1.interactable = false;
        b2.interactable = false;
        b3.interactable = false;
        b4.interactable = false;
        b5.interactable = false;
        b6.interactable = false;


        player1_score = 0;
        player2_score = 0;
        BattingAnimation.SetActive(false);
        BallingAnimation.SetActive(false);
        PlayRedHandAnimation("run0");
        PlayBlueHandAnimation("run0");
        OutText.text = "";
        handblue.text = "";
        handred.text = "";
        timer = 10f;
        time_on = true;
        hand_animator.speed = 1f;
        b1.interactable = true;
        b2.interactable = true;
        b3.interactable = true;
        b4.interactable = true;
        b5.interactable = true;
        b6.interactable = true;
        if (countr1 == 2)
        {
            r1.interactable = false;
        }
        if (countr2 == 2)
        {
            r2.interactable = false;
        }
        if (countr3 == 2)
        {
            r3.interactable = false;
        }
        if (countr4 == 2)
        {
            r4.interactable = false;
        }
        if (countr5 == 2)
        {
            r5.interactable = false;
        }
        if (countr6 == 2)
        {
            r6.interactable = false;
        }
        //   photonView.RPC("SyncTimerAndBalls", PhotonTargets.Others, timer, player1_ball_count, player2_ball_count);
    }



    public void GoHome()
    {
        GameManager.Instance.isHancricketPlayAgain = false;
        GameManager.Instance.opponentsIDs = new List<string>() { null, null, null };
        GameManager.Instance.gameSceneStarted = false;
        FindObjectOfType<PlayFabManager>().isInLobby = false;
        PhotonNetwork.KeepAliveInBackground = StaticStrings.photonDisconnectTimeoutLong;

        //GameManager.Instance.cueController.removeOnEventCall();
        PhotonNetwork.LeaveRoom();

        GameManager.Instance.playfabManager.roomOwner = false;
        GameManager.Instance.roomOwner = false;
        GameManager.Instance.resetAllData();
        SceneManager.LoadScene("Home");

    }

    public void SetPlayer1()
    {

        isplayer1batting = true;
        isplayer2batting = false;
    }

    public void SetPlayer2()
    {

        isplayer1batting = false;
        isplayer2batting = true;
    }


    public void Selectrun(int run)
    {
        if (run == 1)
        {
            countr1++;
        }
        if (run == 2)
        {
            countr2++;
        }
        if (run == 3)
        {
            countr3++;
        }
        if (run == 4)
        {
            countr4++;
        }
        if (run == 5)
        {
            countr5++;
        }
        if (run == 6)
        {
            countr6++;
        }

        player1_score = run;
        SendDataToOpponent(run);



    }

    [PunRPC]
    public void SyncTimerAndBalls(float updatedTimer, int p1BallCount, int p2BallCount)
    {
        timer = updatedTimer;
        timer_text.text = Mathf.CeilToInt(timer).ToString();

    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Debug.Log("Player left: " + otherPlayer.NickName);

        EndGame(); // End the game if a player disconnects
    }
    public int SumTextValues(GameObject[] ballArray)
    {
        int sum = 0;

        foreach (GameObject ball in ballArray)
        {
            // Assuming each GameObject has a Text component
            Text textComponent = ball.GetComponent<Text>();
            if (textComponent != null)
            {
                int number;
                // Try to parse the text to an integer, ignore if parsing fails
                if (int.TryParse(textComponent.text, out number))
                {
                    sum += number;
                }
                else
                {
                    Debug.LogWarning($"Could not parse text: {textComponent.text}");
                }
            }
            else
            {
                Debug.LogWarning($"No Text component found on {ball.name}");
            }
        }

        return sum;
    }
    private IEnumerator WinAmount(int win, bool status)
    {

        string entrycoin = GameManager.Instance.payoutCoins.ToString();
        string wincoin = Mathf.Abs(win - GameManager.Instance.payoutCoins).ToString();
        Debug.Log("total win--->" + win);
        Debug.Log("winamount-->" + (Mathf.Abs(win - GameManager.Instance.payoutCoins)).ToString());
        Debug.Log("entrycoin-->" + GameManager.Instance.payoutCoins.ToString());
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("entrycoin", entrycoin);
        form.AddField("winamount", wincoin);
        form.AddField("status", "win");
        form.AddField("wintype", "twoplayerwin");

        string url = StaticStrings.baseURL + "api/gameplay/handstatus";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log("Win Called" + handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                print("Error");

            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "User Win Status Update")
                {
                    Debug.Log("Won Amount added !");
                    PlayerPrefs.SetInt("Coins", int.Parse(jsonNode["totalcoin"].Value));
                    StartCoroutine(LeaveHistory(wincoin, true));
                }
            }
        }
    }
    private IEnumerator LeaveHistory(string win, bool a)
    {
        //leave history pe toh problem nhi hai
        Debug.Log("######## leave histpry api &&&&&");
        Debug.Log("Leave Win Amount=" + win);
        GameManager.Instance.Historycalled = true;
        PlayerPrefs.SetInt("WINAMT", int.Parse(win));
        PlayerPrefs.SetString("WINAMT", win.ToString());

        string status = "";
        if (a)
        {
            status = "win";

        }
        else
        {
            status = "loss";

        }
        string seat = "2";

        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("status", status);
        form.AddField("bid_amount", PlayerPrefs.GetInt("EN"));
        if (int.Parse(win) != 0)
        {
            form.AddField("Win_amount", int.Parse
                (win) + PlayerPrefs.GetInt("EN"));
        }
        else
        {
            form.AddField("Win_amount", int.Parse
               (win));
        }
        form.AddField("game_name", PlayerPrefs.GetInt("HandCricket"));
        if (int.Parse(win) != 0)
        {
            form.AddField("loss_amount", 0);
        }
        else
        {
            form.AddField("loss_amount", PlayerPrefs.GetInt("EN"));
        }

        form.AddField("seat_limit", seat);
        if (GameManager.Instance.opponentsIDs[0].Contains("BOT"))
        {
            form.AddField("isOpponentBot", 0);
        }
        form.AddField("oppo1", opponent_name.text);
        form.AddField("oppo2", GameManager.Instance.Name2.ToString());
        form.AddField("oppo3", GameManager.Instance.Name3.ToString());


        string url = StaticStrings.baseURL + "api/player/playerhistory";  // ye api hai

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();


            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }

            else
            {

            }
        }
    }
    private IEnumerator UpdatePointsBot()
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", GameManager.Instance.opponentsNames[0]);

        form.AddField("points", p2_final_score);
        form.AddField("league_id", GameManager.Instance.league_id);

        Debug.Log("LeagueID:#" + GameManager.Instance.league_id);
        Debug.Log("PointsBot:#" + p2_final_score);


        string url = StaticStrings.baseURL + "api/player/updateleaguepointbot";  // ye api hai

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();


            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }

            else
            {

            }
        }
    }
    private IEnumerator UpdatePoints()
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));

        form.AddField("points", p1_final_score);
        form.AddField("league_id", GameManager.Instance.league_id);

        Debug.Log("LeagueID:#" + GameManager.Instance.league_id);
        Debug.Log("Points:#" + p1_final_score);


        string url = StaticStrings.baseURL + "api/player/updateleaguepoint";  // ye api hai

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();


            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }

            else
            {

            }
        }
    }
    public void SendDataToOpponent(int data)
    {
        photonView.RPC("ReceiveData", RpcTarget.Others, data);
    }

    [PunRPC]
    private void ReceiveData(int data)
    {
        Debug.Log("Received data: " + data + " from opponent.");
        player2_score = data;
        // Process received data here
    }
    public void ShowConfirmDialog()
    {
        GameManager.Instance.matchPlayerObject = matchPlayer;
        GameManager.Instance.backButtonMatchPlayers = backButtonMatchPlayers;
        // playerName.GetComponent<Text>().text = GameManager.Instance.nameMy;
        GameManager.Instance.MatchPlayersCanvas = MatchPlayersCanvas;

        Confirm_entry_text.text = "₹" + PlayerPrefs.GetInt("EN");
        ConfirmDialog.SetActive(true);

    }
    public void StartGame()

    {

        GameManager.Instance.opponentsIDs = new List<string>() { null, null, null };
        GameManager.Instance.gameSceneStarted = false;
        FindObjectOfType<PlayFabManager>().isInLobby = false;
        PhotonNetwork.KeepAliveInBackground = StaticStrings.photonDisconnectTimeoutLong;

        //GameManager.Instance.cueController.removeOnEventCall();
        PhotonNetwork.LeaveRoom();

        GameManager.Instance.playfabManager.roomOwner = false;
        GameManager.Instance.roomOwner = false;
        GameManager.Instance.resetAllData();
        GameManager.Instance.isHancricket = true;
        GameManager.Instance.type = MyGameType.TwoPlayer;
        GameManager.Instance.isLeague = false;
        GameManager.Instance.payoutCoins = PlayerPrefs.GetInt("EN");
        GameManager.Instance.firstplaceprize = GameManager.Instance.previousprizepool;
        GameManager.Instance.secondplaceprize = 0;
        if (GameManager.Instance.isLeague)
        {
            if (GameManager.Instance.type != MyGameType.Private)
            {
                startTimer();

                GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
                GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().setBackButton(true);

                FindAnyObjectByType<PlayFabManager>().JoinRoomAndStartGame();
            }
            else
            {
                botTimer.SetActive(false);

                if (GameManager.Instance.JoinedByID)
                {
                    Debug.Log("Joined by id!");
                    GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
                }
                else
                {
                    Debug.Log("Joined and created");
                    GameManager.Instance.playfabManager.CreatePrivateRoom();
                    GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
                }
            }
        }
        else
        {

            if (GameManager.Instance.TotalCoins >= GameManager.Instance.payoutCoins)
            {

                if (GameManager.Instance.type != MyGameType.Private)
                {
                    startTimer();

                    GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
                    GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().setBackButton(true);

                    FindAnyObjectByType<PlayFabManager>().JoinRoomAndStartGame();
                }
                else
                {
                    botTimer.SetActive(false);

                    if (GameManager.Instance.JoinedByID)
                    {
                        Debug.Log("Joined by id!");
                        GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
                    }
                    else
                    {
                        Debug.Log("Joined and created");
                        GameManager.Instance.playfabManager.CreatePrivateRoom();
                        GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
                    }
                }
            }
            else
            {
                GameManager.Instance.dialog.SetActive(true);
            }
        }
    }
    internal void startTimer()
    {
        if (GameManager.Instance.type == MyGameType.Private)
        {
            botTimer.SetActive(false);

        }
        else
        {
            botTimer.SetActive(true);

        }
        value = 60;
        botTimer.GetComponent<Text>().text = "Waiting for Opponent 60 sec.";
        CancelInvoke("startTimerForOTP");
        InvokeRepeating("startTimerForOTP", 1, 1);

    }
    internal int value = 60;
    internal void startTimerForOTP()
    {
        value--;
        TimeSpan timeSpanLeft = TimeSpan.FromSeconds(value);
        botTimer.GetComponent<Text>().text = "Waiting for Opponent " + timeSpanLeft.ToString(@"ss") + " sec.";
        if (value <= 0)
        {
            botNotice.SetActive(true);
            CancelInvoke("startTimerForOTP");

        }

    }
    public void OpenLeaderBoard()
    {
        StartCoroutine(LeagueprizeRank(GameManager.Instance.league_id));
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
    public void Vibrate()
    {
        //   Handheld.Vibrate();
    }
}
