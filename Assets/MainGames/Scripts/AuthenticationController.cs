using AssemblyCSharp;
using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Keep these ONLY if you need FCM device token for notifications.
// Remove the two using lines and the Start() block if you don't need FCM.
using Firebase.Messaging;
using Firebase.Extensions;

public class AuthenticationController : MonoBehaviour
{
    [Header("Authkey Settings (ONLY API USED)")]
    // ⚠️ In production, DO NOT hardcode this. Proxy via your backend.
    public string AUTHKEY = "9e8fc1686d3c03f2";
    public string AUTHKEY_SID = "26038";
    public string AUTHKEY_COUNTRY_CODE = "91";
    public string AUTHKEY_NAME = "Authkey OTP Message";
    private string lastPhoneTarget = null;

    [Tooltip("OTP length for generation if not forcing a fixed OTP.")]
    public int otpLength = 5;

    [Tooltip("Set to non-empty ONLY for testing. If set, that exact OTP is sent and expected.")]
    public string forceFixedOtp = ""; // e.g., "12345" (testing only)

    [Header("UI Refs")]
    public InputField Loginphone, SignupPhone, SignupName, SingupEmail, ReferralCode;
    public GameObject LoginWindow, SignupWindow, OTPWindow, DialohBox, LoadingWindow, Keyboard;
    public InputField otpField;
    public Toggle check;
    public Text Dialogtitle, DilogDescription, Example;
    public Text Timer;
    public GameObject resentbtn;

    [Header("Flow state")]
    public int publicmode; // 1=Login, 2=Signup
    private float timercount = 60f;
    public bool resendcheck = true; // when true → cooldown running
    private string username, playerid;
    private string devicetoken;

    // Local OTP tracking (since we ONLY use the send API)
    private string lastSentOtp = null;

    // Use absolute UTC epoch so it survives app pause/resume and device time quirks
    private long lastOtpExpiresAtEpoch = 0; // seconds since epoch (UTC)
    private const int OTP_TTL_SECONDS = 300; // 5 minutes

    // Debounce for verify button
    private bool verifyInFlight = false;

    // PlayerPrefs keys for persistence
    private const string OTP_KEY_CODE = "otp:last";
    private const string OTP_KEY_EXP = "otp:exp_epoch";

    void Start()
    {
        // Keep FCM token if you need it. Remove this block if not required.
        FirebaseMessaging.GetTokenAsync().ContinueWithOnMainThread(tokenTask =>
        {
            if (tokenTask.IsCompleted && !tokenTask.IsFaulted)
            {
                string fcmToken = tokenTask.Result;
                Debug.Log("FCM Token: " + fcmToken);
                PlayerPrefs.SetString("FCM", fcmToken);
                devicetoken = fcmToken;
            }
        });

        // Restore OTP state (in case app resumed/restarted before verify)
        lastSentOtp = PlayerPrefs.GetString(OTP_KEY_CODE, null);
        var expStr = PlayerPrefs.GetString(OTP_KEY_EXP, "0");
        if (!long.TryParse(expStr, out lastOtpExpiresAtEpoch))
            lastOtpExpiresAtEpoch = 0;
    }

    void Update()
    {
        // Resend cooldown timer
        if (resendcheck)
        {
            if (timercount > 0f)
            {
                timercount -= Time.deltaTime;
                if (Timer != null) Timer.text = Mathf.Ceil(timercount) + " Secs";
            }
            else
            {
                timercount = 0f;
                if (Timer != null) Timer.text = "Resend";
                resendcheck = false;
            }
        }

        // Enable/disable the resend button to match the timer
        if (resentbtn != null)
        {
            var btn = resentbtn.GetComponent<Button>();
            if (btn != null) btn.interactable = !resendcheck;
        }
    }

    // ===================== Entry Points =====================
    public void Login()
    {
        publicmode = 1;
        if (string.IsNullOrEmpty(Loginphone.text))
        {
            Alert("Alert..!", "Please Enter PhoneNumber");
            return;
        }
        if (Loginphone.text.Length < 10)
        {
            Alert("Alert..!", "Please Enter 10 Digit Phone Number");
            return;
        }

        if (LoadingWindow != null) LoadingWindow.SetActive(true);
        StartCoroutine(CheckUser(Loginphone.text, 1));
    }

