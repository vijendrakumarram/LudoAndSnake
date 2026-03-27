using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    public GameObject WitdrawWindow, KYCWindow;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Withdraw()
    {
       string kyc = PlayerPrefs.GetString("KYC");
        if (kyc != "1")
        {
            KYCWindow.SetActive(true);
        }
        else
        {
            WitdrawWindow.SetActive(true) ;
        }
    }
}
