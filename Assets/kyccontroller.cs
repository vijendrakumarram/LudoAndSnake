using AssemblyCSharp;
using System;
using System.Collections;

using SimpleJSON;

using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Networking;

public class kyccontroller : MonoBehaviour
{
    public GameObject loading;
    public Sprite hello;
    public InputField PANInput;
    public GameObject Dialog,KYCDialog,PANDialog,AADHAARDialog;
    public Text DialogText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void openkycwindow()
    {
        string kyc = PlayerPrefs.GetString("KYC");
        if (kyc == "0" || kyc == "2")
        {
            KYCDialog.SetActive(true);
        }else
        if (kyc == "1" )
        {
            Dialog.SetActive(true);
            DialogText.text = "You KYC Submitted and Approved";
        }
        else
        {

            Dialog.SetActive(true);
            DialogText.text = "KYC Already Verified..!";
        }
    }
    public void GetPANPictureFromCamera()
    {
        if (NativeCamera.IsCameraBusy())
            return;
        if (PANInput.text.Length>=10)
        {
            RequestPANCameraPermission();
        }
        else
        {
            Dialog.SetActive(true);
            DialogText.text = "Please Enter Valid PAN Number";
        }

    }
    public void GetAADHAARPictureFromCamera()
    {
        if (NativeCamera.IsCameraBusy())
            return;
      
            RequestAADHAARCameraPermission();
       

    }
    public void GetAADHAARPictureFromGallery()
    {
        if (NativeGallery.IsMediaPickerBusy())
            return;

        RequestAADHAARGalleryPermission();
    }

    private void RequestPANCameraPermission()
    {
        // Pass 'true' for picture permission or 'false' for video permission
        NativeCamera.Permission permission = NativeCamera.RequestPermission(true); // 'true' for picture permission

        if (permission == NativeCamera.Permission.Granted)
        {
            TakePANPicture(128);
        }
        else
        {
            Debug.Log("Camera permission denied");
        }
    }
    private void RequestAADHAARCameraPermission()
    {
        // Pass 'true' for picture permission or 'false' for video permission
        NativeCamera.Permission permission = NativeCamera.RequestPermission(true); // 'true' for picture permission

        if (permission == NativeCamera.Permission.Granted)
        {
            TakeAADHAARPicture(128);
        }
        else
        {
            Debug.Log("Camera permission denied");
        }
    }

    private void RequestAADHAARGalleryPermission()
    {
        // Specify the permission type and media type
        NativeGallery.Permission permission = NativeGallery.RequestPermission(NativeGallery.PermissionType.Read, NativeGallery.MediaType.Image);

        if (permission == NativeGallery.Permission.Granted)
        {
            PickAADHAARImage(512);
        }
        else
        {
            Debug.Log("Gallery permission denied");
        }
    }


    private void PickAADHAARImage(int maxSize)
    {
        NativeGallery.Permission permission = NativeGallery.GetImageFromGallery((path) =>
        {
            if (path != null)
            {
                // Create Texture from selected image
                sprites = NativeGallery.LoadImageAtPath(path, maxSize);
                if (sprites != null)
                {
                    Rect rec = new Rect(0, 0, sprites.width, sprites.height);
                    hello = Sprite.Create(sprites, rec, new Vector2(0, 0), 1);
                    byte[] bytes = File.ReadAllBytes(path);

                    StartCoroutine(upload_aadhaar_image(bytes));
                }
            }
        }, "Select a PNG image", "image/png");

        Debug.Log("Permission result: " + permission);
    }

