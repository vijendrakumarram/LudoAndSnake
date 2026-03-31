using UnityEngine;
using UnityEngine.UI;

public class TogglePanelUI : MonoBehaviour
{
    public GameObject panel;
    public Button toggleButton;
    public Image buttonImage;

    public Sprite openSprite;
    public Sprite closeSprite;

    private bool isOpen = false;

    void Start()
    {
        panel.SetActive(false);
        buttonImage.sprite = openSprite;

        PanelManager.Instance.Register(this);

        toggleButton.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        PanelManager.Instance.TogglePanel(this);
        //if (isOpen)
        //{
        //    Close();
        //}
        //else
        //{
        //    PanelManager.Instance.TogglePanel(this);
        //}
    }

    public void Open()
    {
        isOpen = true;
        panel.SetActive(true);
        buttonImage.sprite = closeSprite;
    }

    public void Close()
    {
        isOpen = false;
        panel.SetActive(false);
        buttonImage.sprite = openSprite;
    }
}