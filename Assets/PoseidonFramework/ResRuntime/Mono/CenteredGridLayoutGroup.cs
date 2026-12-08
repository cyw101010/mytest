using System;
using UnityEngine;

[ExecuteInEditMode]
public class CenteredGridLayoutGroup : MonoBehaviour
{
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        ArrangeItems();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (!Application.isPlaying)
        {
            ArrangeItems();
        }
    }
#endif

    public void ArrangeItems()
    {
        if (rectTransform == null) return;

        // 获取所有激活的子节点
        int activeChildCount = 0;
        foreach (Transform child in rectTransform)
        {
            if (child.gameObject.activeSelf)
            {
                activeChildCount++;
            }
        }

        if (activeChildCount == 0) return;

        float containerWidth = rectTransform.rect.width;
        float containerHeight = rectTransform.rect.height;

        int itemsInTopRow, itemsInBottomRow;
        float topRowY, bottomRowY;

        // Determine the number of items in each row and their Y positions
        if (activeChildCount <= 3)
        {
            // All items in one row (for 1 to 3 items)
            itemsInTopRow = activeChildCount;
            itemsInBottomRow = 0;
            topRowY = 0;
            bottomRowY = 0;
        }
        else
        {
            // Split items into two rows (for 4 and more items)
            itemsInTopRow = Mathf.Min(2, activeChildCount);
            itemsInBottomRow = activeChildCount - itemsInTopRow;
            topRowY = containerHeight / 4;     // Above center
            bottomRowY = -containerHeight / 4; // Below center
        }

        float spacingXTopRow = containerWidth / (itemsInTopRow + 1);
        float spacingXBottomRow = itemsInBottomRow > 0 ? containerWidth / (itemsInBottomRow + 1) : 0;

        int currentIndex = 0;

        // Arrange top row
        for (int i = 0; i < itemsInTopRow; i++)
        {
            while (currentIndex < rectTransform.childCount && !rectTransform.GetChild(currentIndex).gameObject.activeSelf)
            {
                currentIndex++;
            }

            if (currentIndex >= rectTransform.childCount) break;

            RectTransform childRect = rectTransform.GetChild(currentIndex).GetComponent<RectTransform>();
            float xPos = CalculateCenteredPosition(containerWidth, spacingXTopRow, i);
            childRect.anchoredPosition = new Vector2(xPos, topRowY);

            currentIndex++;
        }

        // Arrange bottom row if exists
        for (int j = 0; j < itemsInBottomRow; j++)
        {
            while (currentIndex < rectTransform.childCount && !rectTransform.GetChild(currentIndex).gameObject.activeSelf)
            {
                currentIndex++;
            }

            if (currentIndex >= rectTransform.childCount) break;

            RectTransform childRect = rectTransform.GetChild(currentIndex).GetComponent<RectTransform>();
            float xPos = CalculateCenteredPosition(containerWidth, spacingXBottomRow, j);
            childRect.anchoredPosition = new Vector2(xPos, bottomRowY);

            currentIndex++;
        }
    }

    float CalculateCenteredPosition(float containerWidth, float spacing, int index)
    {
        return (index + 1) * spacing - containerWidth / 2;
    }
}