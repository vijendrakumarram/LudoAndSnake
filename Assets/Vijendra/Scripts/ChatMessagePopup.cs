using TMPro;
using UnityEngine;
using System.Collections;
using System.Text.RegularExpressions;

public class ChatMessagePopup : MonoBehaviour
{
    public TextMeshProUGUI message;
    public float displayTime = 2f;

    public void SetText(string msg)
    {
        // ✅ Check for sprite tag
        bool hasSpriteTag = Regex.IsMatch(msg, "<sprite=.*?>");

        // ✅ Shrink only if NO sprite tag
        if (!hasSpriteTag && msg.Length > 5)
        {
            msg = msg.Substring(0, 5) + ".....";
        }

        message.text = msg;

        gameObject.SetActive(true);

        StopAllCoroutines(); // reset if already running
        StartCoroutine(HideAfterDelay());
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayTime);
        gameObject.SetActive(false);
    }
}