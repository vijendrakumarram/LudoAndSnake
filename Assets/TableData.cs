using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TableData : MonoBehaviourPunCallbacks
{
    public Text EnrtyText, Confirm_entry_text, room_idtext, LeagueidText;
    public TMP_Text Wintext;
    private int Entry, Win1, Win2;
    private int opponent;
    private string Leagueid, RoomIDValue, GameMode, cid;
    public Text Heading;

    public string ContestId { get; private set; }

    void Start()
    {
    }

    public void SankenLadder()
    {
        GameManager.Instance.isSankenLadder = true;
        GameManager.Instance.classicMode = false;
        GameManager.Instance.isPrivateLudoCheck = false;
        GameManager.Instance.isTournament = false;
        GameManager.Instance.isSnakeTournament = false;
    }

    public void QuickMode()
    {
        GameManager.Instance.isSankenLadder = false;
        GameManager.Instance.classicMode = false;
        GameManager.Instance.isPrivateLudoCheck = false;
        GameManager.Instance.isTournament = false;
        GameManager.Instance.isSnakeTournament = false;
    }

    public void isLudoClassic()
    {
        GameManager.Instance.isSankenLadder = false;
        GameManager.Instance.classicMode = true;
        GameManager.Instance.isPrivateLudoCheck = false;
        GameManager.Instance.isTournament = false;
        GameManager.Instance.isSnakeTournament = false;
    }

    public void isLudoPrivate()
    {
        GameManager.Instance.isSankenLadder = false;
        GameManager.Instance.classicMode = false;
        GameManager.Instance.isPrivateLudoCheck = true;
        GameManager.Instance.isTournament = false;
        GameManager.Instance.isSnakeTournament = false;
        GameManager.Instance.type = MyGameType.Private;

    }
    public void isTournament()
    {
        GameManager.Instance.isSankenLadder = false;
        GameManager.Instance.classicMode = false;
        GameManager.Instance.isPrivateLudoCheck = false;
        GameManager.Instance.isTournament = true;
        GameManager.Instance.isSnakeTournament = false;

    }

    public void League(bool a)
    {
        GameManager.Instance.isLeague = a;
    }

    public void SetData(int enrty, int first, int second, string head, string league_id, string room_id, string c_id)
    {
        ContestId = c_id;
        Debug.Log("C_ID" + c_id);
        Entry = enrty;
        Win1 = first;
        Win2 = second;
        try
        {
            opponent = int.Parse(head);
        }
        catch { }
        Leagueid = league_id;
        RoomIDValue = room_id;
        GameMode = head;
        cid = c_id;
    }

   

 
}