    public void Signup()
    {
        if (check == null || !check.isOn)
        {
            Alert("Alert..!", "Please Accept Terms & Condition");
            return;
        }

        publicmode = 2;
        if (string.IsNullOrEmpty(SignupPhone.text) || string.IsNullOrEmpty(SignupName.text))
        {
            Alert("Alert..!", "Please Fill All Details");
            return;
        }

        if (LoadingWindow != null) LoadingWindow.SetActive(true); // prevents double clicks
        StartCoroutine(CheckUser(SignupPhone.text, 2));
    }
    // ========================================================

    // Single path: SEND OTP via Authkey request API
    public void SendSMS(string contactNo)
    {
        lastPhoneTarget = contactNo;
        Debug.Log("[OTP] Sending OTP via Authkey to: " + contactNo);
        if (LoadingWindow != null) LoadingWindow.SetActive(true);
        StartCoroutine(SendOtpViaAuthkey(contactNo));
    }

    // Single path: VERIFY OTP locally (matches what we sent)
    public void VerifyOTP()
    {
        if (verifyInFlight) return; // debounce
        verifyInFlight = true;
        Debug.Log("[OTP] VerifyOTP clicked");

        try
        {
            if (otpField == null)
            {
                if (LoadingWindow != null) LoadingWindow.SetActive(false);
                Debug.LogError("[OTP] otpField is null (UI wiring issue?)");
                Alert("Error", "OTP field not found. Please reopen the OTP screen.");
                return;
            }

            // Normalize input (removes spaces/ZW chars, maps any Unicode digits → ASCII 0-9)
            string entered = NormalizeDigits(otpField.text);
            if (string.IsNullOrEmpty(entered))
            {
                if (LoadingWindow != null) LoadingWindow.SetActive(false);
                Alert("Alert..!", "Please enter OTP");
                return;
            }

            // Restore persisted OTP state if needed
            if (string.IsNullOrEmpty(lastSentOtp))
                lastSentOtp = PlayerPrefs.GetString(OTP_KEY_CODE, "");

            if (lastOtpExpiresAtEpoch == 0)
            {
                var expStr = PlayerPrefs.GetString(OTP_KEY_EXP, "0");
                long.TryParse(expStr, out lastOtpExpiresAtEpoch);
            }

            if (string.IsNullOrEmpty(lastSentOtp) || UnixNow() > lastOtpExpiresAtEpoch)
            {
                if (LoadingWindow != null) LoadingWindow.SetActive(false);
                Alert("OTP Error", "OTP expired. Please resend.");
                return;
            }

            string expected = NormalizeDigits(lastSentOtp);

            if (LoadingWindow != null) LoadingWindow.SetActive(true);

            if (entered.Equals(expected))
            {
                Debug.Log("[OTP] Verified OK");
                ClearPersistedOtp();
                CompleteLoginOrSignup();  // handles scene load / next step
            }
            else
            {
                if (LoadingWindow != null) LoadingWindow.SetActive(false);
                Debug.LogWarning($"[OTP] Mismatch. Entered={entered} Expected={expected}");
                Alert("Alert..!", "Incorrect OTP. Please try again.");
            }
        }
        catch (Exception ex)
        {
            if (LoadingWindow != null) LoadingWindow.SetActive(false);
            Debug.LogError("VerifyOTP Exception: " + ex);
            Alert("Error", "Something went wrong. Please try again.");
        }
        finally
        {
            verifyInFlight = false;
        }
    }

    // ==================== Server Checks =====================
    public IEnumerator CheckUser(string number, int mode)
    {
        WWWForm form = new WWWForm();
        form.AddField("mobilenumber", number);

        string url = StaticStrings.baseURL + "api/mobile/checkuser";
        using (UnityWebRequest req = UnityWebRequest.Post(url, form))
        {
            yield return req.SendWebRequest();

            if (req.isHttpError || req.isNetworkError)
            {
                Debug.LogError("[CheckUser] " + req.error);
                if (LoadingWindow != null) LoadingWindow.SetActive(false);
                yield break;
            }

            if (req.downloadHandler.text.Length > 5)
            {
                JSONNode node = JSON.Parse(req.downloadHandler.text);
                string msg = node["message"].Value;

                if (msg == "User Not Exist !")
                {
                    if (mode == 2)
                    {
                        SendSMS(SignupPhone.text);
                    }
                    else
                    {
                        if (LoadingWindow != null) LoadingWindow.SetActive(false);
                        Alert("Alert..!", "User Not Exist !");
                    }
                }
                else if (msg == "User Already Exist !")
                {
                    if (mode == 2)
                    {
                        if (LoadingWindow != null) LoadingWindow.SetActive(false);
                        Alert("Alert..!", "This Mobile Number Already in Use..!");
                    }
                    else
                    {
                        username = node["playername"].Value;
                        playerid = node["playerid"].Value;
                        SendSMS(Loginphone.text);
                    }
                }
                else if (msg == "User Banned")
                {
                    if (LoadingWindow != null) LoadingWindow.SetActive(false);
                    Alert("Alert..!", "User Banned!");
                }
                else if (msg == "User Used Diffrent Device")
                {
                    if (LoadingWindow != null) LoadingWindow.SetActive(false);
                    Alert("Alert..!", "User Used Different Device");
                }
                else
                {
                    if (LoadingWindow != null) LoadingWindow.SetActive(false);
                    Alert("Alert..!", msg);
                }
            }
            else
            {
                if (LoadingWindow != null) LoadingWindow.SetActive(false);
                Alert("Alert..!", "Unexpected server response.");
            }
        }
    }
    // ========================================================

