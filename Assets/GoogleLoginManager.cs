using UnityEngine;
using Firebase;
using Firebase.Auth;
using Assets.PlayId;
using Assets.PlayId.Scripts;
using Assets.PlayId.Scripts.Data;
using Assets.PlayId.Scripts.Enums;

public class GoogleLoginManager : MonoBehaviour
{
    private FirebaseAuth auth;

    void Start()
    {
        // Initialize Firebase
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                auth = FirebaseAuth.DefaultInstance;
                Debug.Log("Firebase initialized successfully.");
            }
            else
            {
                Debug.LogError("Firebase dependencies not resolved: " + task.Result);
            }
        });
    }

    public void SignInWithGoogle()
    {
        // Sign in with PlayID plugin using Google platform
        PlayIdServices.Instance.Auth.SignIn(OnSignIn, platforms: Platform.Google, caching: false);
    }

    private void OnSignIn(bool success, string error, User user)
    {
        if (!success)
        {
            Debug.LogError("Google Sign-In Failed: " + error);
            return;
        }

        Debug.Log("Google Sign-In Successful. Name: " + user.Name);

        string idToken = user.TokenResponse.IdToken;
        string accessToken = user.TokenResponse.AccessToken; // optional

        // Sign in with Firebase using Google credentials
        Credential credential = GoogleAuthProvider.GetCredential(idToken, accessToken);
        auth.SignInWithCredentialAsync(credential).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                Debug.LogError("Firebase sign-in failed: " + task.Exception?.Message);
                return;
            }

            FirebaseUser firebaseUser = task.Result;
            Debug.Log("Firebase user signed in: " + firebaseUser.DisplayName + " (" + firebaseUser.Email + ")");
        });
    }

    public void SignOut()
    {
        // Sign out from Firebase and PlayID
        PlayIdServices.Instance.Auth.SignOut(revokeAccessToken: false);
        if (auth != null)
        {
            auth.SignOut();
        }

        Debug.Log("Signed out from Google and Firebase.");
    }
}
