using Edverse;
using UnityEngine;

public class EmojiUIItem : MonoBehaviour
{
    public int spriteindex;

    public void onCLickBtn()
    {
        RoomChatUI.instance.inputField.text += "<size=35><sprite=" + spriteindex+ "></size>";
    }
}