    // ==================== Registration ======================
    public IEnumerator ProceedRegister()
    {
        WWWForm form = new WWWForm();
        form.AddField("device_token", devicetoken);
        form.AddField("email", SingupEmail.text);
        form.AddField("mobilenumber", SignupPhone.text);
        form.AddField("playername", SignupName.text);
        form.AddField("refer_code", ReferralCode.text);

        string url = StaticStrings.baseURL + "api/mobile/registration";
        using (UnityWebRequest req = UnityWebRequest.Post(url, form))
        {
            yield return req.SendWebRequest();

            if (req.isHttpError || req.isNetworkError)
            {
                Debug.LogError("[ProceedRegister] " + req.error);
                yield break;
            }

            if (req.downloadHandler.text.Length > 5)
            {
                JSONNode node = JSON.Parse(req.downloadHandler.text);
                string msg = node["message"].Value;

                if (msg == "User Created Successfully !")
                {
                    PlayerPrefs.SetString("g_name", SignupName.text);
                    PlayerPrefs.SetString("N", SignupName.text);
                    PlayerPrefs.SetString("PID", node["playerid"].Value);

                    if (GameManager.Instance != null && GameManager.Instance.playfabManager != null)
                        GameManager.Instance.playfabManager.PlayFabId = PlayerPrefs.GetString("PID");

                    if (LoadingWindow != null) LoadingWindow.SetActive(false);
                    PlayerPrefs.SetString("khelmaster", "yes");
                    SceneManager.LoadScene("Home");
                }
                else if (msg == "Invalid Refer Code")
                {
                    if (LoadingWindow != null) LoadingWindow.SetActive(false);
                    Alert("Alert..!", "Invalid Refer Code");
                }
                else
                {
                    if (LoadingWindow != null) LoadingWindow.SetActive(false);
                    Alert("Alert..!", string.IsNullOrEmpty(msg) ? "Something is wrong!" : msg);
                }
            }
        }
    }
    // ========================================================

