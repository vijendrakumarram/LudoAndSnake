using AssemblyCSharp;
using SimpleJSON;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Cricket_Contest : MonoBehaviour
{
    public GameObject cricketlistitemprefab;
    public Transform cricketlistitemHolder;
    private GameObject ritem;
    public GameObject NodataFound;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(GetCricketContestList());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator GetCricketContestList()
    {
        MyExtension.ClearChildren(cricketlistitemHolder);
        WWWForm form = new WWWForm();
       // form.AddField("type", type);
        string url = StaticStrings.baseURL + "api/player/getcricketcontest";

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


                if (jsonNode["cricketbidlist"].Count < 1)
                {
                    NodataFound.SetActive(true);
                }
                else
                {
                    NodataFound.SetActive(false);
                }



                for (int i = 0; i < jsonNode["cricketbidlist"].Count; i++)
                {
                    Debug.Log("-->" + jsonNode["cricketbidlist"][i]["entry_fee"]);
                    ritem = Instantiate(cricketlistitemprefab, cricketlistitemHolder);
                  
                    ritem.transform.GetChild(0).GetChild(0).GetComponent<Text>().text = Random.Range(2, 100) + "";
                    ritem.transform.GetChild(2).GetChild(0).GetComponent<Text>().text = "₹ " + jsonNode["cricketbidlist"][i]["prize_pool"];
                    ritem.transform.GetChild(1).GetChild(0).GetComponent<Text>().text = "₹ " + jsonNode["cricketbidlist"][i]["entry_fee"];
                   


                }
            }
        }

    }
}
