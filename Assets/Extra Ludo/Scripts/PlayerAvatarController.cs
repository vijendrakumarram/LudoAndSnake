using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAvatarController : MonoBehaviour
{
    public GameObject Name;
    public GameObject Avatar;
    public GameObject Timer;
    public GameObject leftRoomObject;
    public GameObject MainObject;
    public GameObject Crown;
    public GameObject Position;
    public Sprite[] PositionSprites;
    public int Score = 0;
    public Text ScoreText;
    public GameObject Skips;
    [HideInInspector]
    public bool Active = true;
    [HideInInspector]
    public bool finished = false;
    public int skipsCOunt = -1;
    public AudioSource PlayerLeftRoomAudio;
    private bool isBot;  // New variable to check if this player is a bot

    // Use this for initialization
    void Start()
    {
        // Determine if this player is a bot by checking the ID
        // Assuming that bot IDs contain "_BOT"
        if (!GameManager.Instance.isTournament)
        {
          //  isBot = Name.GetComponent<TMP_Text>().text.Contains("_BOT");
        }
      

        if (isBot)
        {
            skipsCOunt = 0; // Ensure skip count is always zero for bots
        }

        Skips.SetActive(true);
        skipsCOunt = 0;

        Skips.transform.GetChild(0).GetComponent<Image>().color = Color.green;
        Skips.transform.GetChild(1).GetComponent<Image>().color = Color.green;
        Skips.transform.GetChild(2).GetComponent<Image>().color = Color.green;
        Skips.transform.GetChild(1).gameObject.SetActive(true);
        Skips.transform.GetChild(2).gameObject.SetActive(true);
        Skips.transform.GetChild(0).gameObject.SetActive(true);

        if (GameManager.Instance.isLocalPLay || GameManager.Instance.isLocalMultiplayer)
            Skips.SetActive(false);
    }

    #region Skips

    public void ShowSkips(bool mySkip)
    {
        if (GameManager.Instance.isLocalPLay || GameManager.Instance.isPlayingWithComputer || isBot)
            return;

        Skips.SetActive(true);
        GameManager.Instance.CountedSkip = true;

        UpdateSkipUI();
    }

    public void CountSkips(bool mySkip)
    {
        if (GameManager.Instance.isLocalPLay || GameManager.Instance.isLocalMultiplayer || isBot)
            return;

        Skips.SetActive(true);
        skipsCOunt++;
        GameManager.Instance.CountedSkip = true;

        UpdateSkipUI();

        if (skipsCOunt == 3)
        {
            if (mySkip)
            {
                finished = false;
                print("lostgame by skip");
                FindObjectOfType<GameGUIController>().LostGame();
            }
            else
            {
                GameManager.Instance.WonBySkip = true;
                print("won by skip");
                FindObjectOfType<GameGUIController>().GameOver();
            }
        }
    }

    private void UpdateSkipUI()
    {
        for (int i = 0; i < 3; i++)
        {
            if (i < skipsCOunt)
            {
                Skips.transform.GetChild(i).GetComponent<Image>().color = Color.red;
            }
            else
            {
                Skips.transform.GetChild(i).GetComponent<Image>().color = Color.green;
            }
            Skips.transform.GetChild(i).gameObject.SetActive(true);
        }
    }

    void Hide()
    {
        Skips.SetActive(false);
    }

    #endregion

    public void PlayerLeftRoom(bool won)
    {
        if (!finished)
        {
            PlayerLeftRoomAudio.Play();
            MainObject.transform.localScale = new Vector2(0.8f, 0.8f);
            leftRoomObject.SetActive(true);
        }
        FindObjectOfType<GameGUIController>().requiredToStart--;
        FindObjectOfType<GameGUIController>().ActivePlayersInRoom--;
        FindObjectOfType<GameGUIController>().CheckPlayersIfShouldFinishGame(won);
    }

    public void PlayerFinishedGame()
    {
        // Placeholder for when player finishes the game
    }

    public void setPositionSprite(int index)
    {
        Position.SetActive(true);
        Position.GetComponent<Image>().sprite = PositionSprites[index - 1];
    }
}
