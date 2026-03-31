using Edverse;
using UnityEngine;
using UnityEngine.UI;

public class ChatButtonUI : MonoBehaviour
{
    public string message = null;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(OpenChat);
    }

    void OpenChat()
    {
        TogglePanelUI panel = PanelManager.Instance.GetPanelByIndex(0);

        if (panel != null)
        {
            PanelManager.Instance.TogglePanel(panel);
            RoomChatUI.instance.SendMessage(message);
        }
    }
}