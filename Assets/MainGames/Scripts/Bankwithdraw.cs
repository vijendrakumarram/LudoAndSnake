using AssemblyCSharp;
using SimpleJSON;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Bankwithdraw : MonoBehaviour
{

    public GameObject WithdrawUPI, WIthdrawBank, AlertDialog;
    public Text alertdialog_txt, upi_balance, bank_balance;
    public TMP_InputField upiamount, bankamount, ifsc, ac_no, upiid_input;
    public string wb;
    // Start is called before the first frame update
    void Initialize()
    {
        int mw = PlayerPrefs.GetInt("MW");
        wb = PlayerPrefs.GetString("WB");
        upi_balance.text = "Available for Withdrawl Rs " + PlayerPrefs.GetString("WB");
        bank_balance.text = "Available for Withdrawl Rs " + PlayerPrefs.GetString("WB");


    }

    // Update is called once per frame
    void Update()
    {
        upi_balance.text = "Available for Withdrawl Rs " + PlayerPrefs.GetString("WB");
        bank_balance.text = "Available for Withdrawl Rs " + PlayerPrefs.GetString("WB");
        wb = PlayerPrefs.GetString("WB");
    }
    public void WithdrawNow(int a)
    {
        int mw = PlayerPrefs.GetInt("MW");
        string wb2 = PlayerPrefs.GetString("WB");
        if (PlayerPrefs.GetString("KYC") != "0")
        {
            if (a == 1)
            {
                if (ac_no.text == "")
                {
                    alertdialog_txt.text = "Please Enter Account Number";
                    AlertDialog.SetActive(true);
                }
                else if (int.Parse(bankamount.text) < mw)
                {
                    alertdialog_txt.text = "Minimum withdrawls is " + mw;
                    AlertDialog.SetActive(true);
                }
                else if (int.Parse(bankamount.text) > int.Parse(wb))
                {

                    alertdialog_txt.text = "Please Enter less than for equal to Available win Balance";
                    AlertDialog.SetActive(true);
                }
                else
                {
                    StartCoroutine(SendWithdrawdataBank());
                }
            }
            else
            {
                if (upiid_input.text == "")
                {
                    alertdialog_txt.text = "Please Enter UPI ID";
                    AlertDialog.SetActive(true);
                }
                else if (int.Parse(upiamount.text) < mw)
                {
                    alertdialog_txt.text = "Minimum withdrawls is " + mw;
                    AlertDialog.SetActive(true);
                }
                else if (int.Parse(upiamount.text) > int.Parse(wb))
                {

                    alertdialog_txt.text = "Please Enter less than for equal to Available win Balance";
                    AlertDialog.SetActive(true);
                }
                else
                {
                    StartCoroutine(SendWithdrawdataUPI());
                }
            }
        }
        else
        {
            alertdialog_txt.text = "Please Complete your KYC first";
            AlertDialog.SetActive(true);
        }

    }
    public IEnumerator SendWithdrawdataBank()
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        form.AddField("withdrawmethod", "bank");
        form.AddField("requestAmount", bankamount.text);
        form.AddField("ifsc", ifsc.text);
        form.AddField("wallet_number", PlayerPrefs.GetString("name"));
        form.AddField("account_number", ac_no.text);
        form.AddField("bank_name", "Bank");

        string url = StaticStrings.baseURL + "api/amount/withdraw";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "Final Amount Update")
                {

                    alertdialog_txt.text = "Payment Request Successfull";
                    AlertDialog.SetActive(true);


                }
                else if (jsonNode["notice"] == "Already Requested")
                {
                    alertdialog_txt.text = "Previous Request Pending , Please try after some time.";
                    AlertDialog.SetActive(true);


                }
                else
                {
                    alertdialog_txt.text = "Payment Request Unsuccessfull, Please try again.";
                    AlertDialog.SetActive(true);
                    Debug.Log("There is an error");
                }
                if (jsonNode["notice"] == "Final Amount Update")
                {

                    alertdialog_txt.text = "Payment Request Successfull";
                    AlertDialog.SetActive(true);



                }
                else if (jsonNode["notice"] == "Already Requested")
                {
                    alertdialog_txt.text = "Previous Request Pending , Please try after some time.";
                    AlertDialog.SetActive(true);

                }
                else
                {
                    alertdialog_txt.text = "Payment Request Unsuccessfull, Please try again.";
                    AlertDialog.SetActive(true);

                }


            }
        }

    }
    public IEnumerator SendWithdrawdataUPI()
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        form.AddField("withdrawmethod", "upi");
        form.AddField("requestAmount", upiamount.text);

        form.AddField("upi_id", upiid_input.text);


        string url = StaticStrings.baseURL + "api/amount/withdraw";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "Final Amount Update")
                {

                    alertdialog_txt.text = "Payment Request Successfull";
                    AlertDialog.SetActive(true);


                }
                else if (jsonNode["notice"] == "Already Requested")
                {
                    alertdialog_txt.text = "Previous Request Pending , Please try after some time.";
                    AlertDialog.SetActive(true);


                }
                else
                {
                    alertdialog_txt.text = "Payment Request Unsuccessfull, Please try again.";
                    AlertDialog.SetActive(true);
                    Debug.Log("There is an error");
                }
                if (jsonNode["notice"] == "Final Amount Update")
                {

                    alertdialog_txt.text = "Payment Request Successfull";
                    AlertDialog.SetActive(true);



                }
                else if (jsonNode["notice"] == "Already Requested")
                {
                    alertdialog_txt.text = "Previous Request Pending , Please try after some time.";
                    AlertDialog.SetActive(true);

                }
                else
                {
                    alertdialog_txt.text = "Payment Request Unsuccessfull, Please try again.";
                    AlertDialog.SetActive(true);

                }


            }
        }

    }
}
