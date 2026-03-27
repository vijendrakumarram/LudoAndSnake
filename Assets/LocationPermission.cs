using UnityEngine;
using UnityEngine.Android;

public class LocationPermission : MonoBehaviour
{
    void Start()
    {
        // Check if location permission is granted
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            // Request location permission
            Permission.RequestUserPermission(Permission.FineLocation);
        }
        else
        {
            Debug.Log("Location permission already granted.");
            StartLocationService();
        }
    }

    // This method can be used to handle permission results
    private void OnApplicationFocus(bool focus)
    {
        if (focus && Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Debug.Log("Location permission granted after request.");
            StartLocationService();
        }
    }

    private void StartLocationService()
    {
        if (Input.location.isEnabledByUser)
        {
            Input.location.Start();
            Debug.Log("Location service started.");
        }
        else
        {
            Debug.Log("Location services are disabled by the user.");
        }
    }
}
