using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways] // 🔥 IMPORTANT (Editor me bhi chalega)
public class DynamicChildLayout : MonoBehaviour
{
    public List<RectTransform> children = new List<RectTransform>();

    public float spacing = 200f;
    public float scaleOne = 1f;
    public float scaleTwo = 0.8f;
    public float scaleThree = 0.7f;
    public float scaleFour = 0.6f;

    private int lastActiveCount = -1;

    void Update()
    {
        int currentCount = GetActiveCount();

        // ✅ Only update when something changes
        if (currentCount != lastActiveCount)
        {
            lastActiveCount = currentCount;
            UpdateLayout();
        }
    }

    int GetActiveCount()
    {
        int count = 0;
        foreach (var child in children)
        {
            if (child != null && child.gameObject.activeSelf)
                count++;
        }
        return count;
    }

    public void UpdateLayout()
    {
        List<RectTransform> activeChildren = new List<RectTransform>();

        foreach (var child in children)
        {
            if (child != null && child.gameObject.activeSelf)
                activeChildren.Add(child);
        }

        int count = activeChildren.Count;

        foreach (var child in children)
        {
            if (child != null)
            {
                child.anchoredPosition = Vector2.zero;
                child.localScale = Vector3.one;
            }
        }

        switch (count)
        {
            case 1:
                activeChildren[0].anchoredPosition = Vector2.zero;
                activeChildren[0].localScale = Vector3.one * scaleOne;
                break;

            case 2:
                activeChildren[0].anchoredPosition = new Vector2(-spacing / 2, 0);
                activeChildren[1].anchoredPosition = new Vector2(spacing / 2, 0);

                foreach (var item in activeChildren)
                    item.localScale = Vector3.one * scaleTwo;
                break;

            case 3:
                activeChildren[0].anchoredPosition = new Vector2(-spacing / 2, spacing / 2);
                activeChildren[1].anchoredPosition = new Vector2(spacing / 2, spacing / 2);
                activeChildren[2].anchoredPosition = new Vector2(0, -spacing / 2);

                foreach (var item in activeChildren)
                    item.localScale = Vector3.one * scaleThree;
                break;

            case 4:
                activeChildren[0].anchoredPosition = new Vector2(-spacing / 2, spacing / 2);
                activeChildren[1].anchoredPosition = new Vector2(spacing / 2, spacing / 2);
                activeChildren[2].anchoredPosition = new Vector2(-spacing / 2, -spacing / 2);
                activeChildren[3].anchoredPosition = new Vector2(spacing / 2, -spacing / 2);

                foreach (var item in activeChildren)
                    item.localScale = Vector3.one * scaleFour;
                break;
        }
    }
}