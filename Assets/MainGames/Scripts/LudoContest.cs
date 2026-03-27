using AssemblyCSharp;
using SimpleJSON;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class LudoContest : MonoBehaviour
{
    public GameObject ludolistitemprefab;
    public Transform ludolistitemHolder;
    public GameObject noDataFound;
    private GameObject ritem;
    private string type="ALL";
    // Start is called before the first frame update
    void Start()
    {
       
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ALLContest()
    {
        type = "ALL";
        StartCoroutine(GetLudoContestList());
       
    }
    public void V1Conterst()
    {
        GameManager.Instance.type = MyGameType.TwoPlayer;
        GameManager.Instance.requiredPlayers = 2;
        type = "1";
        StartCoroutine(GetLudoContestList());


    }
    public void V3Conterst()
    {
        GameManager.Instance.type = MyGameType.FourPlayer;
        GameManager.Instance.requiredPlayers = 4;
          type = "3";
        StartCoroutine(GetLudoContestList());

    }
    public IEnumerator GetLudoContestList()
    {
        MyExtension.ClearChildren(ludolistitemHolder);
        WWWForm form = new WWWForm();
        form.AddField("type", type);
        string url = StaticStrings.baseURL + "api/player/getludocontest";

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


                try
                {
                    if (jsonNode["ludobidlist"].Count < 1)
                    {
                        noDataFound.SetActive(true);
                    }
                    else
                    {
                        noDataFound.SetActive(false);
                    }
                }catch
                {

                }


                for (int i = 0; i < jsonNode["ludobidlist"].Count; i++)
                {
                    Debug.Log("-->" + jsonNode["ludobidlist"][i]["entry_fee"]);
                    ritem = Instantiate(ludolistitemprefab, ludolistitemHolder);

                    
                    //ritem.GetComponent<TableData>().SetData(jsonNode["ludobidlist"][i]["entry_fee"], jsonNode["ludobidlist"][i]["first_prize"], jsonNode["ludobidlist"][i]["second_prize"], jsonNode["ludobidlist"][i]["game_type"],"","", "");

                    ritem.transform.GetChild(0).GetChild(0).GetComponent<Text>().text = "1 VS " + jsonNode["ludobidlist"][i]["game_type"] + " Players";
                    ritem.transform.GetChild(2).GetChild(0).GetComponent<Text>().text = "₹ " + jsonNode["ludobidlist"][i]["entry_fee"];
                    ritem.transform.GetChild(1).GetChild(0).GetComponent<Text>().text = "₹ " + (int.Parse(jsonNode["ludobidlist"][i]["first_prize"]) + int.Parse(jsonNode["ludobidlist"][i]["second_prize"]));
                }
            }
        }

    }
}
