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
            msg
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

        if (msg.senderName == PhotonNetwork.NickName)
        {
            RoomChatUI.instance.MakeMyMsg(msg);
        }
        else
        {
            RoomChatUI.instance.MakeOtherMsg(msg.message, msg.senderName);
        }
    }
}

[System.Serializable]
public class ChatMessage
{
    public string senderName;
    public string message;
    public string time;

    public ChatMessage(string sender, string msg)
    {
        senderName = sender;
        message = msg;
        time = System.DateTime.Now.ToString("HH:mm");
    }
}