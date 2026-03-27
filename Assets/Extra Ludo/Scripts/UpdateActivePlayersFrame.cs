using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

using Photon.Pun;

public class UpdateActivePlayersFrame : MonoBehaviour
{

    private string currentValue = "Player : 0";
    private Text text;
    // Use this for initialization
    void Start()
    {
        text = GetComponent<Text>();
        InvokeRepeating("CheckAndUpdatePlayersValue", 0.2f, 0.2f);
    }

    private void CheckAndUpdatePlayersValue()
    {

        text.text = "Players : " + PhotonNetwork.CountOfPlayers;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
