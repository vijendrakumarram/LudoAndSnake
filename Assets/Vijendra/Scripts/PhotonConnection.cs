using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Photon.Voice.PUN;

public class PhotonConnection : MonoBehaviourPunCallbacks
{
    public static PhotonConnection Instance;

    private void Awake()
    {
        // Singleton
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        Connect();
    }

    // ==============================
    // ?? CONNECT TO PHOTON
    // ==============================
    void Connect()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.NickName = "Player_" + Random.Range(1000, 9999);

        Debug.Log("Connecting...");
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to Master");

        PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("No Room ? Creating");

        PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = 4 }); 
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined Room: " + PhotonNetwork.CurrentRoom.Name);
        //PhotonVoiceNetwork.Instance.ConnectAndJoinRoom();
    }

    // ==============================
    // ?? CHAT SYSTEM
    // ==============================
    //public void SendChat(string msg)
    //{
    //    if (string.IsNullOrWhiteSpace(msg)) return;

    //    string sender = PhotonNetwork.NickName;

    //    photonView.RPC("ReceiveChat", RpcTarget.All, sender, msg);
    //}

    //[PunRPC]
    //void ReceiveChat(string sender, string msg)
    //{
    //    Debug.Log(sender + ": " + msg);

    //    // If you have UI
    //    if (Edverse.RoomChatUI.instance != null)
    //    {
    //        if (sender == PhotonNetwork.NickName)
    //            Edverse.RoomChatUI.instance.MakeMyMsg(msg);
    //        else
    //            Edverse.RoomChatUI.instance.MakeOtherMsg(msg, sender);
    //    }
    //}

    // ==============================
    // ?? QUICK TEST (PRESS ENTER)
    // ==============================
    //void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.Return))
    //    {
    //        SendChat("Hello from " + PhotonNetwork.NickName);
    //    }
    //}
}