using UnityEngine;
using UnityEngine.UI;

public class GameDiceController : MonoBehaviour
{
    public Sprite[] diceValueSprites;
    public GameObject arrowObject;
    public GameObject diceValueObject;
    public GameObject diceAnim;
    public bool isMyDice = false;
    public LudoGameController controller;
    public int player = 1;

    private Button button;
    public GameObject notInteractable;
    private int steps = 0;
    private bool isUsed = false;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnDiceClick);
    }

    public void EnableShot()
    {
        if (isUsed) return;

        button.interactable = true;
        arrowObject.SetActive(true);
    }

    public void DisableShot()
    {
        button.interactable = false;
        arrowObject.SetActive(false);
    }

    public void RollDiceStart(int value)
    {
        GetComponent<AudioSource>().Play();

        steps = value;
        isUsed = false;

        diceValueObject.SetActive(false);
        diceAnim.SetActive(true);
        diceAnim.GetComponent<Animator>().Play("RollDiceAnimation");

        Invoke(nameof(SetDiceValue), 0.5f);
    }

    public void SetDiceValue()
    {
        diceValueObject.GetComponent<Image>().sprite = diceValueSprites[steps - 1];
        diceValueObject.SetActive(true);
        diceAnim.SetActive(false);
    }

    // 🔥 Player selects dice
    public void OnDiceClick()
    {
        if (!isMyDice) return;
        if (isUsed) return;

        if (!controller.currentDiceValues.Contains(steps))
            return;

        controller.currentDiceValues.Remove(steps);
        isUsed = true;

        DisableShot();

        controller.HighlightPawnsToMove(player, steps);
    }

    public void EnableDiceShadow()
    {
        arrowObject.SetActive(false);
        notInteractable.SetActive(true);
        button.interactable = false;
    }

    public void DisableDiceShadow()
    {
        notInteractable.SetActive(false);
        if (GameManager.Instance.isLocalPLay)
        {
            button.interactable = true;
            GameManager.Instance.MadeLocalMove = false;
        }
    }
}