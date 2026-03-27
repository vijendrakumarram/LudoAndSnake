using AssemblyCSharp;
using SimpleJSON;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class UpdateBankDetails : MonoBehaviour
{
    public InputField bankname, accountnumber, reaccountnumber, ifsc, holdername;
    public GameObject Alertwindow,BankDetailsWIndow;
    public Text AlertText;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void UpdateBank()
    {
        if (bankname.text != "" || accountnumber.text != "" || ifsc.text!="" || reaccountnumber.text !="" ||holdername.text!="")
        {
            if (accountnumber.text != reaccountnumber.text)
            {
                AlertText.text = "Account numbers not matched..!";
                Alertwindow.SetActive(true);
            }
            else if (accountnumber.text.Length<11 )
            {
                AlertText.text = "Please enter valid Account Number..!";
                Alertwindow.SetActive(true);
            }
            else if (ifsc.text.Length != 11)
            {
                AlertText.text = "Please enter valid IFSC Code..!";
                Alertwindow.SetActive(true);
            }
            else
            {
                StartCoroutine(SendBankdata());   
            }
        }
        else
        {
            AlertText.text = "Please fill all Details..!";
            Alertwindow.SetActive(true);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator SendBankdata()
    {
        
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        form.AddField("bankname", bankname.text);
        form.AddField("ac_no", accountnumber.text);
        form.AddField("ifsc", ifsc.text);
        form.AddField("holder", holdername.text);

        string url = StaticStrings.baseURL + "api/player/updatebank";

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
                AlertText.text = jsonNode["message"].ToString();
                Alertwindow.SetActive(true);
                BankDetailsWIndow.SetActive(false);

            }
        }

    }
}
