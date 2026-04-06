using Edverse;
using Photon.Pun;
using UnityEngine;

public class ChatManager : MonoBehaviourPun
{
    public static ChatManager Instance { get; private set; }

    private void Awake()
    {
        // Singleton Fix
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // optional
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Called from UI
    public void SendChatMessage(string msg)
    {
        if (string.IsNullOrWhiteSpace(msg)) return;


        Debug.Log(PhotonNetwork.NickName);

        ChatMessage chatMsg = new ChatMessage(
            PhotonNetwork.NickName,
            msg,
            PhotonNetwork.LocalPlayer.ActorNumber
        );

        string json = JsonUtility.ToJson(chatMsg);

        photonView.RPC("ReceiveMessage", RpcTarget.All, json);
    }

    [PunRPC]
    void ReceiveMessage(string json)
    {
        ChatMessage msg = JsonUtility.FromJson<ChatMessage>(json);

        // Safety check
        if (RoomChatUI.instance == null) return;

        if (msg.actorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
        {
            RoomChatUI.instance.MakeMyMsg(msg);
        }
        else
        {
            RoomChatUI.instance.MakeOtherMsg(msg);
        }
    }
}

[System.Serializable]
public class ChatMessage
{
    public string senderName;
    public string message;
    public string time;
    public int actorNumber;

    public ChatMessage(string sender, string msg, int actorNumber)
    {
        senderName = sender;
        message = msg;
        time = System.DateTime.Now.ToString("HH:mm");
        this.actorNumber = actorNumber;
    }
}