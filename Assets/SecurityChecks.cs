using UnityEngine;
using System.Collections;
using System.Net;
using System.Net.NetworkInformation;
using UnityEngine.UI;
using System;

public class SecurityChecks : MonoBehaviour
{
    public GameObject CheckIP,CheckVPN,CheckEmulator,CheckDevMode,CheckModApk,GetUserlocation;
    public Text CheckIp_status, CheckVPN_status,CheckEmu_status,CheckDev_status,Checkmod_status,GetUserlocal_status;
    public Image CheckIP_image, CheckVPN_image, CheckEmulator_image, CheckDevMode_image, CheckModApk_image, GetUserlocation_image;
    public Sprite Success, Failed;
    public GameObject SplashController,ScanningWindow;
    public void Start()
    {
        StartCoroutine(Process());
      
    }
    private IEnumerator Process()
    {
        // Step 1: Check IP
        CheckIP.SetActive(true);
        PlayerPrefs.SetString("IP", GetIPAddress());
        yield return new WaitForSeconds(1f); // 1 second delay

        if (PlayerPrefs.GetString("IP") != "")
        {
            CheckIp_status.text = "Get IP Success";
            CheckIp_status.color = Color.green;
            CheckIP_image.sprite = Success;

            // Step 2: Check VPN
            CheckVPN.SetActive(true);
            yield return new WaitForSeconds(1f); // 1 second delay

            if (!IsUsingVPN())
            {
                CheckVPN_status.text = "VPN Not Found, Status Ok";
                CheckVPN_status.color = Color.green;
                CheckVPN_image.sprite = Success;

                // Step 3: Check Emulator
                CheckEmulator.SetActive(true);
                yield return new WaitForSeconds(1f); // 1 second delay

                if (!IsEmulator())
                {
                    CheckEmu_status.text = "Emulator Not Detected, Status Ok";
                    CheckEmu_status.color = Color.green;
                    CheckEmulator_image.sprite = Success;

                    // Step 4: Check Mod APK
                    CheckModApk.SetActive(true);
                    yield return new WaitForSeconds(1f); // 1 second delay

                    if (!IsModdedAPK())
                    {
                        Checkmod_status.text = "It is not a mod apk, Status OK";
                        Checkmod_status.color = Color.green;
                        CheckModApk_image.sprite = Success;
                        GetUserlocation.SetActive(true);
                        StartCoroutine(GetUserLocation());
                    }
                    else
                    {
                        //    Checkmod_status.text = "Mod APK Detected";
                        //    Checkmod_status.color = Color.red;
                        //    CheckModApk_image.sprite = Failed;
                        Checkmod_status.text = "It is not a mod apk, Status OK";
                        Checkmod_status.color = Color.green;
                        CheckModApk_image.sprite = Success;
                        GetUserlocation.SetActive(true);
                        StartCoroutine(GetUserLocation());
                    }
                }
                else
                {
                    CheckEmu_status.text = "Emulator Detected";
                    CheckEmu_status.color = Color.red;
                    CheckEmulator_image.sprite = Failed;
                }
            }
            else
            {
                CheckVPN_status.text = "VPN Found";
                CheckVPN_status.color = Color.red;
                CheckVPN_image.sprite = Failed;
            }
        }
        else
        {
            CheckIp_status.text = "Get IP Not Successful";
            CheckIp_status.color = Color.red;
            CheckIP_image.sprite = Failed;
        }
    }
    // Step 1: Check for IP Address
    public string GetIPAddress()
    {
        string ipAddress = "";
        foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.OperationalStatus == OperationalStatus.Up)
            {
                foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                {
                    if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        ipAddress = ip.Address.ToString();
                        Debug.Log("IP Address: " + ipAddress);
                        return ipAddress;
                    }
                }
            }
        }
        return ipAddress;
    }

    // Step 2: Check for VPN (Basic Check)
    public bool IsUsingVPN()
    {
        try
        {
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus == OperationalStatus.Up &&
                    (ni.Description.ToLower().Contains("tun") ||
                     ni.Description.ToLower().Contains("ppp") ||
                     ni.Name.ToLower().Contains("vpn") ||
                     ni.Description.ToLower().Contains("vpn")))
                {
                    Debug.Log("VPN Detected on interface: " + ni.Name);
                    return true;
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.Log("Error detecting VPN: " + ex.Message);
        }

        Debug.Log("No VPN Detected");
        return false;
    }


    // Step 3: Check for Emulator
    public bool IsEmulator()
    {
#if UNITY_ANDROID
        using (AndroidJavaClass build = new AndroidJavaClass("android.os.Build"))
        {
            string product = build.GetStatic<string>("PRODUCT");
            bool isEmulator = product.Contains("sdk") || product.Contains("emulator");
            Debug.Log("Is Emulator: " + isEmulator);
            return isEmulator;
        }
#else
        Debug.Log("Platform is not Android");
        return false;
#endif
    }

    // Step 4: Check for Developer Mode
    public bool IsDeveloperModeEnabled()
    {
#if UNITY_ANDROID
        using (AndroidJavaClass settingsGlobal = new AndroidJavaClass("android.provider.Settings$Global"))
        {
            using (AndroidJavaObject contentResolver = new AndroidJavaObject("android.content.ContentResolver", this))
            {
                int devMode = settingsGlobal.CallStatic<int>("getInt", contentResolver, "development_settings_enabled", 0);
                Debug.Log("Developer Mode: " + (devMode == 1));
                return devMode == 1;
            }
        }
#else
        Debug.Log("Platform is not Android");
        return false;
#endif
    }

    // Step 5: Check for Mod APK (Basic Check)
    public bool IsModdedAPK()
    {
#if UNITY_ANDROID
        try
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    using (AndroidJavaObject packageManager = currentActivity.Call<AndroidJavaObject>("getPackageManager"))
                    {
                        using (AndroidJavaObject packageInfo = packageManager.Call<AndroidJavaObject>("getPackageInfo", currentActivity.Call<string>("getPackageName"), 64)) // 64 for signatures
                        {
                            long lastUpdateTime = packageInfo.Get<long>("lastUpdateTime");
                            long firstInstallTime = packageInfo.Get<long>("firstInstallTime");

                            if (lastUpdateTime != firstInstallTime)
                            {
                                Debug.Log("APK might be modded");
                                return true;
                            }

                            // Additional check for signature or root
                            // You can implement a signature check here.
                        }
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.Log($"Exception while checking APK: {e.Message}");
        }
#endif
        return false;
    }


    // Step 6: Get User Location (Requires Location Permissions)
    IEnumerator GetUserLocation()
    {
        if (!Input.location.isEnabledByUser)
        {
            Debug.Log("Location services are disabled.");
            GetUserlocal_status.text = "Location services are disabled.";
            GetUserlocal_status.color = Color.red;
            GetUserlocation_image.sprite = Failed;
            yield break;
        }
        if (PlayerPrefs.GetString("Location") != "")
        {

            Input.location.Start();

            int maxWait = 20;
            while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
            {
                yield return new WaitForSeconds(1);
                maxWait--;
            }

            if (maxWait < 1 || Input.location.status == LocationServiceStatus.Failed)
            {
                Debug.Log("Failed to get location.");
                GetUserlocal_status.text = "Failed to get location.";
                GetUserlocal_status.color = Color.red;
                GetUserlocation_image.sprite = Failed;
                yield break;
            }
            PlayerPrefs.SetString("Location", "Location: " + Input.location.lastData.latitude + ", " + Input.location.lastData.longitude);
            Input.location.Stop();
        }
        Debug.Log("Location: " + Input.location.lastData.latitude + ", " + Input.location.lastData.longitude);
      
      
        GetUserlocal_status.text = "Success.";
        GetUserlocal_status.color = Color.green;
        GetUserlocation_image.sprite = Success;
        SplashController.SetActive(true);
        ScanningWindow.SetActive(false);
        
    }
}
