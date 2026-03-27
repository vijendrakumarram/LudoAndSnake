using UnityEngine;
using UnityEngine.UI;

public class AutoScroll : MonoBehaviour
{
    public ScrollRect scrollRect;
    public float scrollSpeed = 0.1f; // Adjust this to control the speed of scrolling

    private void Update()
    {
        if (scrollRect != null)
        {
            // Get the current vertical position
            float newVerticalPosition = Mathf.Repeat(Time.time * scrollSpeed, 1);

            // Set the new vertical position
            scrollRect.horizontalNormalizedPosition = newVerticalPosition;
        }
    }
}
