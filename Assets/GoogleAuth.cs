using AssemblyCSharp;
using Assets.PlayId.Scripts;
using Assets.PlayId.Scripts.Data;
using Assets.PlayId.Scripts.Enums;
using Firebase;
using Firebase.Auth;
using SimpleJSON;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


    public class GoogleAuth : MonoBehaviour
    {
    
        public Text AlertText,AlertDes;
        public InputField MobileNumberInput,ReferralCode;
        public GameObject mobilewindow, alertdialog,LoadingWindow;
        public string playername, playeremail;
        // Start is called before the first frame update
        void Start()
        {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                FirebaseApp app = FirebaseApp.DefaultInstance;
                Debug.Log("Firebase is ready");
            }
            else
            {
                Debug.LogError("Firebase dependencies not resolved: " + task.Result);
            }
        });

    }

        // Update is called once per frame
        void Update()
        {

        }
        public void SignInSinglePlatform()
        {
            PlayIdServices.Instance.Auth.SignIn(OnSignIn, platforms: Platform.Google);
        LoadingWindow.SetActive(true);
    }
        void OnSignIn(bool success, string error, User user)
        {
        playername = user.Name;
        playeremail = user.Email;
        Debug.Log("Playername" + playername);
        Debug.Log("Player email" + playeremail);

            if (success)
            {

         StartCoroutine(CheckUser(playeremail));
            }
        }

    public IEnumerator CheckUser(string email)
    {


        WWWForm form = new WWWForm();
        form.AddField("mobilenumber", email);

        string url = StaticStrings.baseURL + "api/mobile/checkuser";
        using (UnityWebRequest req = UnityWebRequest.Post(url, form))
        {

            yield return req.SendWebRequest();

            if (req.isHttpError || req.isNetworkError)
            {
                print(req.error.ToString());
                LoadingWindow.SetActive(false);
            }
            else if (req.downloadHandler.text.Length > 5)
            {
                JSONNode node = JSON.Parse(req.downloadHandler.text);
                if (node["message"].Value == "User Not Exist !")
                {
                    LoadingWindow.SetActive(false);

                    mobilewindow.SetActive(true);

                   


                }
                if (node["message"].Value == "User Already Exist !")
                {
                    LoadingWindow.SetActive(false);

                    PlayerPrefs.SetString("g_name", playername);
                    PlayerPrefs.SetString("N", playername);
                    PlayerPrefs.SetString("PID", node["playerid"].Value);
                    SceneManager.LoadScene("Home");
                    PlayerPrefs.SetString("ludodalsai", "yes");



                }
              
            }


        }

    }
    public void SaveProfile()
    {
        LoadingWindow.SetActive(true);
        if(MobileNumberInput.text.Length < 7)
        {
            alertdialog.SetActive(true);
            AlertText.text = "Invalid Mobile";
            AlertDes.text = "Please Enter Correct Mobile Number";
        }
        else
        {
            StartCoroutine(ProceedRegister());
        }
    }
    public IEnumerator ProceedRegister()
    {

        WWWForm form = new WWWForm();
        string deviceID = SystemInfo.deviceUniqueIdentifier;
        form.AddField("device_token", deviceID);
        form.AddField("email", playeremail);
        form.AddField("mobilenumber", MobileNumberInput.text);
        form.AddField("playername", playername);
        form.AddField("refer_code", ReferralCode.text);
        string url = StaticStrings.baseURL + "api/mobile/registration";
        print(url);
        using (UnityWebRequest req = UnityWebRequest.Post(url, form))
        {

            yield return req.SendWebRequest();

            if (req.isHttpError || req.isNetworkError)
            {
                Debug.Log(req.error.ToString());

            }
            else if (req.downloadHandler.text.Length > 5)
            {
                JSONNode node = JSON.Parse(req.downloadHandler.text);
                if (node["message"].Value == "User Created Successfully !")
                {


                    PlayerPrefs.SetString("g_name", playername);
                    PlayerPrefs.SetString("N", playername);
                    PlayerPrefs.SetString("PID", node["playerid"].Value);
                    GameManager.Instance.playfabManager.PlayFabId = PlayerPrefs.GetString("PID");
                    LoadingWindow.SetActive(false);
                    PlayerPrefs.SetString("ludodalsai", "yes");
                    SceneManager.LoadScene("Home");

                }
                if (node["message"].Value == "Invalid Refer Code")
                {
                    LoadingWindow.SetActive(false);
                    AlertText.text = "Alert..!";
                    AlertDes.text = "Invalid Refer Code";
                    alertdialog.SetActive(true);
                }
                if (node["message"].Value == "Something is wrong")
                {
                    LoadingWindow.SetActive(false);
                    AlertText.text = "Alert..!";
                    AlertDes.text = "Something is wrong!";
                    alertdialog.SetActive(true);
                }
            }


        }
    }
    public void SignOut()
    {
        PlayIdServices.Instance.Auth.SignOut(revokeAccessToken: false);
      
    }
 
}
