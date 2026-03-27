using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;


public class EnterPrivateCodeDialogController : MonoBehaviourPunCallbacks
{
    public GameObject inputField;
    public GameObject confirmationText;
    public GameObject joinButton;
    private Button join;
    private InputField field;
    public GameObject GameConfiguration;
    public GameObject failedDialog;

    private Dictionary<string, RoomInfo> cachedRoomList = new Dictionary<string, RoomInfo>();
    private bool waitingForRoomList = false;
    private string pendingRoomID = "";

    void OnEnable()
    {
        if (field != null)
            field.text = "";
        if (confirmationText != null)
            confirmationText.SetActive(false);
        if (join != null)
            join.interactable = false;
    }

    void Start()
    {
        field = inputField.GetComponent<InputField>();
        join = joinButton.GetComponent<Button>();
        join.interactable = false;

        // Automatically update room list
        PhotonNetwork.JoinLobby();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        cachedRoomList.Clear();
        foreach (RoomInfo room in roomList)
        {
            if (!room.RemovedFromList)
            {
                cachedRoomList[room.Name] = room;
            }
        }

        if (waitingForRoomList)
        {
            waitingForRoomList = false;
            TryJoinRoom();
        }
    }

    public void onValueChanged()
    {
        if (field.text.Length < 8)
        {
            confirmationText.SetActive(true);
            join.interactable = false;
        }
        else
        {
            confirmationText.SetActive(false);
            join.interactable = true;
        }
    }

    public void JoinByRoomID()
    {
        GameManager.Instance.JoinedByID = true;
        pendingRoomID = field.text;
        GameManager.Instance.matchPlayerObject.GetComponent<SetMyData>().MatchPlayer();
        Debug.Log("Attempting to fetch room properties for: " + pendingRoomID);

        if (!PhotonNetwork.InLobby)
        {
            Debug.Log("Not in a lobby! Joining lobby...");
            waitingForRoomList = true;
            PhotonNetwork.JoinLobby();
            return;
        }

        TryJoinRoom();
    }

    private void TryJoinRoom()
    {
        RoomInfo room = FindObjectOfType<PlayFabManager>().GetRoomByID(pendingRoomID);

        if (room != null)
        {
            if (room.CustomProperties.ContainsKey("type"))
            {
                int roomType = (int)room.CustomProperties["type"];
                GameManager.Instance.payoutCoins= (int)room.CustomProperties["pc"];
                GameManager.Instance.firstplaceprize = (int)room.CustomProperties["prize"];
                GameManager.Instance.Subtype = (roomType == 2) ? MyGameSubType.PrivateTwoPlayer : MyGameSubType.PrivateFourPlayer;
                Debug.Log("Room type retrieved: " + roomType);
            }
            else
            {
                Debug.LogError("Room type not found in properties!");
                return;
            }

            // Check coin requirement
            if (GameManager.Instance.TotalCoins >= GameManager.Instance.payoutCoins)
            {
                
                StartGame(GameManager.Instance.payoutCoins.ToString(), GameManager.Instance.firstplaceprize.ToString(), "0");
            }
            else
            {
                Debug.LogError("Not enough coins to join the room.");
            }
        }
        else
        {
            Debug.LogError("Room not found!");
        }
    }


    public void StartGame(string entry, string firstp, string secondp)
    {
        GameManager.Instance.type = MyGameType.Private;
        Debug.Log("Is Classic Mode: " + GameManager.Instance.classicMode);
        Debug.Log("Is Snake & Ladder Mode: " + GameManager.Instance.isSankenLadder);
        GameManager.Instance.playfabManager.roomOwner = false;
        GameManager.Instance.roomOwner = false;
        GameManager.Instance.resetAllData();

        Debug.Log("Start Game Entry: " + entry);
        PlayerPrefs.SetInt("EN", int.Parse(entry));
        PlayerPrefs.SetInt("WINAMT", int.Parse(firstp));
        PlayerPrefs.SetInt("WINAMT2", int.Parse(secondp));
        GameManager.Instance.payoutCoins = int.Parse(entry);
        GameManager.Instance.firstplaceprize = int.Parse(firstp);
        GameManager.Instance.secondplaceprize = int.Parse(secondp);

        if (GameManager.Instance.TotalCoins >= GameManager.Instance.payoutCoins)
        {
            if (GameManager.Instance.type != MyGameType.Private)
            {
                InitMenuScript.inst.startTimer();
                FindAnyObjectByType<PlayFabManager>().JoinRoomAndStartGame();
            }
            else
            {
                InitMenuScript.inst.botTimer.SetActive(false);

                if (GameManager.Instance.JoinedByID)
                {
                    Debug.Log("Joined by ID!");
                    PhotonNetwork.JoinRoom(pendingRoomID);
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
