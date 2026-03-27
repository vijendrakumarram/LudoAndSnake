using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using SimpleJSON;
using AssemblyCSharp;
using UnityEngine.UI;

public class WebView : MonoBehaviour
{
    public UniWebView webView;
    public string pageToOpen = "";
    private string amt = "0";
    public TMP_InputField Amount, CouponCode;
    public Text StatusText, DialogText;
    public GameObject Dialog;
    public GameObject Paymentpopup;
    public Text PYSF;

    private string successURL;
    private string failURL;
    private bool iscoupon;

    void Start()
    {
        // Initialize WebView if not assigned in Inspector
        if (webView == null)
        {
            webView = gameObject.AddComponent<UniWebView>();
        }

        // Listen for WebView Events
        webView.OnPageFinished += OnPageFinished;
        webView.OnShouldClose += OnShouldClose;
    }

    public void SetMode(bool a)
    {
        iscoupon = a;
    }

    public void Paynow()
    {
        if (CouponCode.text != "")
        {
            iscoupon = true;
        }
        else
        {
            iscoupon = false;
        }
        Debug.Log("Iscoupon: " + iscoupon);

        if (!iscoupon)
        {
            if (Amount.text == "")
            {
                StatusText.text = "Please fill amount";
            }
            else if (int.Parse(Amount.text) >= 10)
            {
                OnOpenWebView(Amount.text);
            }
            else
            {
                StatusText.text = "Minimum Deposit Balance is 10";
            }
        }
        else
        {
            StartCoroutine(Checkcoupon());
        }
    }

    public void OnOpenWebView(string amount)
    {
        amt = amount;
        pageToOpen = StaticStrings.baseURL + "payments/index.php";
        string data = "?Player_ID=" + PlayerPrefs.GetString("PID") +
                      "&amount=" + amount +
                      "&name=" + PlayerPrefs.GetString("g_name") +
                      "&email=" + PlayerPrefs.GetString("g_email") +
                      "&phone=" + PlayerPrefs.GetString("phone");
        pageToOpen += data;

        if (!string.IsNullOrEmpty(pageToOpen))
        {
            if (webView == null)
            {
                webView = gameObject.AddComponent<UniWebView>(); // Re-create if destroyed
                webView.OnPageFinished += OnPageFinished;
                webView.OnShouldClose += OnShouldClose;
            }

            webView.Load(pageToOpen);
            webView.Show();
        }
    }

    void OnPageFinished(UniWebView view, int statusCode, string url)
    {
        Debug.Log($"Page loaded: {url} with status code: {statusCode}");

        if (url == StaticStrings.baseURL + "payment/success")
        {
            Debug.Log("Payment success, closing WebView.");
            webView.Hide();
        }
        else if (url == StaticStrings.baseURL + "payment/failed")
        {
            Debug.Log("Payment failed, closing WebView.");
            webView.Hide();
        }
    }

    bool OnShouldClose(UniWebView view)
    {
        Debug.Log("WebView is about to close.");
        webView.Hide(); // Instead of closing, hide the WebView to reopen it later
        return false; // Return false so WebView does not get destroyed
    }

    public void CheckStatus(string url)
    {
        successURL = StaticStrings.paymentURl + "/payment/success";
        failURL = StaticStrings.paymentURl + "/payment/failed";

        if (url == successURL)
        {
            PYSF.text = "Payment Successful!";
            webView.Hide();
            Paymentpopup.SetActive(true);
        }
        else if (url == failURL)
        {
            PYSF.text = "Payment Failed!";
            webView.Hide();
            Paymentpopup.SetActive(true);
        }
    }

    public void OpenTerms()
    {
        OpenNewWebView("https://ludowalagames.com/terms-condition");
    }

    public void OpenPrivacy()
    {
        OpenNewWebView("https://ludowalagames.com/privacy-policy");
    }

    public void OpenAbout()
    {
        OpenNewWebView("https://ludowalagames.com/about-us");
    }

    private void OpenNewWebView(string url)
    {
        if (webView == null)
        {
            webView = gameObject.AddComponent<UniWebView>();
            webView.OnShouldClose += OnShouldClose;
        }
        webView.Load(url);
        webView.Show();
    }

    public void Check(string type)
    {
        if (type == "F")
            PYSF.text = "Payment Failed!";
        else if (type == "P")
        {
            PYSF.text = "Payment Successful!";
            StartCoroutine(AddAmount(amt));
        }

        Paymentpopup.SetActive(true);
        amt = "0";
    }

    private IEnumerator AddAmount(string win)
    {
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("winamount", win);
        form.AddField("status", "win");
        form.AddField("wintype", "player");

        string url = StaticStrings.baseURL + "api/gameplay/status";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();

            if (!handshake.isNetworkError && !handshake.isHttpError)
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "User Win Status Update")
                {
                    PlayerPrefs.SetInt("Coins", int.Parse(jsonNode["totalcoin"].Value));
                }
            }
        }
    }

    public IEnumerator Checkcoupon()
    {
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("code", CouponCode.text);

        string url = StaticStrings.baseURL + "api/checkcoupon";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();

            if (!handshake.isNetworkError && !handshake.isHttpError)
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                DialogText.text = jsonNode["message"];
                Dialog.SetActive(true);
            }
            else
            {
                Debug.LogError(handshake.error);
            }
        }
    }

    void OnDestroy()
    {
        try
        {
            if (webView != null)
            {
                webView.OnPageFinished -= OnPageFinished;
                webView.OnShouldClose -= OnShouldClose;
            }
        }
        catch
        {
            Debug.LogError("Error while cleaning up WebView events.");
        }
    }
}