    private void TakePANPicture(int maxSize)
    {
        NativeCamera.Permission permission = NativeCamera.TakePicture((path) =>
        {
            if (path != null)
            {
                sprites = NativeCamera.LoadImageAtPath(path, maxSize);
                if (sprites != null)
                {
                    Rect rec = new Rect(0, 0, sprites.width, sprites.height);
                    hello = Sprite.Create(sprites, rec, new Vector2(0, 0), 1);
                    byte[] bytes = File.ReadAllBytes(path);

                    StartCoroutine(upload_pan_image(bytes));
                }
            }
        }, maxSize);

        Debug.Log("Permission result: " + permission);
    }
    private void TakeAADHAARPicture(int maxSize)
    {
        NativeCamera.Permission permission = NativeCamera.TakePicture((path) =>
        {
            if (path != null)
            {
                sprites = NativeCamera.LoadImageAtPath(path, maxSize);
                if (sprites != null)
                {
                    Rect rec = new Rect(0, 0, sprites.width, sprites.height);
                    hello = Sprite.Create(sprites, rec, new Vector2(0, 0), 1);
                    byte[] bytes = File.ReadAllBytes(path);

                    StartCoroutine(upload_aadhaar_image(bytes));
                }
            }
        }, maxSize);

        Debug.Log("Permission result: " + permission);
    }
    public Texture2D sprites;
    IEnumerator upload_pan_image(byte[] bytes)
    {
        loading.SetActive(true);
        if (sprites != null)
        {

            //  bytes = sprites.EncodeToJPG();
            WWWForm form = new WWWForm();
            form.AddField("playerid", PlayerPrefs.GetString("PID"));
            form.AddField("pan_number", PANInput.text);

            form.AddBinaryData("pan_image", bytes, "PAN_" + PlayerPrefs.GetString("PID") + ".jpg", "image/jpg");
            string url = StaticStrings.baseURL;
            using (UnityWebRequest www = UnityWebRequest.Post(url + "api/player/profile/pan/update", form))
            {
                //  print(GameManager.Instance.adminurl + "/api/players/profile-image/save");
                yield return www.SendWebRequest();

                if (www.isNetworkError || www.isHttpError)
                {
                    Debug.Log(www.error);
                    loading.SetActive(false);
                }
                else
                {
                    loading.SetActive(false);
                    print(www.downloadHandler.text);
                    JSONNode jsonNode = SimpleJSON.JSON.Parse(www.downloadHandler.text);
                    if (jsonNode["notice"] == "Image Updated")
                    {

                        Dialog.SetActive(true);
                        DialogText.text = "PAN Upload Success";
                        KYCDialog.SetActive(false);
                        PANDialog.SetActive(false);

                    }
                    else
                    {
                        Debug.Log("error");
                        Dialog.SetActive(true);
                        DialogText.text = jsonNode["notice"];
                    }
                }
            }
        }
        else
        {
            Dialog.SetActive(true);
            DialogText.text = "OOPS, Image is empty!!!!";
            Debug.LogError("OOPS, Image is empty!!!!");
        }
    }
    IEnumerator upload_aadhaar_image(byte[] bytes)
    {
        loading.SetActive(true);
        if (sprites != null)
        {

            //  bytes = sprites.EncodeToJPG();
            WWWForm form = new WWWForm();
            form.AddField("playerid", PlayerPrefs.GetString("PID"));
           

            form.AddBinaryData("aadhaar_image", bytes, "AADHAAR_" + PlayerPrefs.GetString("PID") + ".jpg", "image/jpg");
            string url = StaticStrings.baseURL;
            using (UnityWebRequest www = UnityWebRequest.Post(url + "api/player/profile/aadhaar/update", form))
            {
                //  print(GameManager.Instance.adminurl + "/api/players/profile-image/save");
                yield return www.SendWebRequest();

                if (www.isNetworkError || www.isHttpError)
                {
                    Debug.Log(www.error);
                    loading.SetActive(false);
                }
                else
                {
                    loading.SetActive(false);
                    print(www.downloadHandler.text);
                    JSONNode jsonNode = SimpleJSON.JSON.Parse(www.downloadHandler.text);
                    if (jsonNode["notice"] == "Image Updated")
                    {

                        Dialog.SetActive(true);
                        DialogText.text = "AADHAAR Upload Success";
                        KYCDialog.SetActive(false);
                        AADHAARDialog.SetActive(false);

                    }
                    else
                    {
                        Debug.Log("error");
                        Dialog.SetActive(true);
                        DialogText.text = "AADHAAR Upload Failed";
                    }
                }
            }
        }
        else
        {
            Dialog.SetActive(true);
            DialogText.text = "OOPS, Image is empty!!!!";
            Debug.LogError("OOPS, Image is empty!!!!");
        }
    }
}
