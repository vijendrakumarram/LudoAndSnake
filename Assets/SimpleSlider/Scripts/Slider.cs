using AssemblyCSharp;
using SimpleJSON;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Assets.SimpleSlider.Scripts
{
    public class Slider : MonoBehaviour
    {
        [Header("Settings")]
        public List<Banner> Banners;
        public bool Random, fromurl;
        public bool Elastic = true;

        [Header("UI")]
        public Transform BannerGrid;
        public Button BannerPrefab;
        public Transform PaginationGrid;
        public Toggle PagePrefab;
        public HorizontalScrollSnap HorizontalScrollSnap;

        private float slideInterval = 3.0f;
        private string cacheDirectory;
        private string cacheDataFile;

        public void OnValidate()
        {
            GetComponent<ScrollRect>().content.GetComponent<GridLayoutGroup>().cellSize = GetComponent<RectTransform>().sizeDelta;
        }

        public IEnumerator Start()
        {
            cacheDirectory = Path.Combine(Application.persistentDataPath, "BannerCache");
            cacheDataFile = Path.Combine(cacheDirectory, "bannerData.json");

            if (!Directory.Exists(cacheDirectory))
            {
                Directory.CreateDirectory(cacheDirectory);
            }

            if (fromurl)
            {
                yield return StartCoroutine(GetBanner());
            }

            foreach (Transform child in BannerGrid)
            {
                Destroy(child.gameObject);
            }

            foreach (Transform child in PaginationGrid)
            {
                Destroy(child.gameObject);
            }

            foreach (var banner in Banners)
            {
                var instance = Instantiate(BannerPrefab, BannerGrid);
                var button = instance.GetComponent<Button>();
                button.onClick.RemoveAllListeners();

                if (string.IsNullOrEmpty(banner.Url))
                {
                    button.enabled = false;
                }
                else
                {
                    button.onClick.AddListener(() => { Application.OpenURL(banner.Url); });
                }

                instance.GetComponent<Image>().sprite = banner.Sprite;

                if (Banners.Count > 1)
                {
                    var toggle = Instantiate(PagePrefab, PaginationGrid);
                    toggle.group = PaginationGrid.GetComponent<ToggleGroup>();
                }
            }

            yield return null;

            HorizontalScrollSnap.Initialize(Random);
            HorizontalScrollSnap.GetComponent<ScrollRect>().movementType = Elastic ? ScrollRect.MovementType.Elastic : ScrollRect.MovementType.Clamped;

            StartCoroutine(AutoSlide());
        }

        private IEnumerator AutoSlide()
        {
            int count = 0;
            while (true)
            {
                yield return new WaitForSeconds(slideInterval);
                try
                {
                    HorizontalScrollSnap.SlideNext();
                    count++;
                    if (count >= Banners.Count)
                    {
                        count = 0;
                        HorizontalScrollSnap.GoToPanel(0);
                    }
                }
                catch { }
            }
        }

        private IEnumerator GetBanner()
        {
            Debug.Log("Sliding Banner Called");

            WWWForm form = new WWWForm();
            form.AddField("playerid", PlayerPrefs.GetString("PID"));
            string url = StaticStrings.baseURL + "api/player/banners";

            using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
            {
                yield return handshake.SendWebRequest();
                Debug.Log(handshake.downloadHandler.text);

                if (handshake.isHttpError || handshake.isNetworkError)
                {
                    Debug.Log(handshake.error.ToString());
                }
                else
                {
                    JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                    if (jsonNode["banners"].Count < 1)
                    {
                        Debug.Log("No banners available");
                    }
                    else
                    {
                        Debug.Log("Get Banner Data Success");
                        string newBannerData = jsonNode["banners"].ToString();
                        string cachedBannerData = File.Exists(cacheDataFile) ? File.ReadAllText(cacheDataFile) : "";

                        if (newBannerData == cachedBannerData)
                        {
                            Debug.Log("No new banners, using cached images");
                            yield break;
                        }
                        File.WriteAllText(cacheDataFile, newBannerData);
                        Banners.Clear();

                        for (int i = 0; i < jsonNode["banners"].Count; i++)
                        {
                            string mediaUrl = jsonNode["banners"][i]["url"];
                            string targetUrl = jsonNode["banners"][i]["target_url"];
                            string fileName = Path.GetFileName(mediaUrl);
                            string localPath = Path.Combine(cacheDirectory, fileName);

                            if (File.Exists(localPath))
                            {
                                byte[] imageBytes = File.ReadAllBytes(localPath);
                                Texture2D tex = new Texture2D(2, 2);
                                tex.LoadImage(imageBytes);
                                Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                                Banners.Add(new Banner { Sprite = sprite, Url = targetUrl });
                            }
                            else
                            {
                                UnityWebRequest request = UnityWebRequestTexture.GetTexture(mediaUrl);
                                yield return request.SendWebRequest();

                                if (request.isNetworkError || request.isHttpError)
                                {
                                    Debug.Log(request.error);
                                }
                                else
                                {
                                    Texture2D tex = ((DownloadHandlerTexture)request.downloadHandler).texture;
                                    Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                                    Banners.Add(new Banner { Sprite = sprite, Url = targetUrl });

                                    byte[] imageBytes = tex.EncodeToPNG();
                                    File.WriteAllBytes(localPath, imageBytes);
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}