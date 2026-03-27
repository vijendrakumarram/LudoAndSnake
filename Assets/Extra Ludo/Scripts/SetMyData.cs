using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class SetMyData : MonoBehaviour
{

    public GameObject avatar;
    public GameObject name;
    public GameObject matchCanvas;
    public GameObject controlAvatars;
    public GameObject backButton;
    public TMP_Text prizepool,gamename;


    // Use this for initialization


    public void MatchPlayer()
    {

        //name.GetComponent<Text>().text = GameManager.Instance.nameMy;
        if (GameManager.Instance.avatarMy != null)
            avatar.GetComponent<Image>().sprite = GameManager.Instance.avatarMy;
        name.GetComponent<Text>().text = PlayerPrefs.GetString("username","You");
        prizepool.text = "Prize: "+GameManager.Instance.firstplaceprize.ToString();
        if (GameManager.Instance.classicMode)
        {
            gamename.text = "Classic Ludo";
        }
        if (GameManager.Instance.isSankenLadder)
        {
            gamename.text = "Snake & Ladder";
        }
        if (GameManager.Instance.isPrivateLudoCheck)
        {
            gamename.text = "Play with Friends";
            GameManager.Instance.type = MyGameType.Private;
        }

        controlAvatars.GetComponent<ControlAvatars>().Reset();

    }

    public void setBackButton(bool active)
    {
        backButton.SetActive(active);
    }
}
