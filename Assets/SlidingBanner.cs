using AssemblyCSharp;
using Assets.SimpleSlider.Scripts;
using SimpleJSON;
using System.Collections;
using UnityEngine;

using UnityEngine.Networking;
using UnityEngine.UI;

public class SlidingBanner : MonoBehaviour
{
    public float slideSpeed = 1.0f; // Speed of the sliding animation
    public float waitTime = 2.0f;   // Time to wait on each banner before sliding to the next
    public GameObject Bannerprefab;
    public Transform banneritemHolder;
    private GameObject banner_item;
    private RectTransform bannerContainer; // The RectTransform of the container holding the banners
    private int bannerCount;               // Total number of banner images
    private float bannerWidth;             // Width of each banner
    private Vector2 startAnchoredPosition; // Initial position of the banner container

    void Start()
    {
        StartCoroutine(GetBanner());
        bannerContainer = GetComponent<RectTransform>();
        bannerCount = bannerContainer.childCount;


    }




    public IEnumerator GetBanner()
    {
        Debug.Log("Sliding Banner Called");
        MyExtension.ClearChildren(banneritemHolder);
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID"));
        string url = StaticStrings.baseURL + "api/player/banners";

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



                if (jsonNode["banners"].Count < 1)
                {

                }
                else
                {
                    Debug.Log("Get Banner Data Success");

                    for (int i = 0; i < jsonNode["banners"].Count; i++)
                    {
                        banner_item = Instantiate(Bannerprefab, banneritemHolder);

                        string MediaUrl = jsonNode["banners"][i]["url"];
                        string targeturl = jsonNode["banners"][i]["target_url"];
                        UnityWebRequest request = UnityWebRequestTexture.GetTexture(MediaUrl);
                        yield return request.SendWebRequest();
                        if (request.isNetworkError || request.isHttpError)
                            Debug.Log(request.error);
                        else
                        {
                            Texture2D tex = ((DownloadHandlerTexture)request.downloadHandler).texture;
                            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(tex.width / 2, tex.height / 2));
                            try
                            {
                                banner_item.transform.GetComponent<Image>().overrideSprite = sprite;
                                var button = banner_item.transform.GetComponent<Button>();

                                button.onClick.RemoveAllListeners();

                                if (string.IsNullOrEmpty(targeturl))
                                {
                                    button.enabled = false;
                                }
                                else
                                {
                                    button.onClick.AddListener(() => { Application.OpenURL(targeturl); });
                                }
                            }
                            catch
                            {

                            }
                          
                          

                        }
                    }
                }
            }
        }

    }
}
