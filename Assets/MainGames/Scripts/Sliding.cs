using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Sliding : MonoBehaviour
{
    public ScrollRect scrollRect;
    public float slideSpeed = 1.0f;
    public float pauseDuration = 2.0f;

    private RectTransform contentRect;
    private float targetPosition = 0f;
    private bool isPaused = false;

    private void Start()
    {
        contentRect = scrollRect.content;
        StartCoroutine(SlideBanner());
    }

    private IEnumerator SlideBanner()
    {
        while (true)
        {
            if (!isPaused)
            {
                // Move towards the target position
                float newPosition = Mathf.Lerp(contentRect.anchoredPosition.x, targetPosition, Time.deltaTime * slideSpeed);
                contentRect.anchoredPosition = new Vector2(newPosition, contentRect.anchoredPosition.y);

                // Check if the target position is reached
                if (Mathf.Abs(newPosition - targetPosition) < 0.1f)
                {
                    // Pause for a moment
                    isPaused = true;
                    yield return new WaitForSeconds(pauseDuration);
                    isPaused = false;

                    // Move to the next banner
                    targetPosition -= scrollRect.viewport.rect.width;

                    // If the end is reached, reset to the start
                    if (Mathf.Abs(targetPosition) >= contentRect.rect.width)
                    {
                        targetPosition = 0f;
                    }
                }
            }

            yield return null;
        }
    }
}