    // ===================== Authkey SEND ONLY ======================
    IEnumerator SendOtpViaAuthkey(string mobile)
    {
        // Generate OTP locally (or use forced fixed OTP for testing)
        string otpToSend = string.IsNullOrEmpty(forceFixedOtp) ? GenerateOtp(otpLength) : forceFixedOtp;
        lastSentOtp = otpToSend;
        lastOtpExpiresAtEpoch = UnixNow() + OTP_TTL_SECONDS;

        // Persist in case the app gets paused/restarted before verify
        PlayerPrefs.SetString(OTP_KEY_CODE, lastSentOtp);
        PlayerPrefs.SetString(OTP_KEY_EXP, lastOtpExpiresAtEpoch.ToString());
        PlayerPrefs.Save();

        // Build URL exactly like your example (but with dynamic mobile + otp)
        // https://api.authkey.io/request?authkey=...&mobile=...&country_code=91&sid=26038&name=Authkey%20OTP%20Message&otp=12345
        var qs = new System.UriBuilder("https://api.authkey.io/request");
        var query = new List<string>
        {
            "authkey="      + UnityWebRequest.EscapeURL(AUTHKEY),
            "mobile="       + UnityWebRequest.EscapeURL(mobile),
            "country_code=" + UnityWebRequest.EscapeURL(AUTHKEY_COUNTRY_CODE),
            "sid="          + UnityWebRequest.EscapeURL(AUTHKEY_SID),
            "name="         + UnityWebRequest.EscapeURL(AUTHKEY_NAME),
            "otp="          + UnityWebRequest.EscapeURL(otpToSend)
        };
        qs.Query = string.Join("&", query);

        using (UnityWebRequest req = UnityWebRequest.Get(qs.Uri))
        {
            yield return req.SendWebRequest();
            if (LoadingWindow != null) LoadingWindow.SetActive(false);

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Authkey send failed: " + req.error);
                Alert("OTP Error", "Network error: " + req.error);
                yield break;
            }

            Debug.Log("Authkey Send Response: " + req.downloadHandler.text);

            // Show OTP UI (do NOT hide login/signup window as per your requirement)
            if (OTPWindow != null) OTPWindow.SetActive(true);

            // Prepare the input field for all devices/keyboards
            if (otpField != null)
            {
                otpField.text = string.Empty;
                otpField.characterLimit = otpLength > 0 ? otpLength : 5;
                otpField.contentType = InputField.ContentType.IntegerNumber;
                otpField.ForceLabelUpdate();
            }

            // Reset resend cooldown
            resendcheck = true;
            timercount = 60f;
        }
    }
    // ===============================================================

    // ====================== Helpers =========================
    private string GenerateOtp(int len)
    {
        if (len <= 0) len = 5;
        StringBuilder sb = new StringBuilder(len);
        for (int i = 0; i < len; i++)
        {
            sb.Append(UnityEngine.Random.Range(0, 10)); // 0-9
        }
        return sb.ToString();
    }

    private static long UnixNow()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    // Strips spaces, hyphens, underscores, zero-width chars, NBSP
    // Converts any Unicode digit (e.g., Devanagari/Arabic) to ASCII 0-9
    private string NormalizeDigits(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        var sb = new StringBuilder(s.Length);

        foreach (var ch in s)
        {
            // Ignore whitespace, dashes, underscores, zero-width, non-breaking space
            if (char.IsWhiteSpace(ch) || ch == '-' || ch == '–' || ch == '_' ||
                ch == '\u200B' || ch == '\u200C' || ch == '\u200D' || ch == '\u00A0')
                continue;

            if (char.IsDigit(ch))
            {
                int d = (int)char.GetNumericValue(ch);
                if (d >= 0 && d <= 9) sb.Append((char)('0' + d));
            }
            // ignore non-digits
        }
        return sb.ToString();
    }

    private void ClearPersistedOtp()
    {
        lastSentOtp = null;
        lastOtpExpiresAtEpoch = 0;
        PlayerPrefs.DeleteKey(OTP_KEY_CODE);
        PlayerPrefs.DeleteKey(OTP_KEY_EXP);
        PlayerPrefs.Save();
    }

    private void CompleteLoginOrSignup()
    {
        PlayerPrefs.SetString("g_name", publicmode == 1 ? username : SignupName.text);
        PlayerPrefs.SetString("N", publicmode == 1 ? username : SignupName.text);
        if (publicmode == 1)
        {
            PlayerPrefs.SetString("PID", playerid);
        }

        if (GameManager.Instance != null && GameManager.Instance.playfabManager != null)
            GameManager.Instance.playfabManager.PlayFabId = PlayerPrefs.GetString("PID");

        if (LoadingWindow != null) LoadingWindow.SetActive(false);
        if (publicmode == 1)
        {
            SceneManager.LoadScene("Home");
            PlayerPrefs.SetString("funskill", "yes");
        }
        else
        {
            StartCoroutine(ProceedRegister());
        }
    }

    private void Alert(string title, string desc)
    {
        if (Dialogtitle != null) Dialogtitle.text = title;
        if (DilogDescription != null) DilogDescription.text = desc;
        if (DialohBox != null) DialohBox.SetActive(true);
    }
    // ========================================================

    public void ResendSMS()
    {
        // Block while cooldown is active
        if (resendcheck)
        {
            Alert("Please wait", "You can resend OTP in " + Mathf.Ceil(timercount) + " seconds.");
            return;
        }

        // Pick the target number based on current flow (1=Login, 2=Signup)
        string mobile = null;
        if (publicmode == 1 && Loginphone != null) mobile = Loginphone.text.Trim();
        if (publicmode == 2 && SignupPhone != null) mobile = SignupPhone.text.Trim();

        if (string.IsNullOrEmpty(mobile) || mobile.Length < 10)
        {
            Alert("Alert..!", "Enter a valid 10-digit mobile number first.");
            return;
        }

        // Clear previously typed OTP (to avoid confusion)
        if (otpField != null) otpField.text = string.Empty;

        // Reuse your existing send path (this will also reset cooldown/timer in the coroutine)
        SendSMS(mobile);

        // Immediately disable the button; Update() will re-enable after cooldown
        if (resentbtn != null)
        {
            var btn = resentbtn.GetComponent<Button>();
            if (btn != null) btn.interactable = false;
        }
    }
}
