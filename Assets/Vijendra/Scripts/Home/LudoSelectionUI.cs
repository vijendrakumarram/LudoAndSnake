using UnityEngine;
using UnityEngine.UI;

public class LudoSelectionUI : MonoBehaviour
{
    public DiceItem[] diceItems;   // 👈 assign in inspector
    public Button confirmBtn;

    private int selectedDice = 0;
    private DiceItem currentSelected = null;

    private void OnEnable()
    {
        confirmBtn.interactable = false;

        foreach (var item in diceItems)
        {
            // Remove old (safety)
            item.button.onClick.RemoveAllListeners();

            // Add new listener
            item.button.onClick.AddListener(() => OnDiceClicked(item));

            // Hide highlight initially
            item.highlight.SetActive(false);
        }
    }

    private void OnDisable()
    {
        foreach (var item in diceItems)
        {
            item.button.onClick.RemoveAllListeners();
        }
    }

    void OnDiceClicked(DiceItem selectedItem)
    {
        // Disable previous highlight
        if (currentSelected != null)
        {
            currentSelected.highlight.SetActive(false);
        }

        // Enable current highlight
        selectedItem.highlight.SetActive(true);

        currentSelected = selectedItem;

        // Get index → value (1,2,3)
        selectedDice = System.Array.IndexOf(diceItems, selectedItem) + 1;

        confirmBtn.interactable = true;

        Debug.Log("Selected Dice: " + selectedDice);
    }

    public void OnConfirm()
    {
        if (selectedDice == 0)
        {
            Debug.LogWarning("Select a dice first!");
            return;
        }

        Debug.Log("Confirmed Dice: " + selectedDice);

        GameManager.Instance.selectedDiceCount = selectedDice;

        gameObject.SetActive(false);
    }
}

[System.Serializable]
public class DiceItem
{
    public Button button;
    public GameObject highlight;
}
