using UnityEngine;
using UnityEngine.UI;
using TMPro; // If you're using TextMeshPro

public class ToggleColorChanger : MonoBehaviour
{
    public Toggle toggle;       // Reference to your Toggle
    public Text label;          // Use Text if using legacy UI
    public TMP_Text labelTMP;   // Use TMP_Text if using TextMeshPro
    public Color selectedColor = Color.green;  // Color when selected
    public Color defaultColor = Color.white;   // Color when not selected

    private void Start()
    {
        // Load saved state (if using PlayerPrefs)
        bool isToggledOn = PlayerPrefs.GetInt("ToggleState", 0) == 1;
        toggle.isOn = isToggledOn;

        // Set initial color based on the saved state
        UpdateLabelColor(isToggledOn);

        // Subscribe to toggle's onValueChanged event
        toggle.onValueChanged.AddListener(OnToggleValueChanged);
    }

    private void OnToggleValueChanged(bool isOn)
    {
        // Update color based on the new toggle state
        UpdateLabelColor(isOn);

        // Save the state (if persistence is needed)
        PlayerPrefs.SetInt("ToggleState", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void UpdateLabelColor(bool isSelected)
    {
        Color targetColor = isSelected ? selectedColor : defaultColor;

        if (label != null)
        {
            label.color = targetColor; // For legacy Text component
        }

        if (labelTMP != null)
        {
            labelTMP.color = targetColor; // For TextMeshPro component
        }
    }
}
