using UnityEngine;
using UnityEngine.UI;

public class PlayerMicUI : MonoBehaviour
{
    [SerializeField] private Image micImage;
    [SerializeField] private Sprite micOnSprite;
    [SerializeField] private Sprite micOffSprite;

    private bool isMicOn = true;

    public void SetMic(bool status)
    {
        isMicOn = status;

        if (micImage == null) return;

        micImage.sprite = isMicOn ? micOnSprite : micOffSprite;
    }

    public bool GetMicStatus()
    {
        return isMicOn;
    }
}