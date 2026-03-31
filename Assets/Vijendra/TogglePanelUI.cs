using UnityEngine;
using UnityEngine.UI;

public class TogglePanelUI : MonoBehaviour
{
    public GameObject panel;        // Panel to open/close
    public Button toggleButton;     // Button reference
    public Image buttonImage;      // Button image component

    public Sprite openSprite;      // Sprite when panel is closed
    public Sprite closeSprite;     // Sprite when panel is open

    private bool isOpen = false;

    void Start()
    {
        // Initial state
        panel.SetActive(false);
        buttonImage.sprite = openSprite;

        // Button click listener
        toggleButton.onClick.AddListener(TogglePanel);
    }

    void TogglePanel()
    {
        isOpen = !isOpen;

        panel.SetActive(isOpen);


        // Update sprite
        if (isOpen)
            buttonImage.sprite = closeSprite;
        else
            buttonImage.sprite = openSprite;
    }
}