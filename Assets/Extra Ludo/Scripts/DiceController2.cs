using UnityEngine;

public class DiceController2 : MonoBehaviour
{
    public GameObject mainDice;

    public void FinishAnim()
    {
        mainDice.GetComponent<GameDiceController>().SetDiceValue();
    }
}
