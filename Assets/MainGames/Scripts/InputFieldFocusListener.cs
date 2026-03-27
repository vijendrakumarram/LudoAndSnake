using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InputFieldFocusListener : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public GameObject keyboard;
    public void OnSelect(BaseEventData eventData)
    {
        keyboard.SetActive(true);
        Debug.Log("Input Field selected!");
    }

    public void OnDeselect(BaseEventData eventData)
    {
       // keyboard.SetActive(false);
        Debug.Log("Input Field deselected!");
    }
}
