using UnityEngine;
using System;

public class ShareController : MonoBehaviour
{
    // Function to share a string
    public void ShareString(string textToShare)
    {
        // Create a ShareIntent to share text
        AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent");
        AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent");

        // Set action to send
        intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));

        // Set the type of data to share
        intentObject.Call<AndroidJavaObject>("setType", "text/plain");

        // Put the string to share as extra
        intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), textToShare);

        // Get the current activity
        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

        // Start the activity with the sharing intent
        AndroidJavaObject chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intentObject, "Share Via");
        currentActivity.Call("startActivity", chooser);
    }
}
