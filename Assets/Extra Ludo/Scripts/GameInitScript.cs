using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameInitScript : MonoBehaviour
{

    // Use this for initialization
    void Start()
    {




        if (GameManager.Instance.roomOwner)
        {
            PhotonNetwork.RaiseEvent(198, null, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);
        }
        else
        {

        }

    }

    // Update is called once per frame
    void Update()
    {

    }
}
