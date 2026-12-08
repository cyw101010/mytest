using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class SnapScroll : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    public ScrollRect scrollRect;
    public Transform[] footers;
    private float snapSpeed = 20f;
    private int currentPage;
    private float pageWidth;
    
    private Vector3[] pagePositions;
    private bool isDragging;
    private Action<int,int> onPageChanged;

    void Start()
    {
        InitializePositions();
    }

    void InitializePositions()
    {
        int pageCount = scrollRect.content.childCount;
        pagePositions = new Vector3[pageCount];
        pageWidth = scrollRect.GetComponent<RectTransform>().rect.width;
        for (int i = 0; i < pageCount; i++)
        {
            pagePositions[i] = new Vector3(-i * pageWidth, 0);
        }
        UpdateFooters();
        onPageChanged?.Invoke(currentPage, pageCount-1);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        StopAllCoroutines();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        StartCoroutine(SnapToPage());
    }

    IEnumerator SnapToPage()
    {
        float currentX = scrollRect.content.localPosition.x;
        int index  = (int)Math.Abs(currentX / pageWidth);
        index = Mathf.Clamp(index, 0, pagePositions.Length - 1);
        var dis = Math.Abs(currentX % pageWidth);
        if (currentX < pagePositions[currentPage].x)
        {
            if (dis > pageWidth*0.25f)index++;
        }
        currentPage = Mathf.Clamp(index, 0, pagePositions.Length - 1);
        UpdateFooters();
        onPageChanged?.Invoke(currentPage,pagePositions.Length-1);
        // 平滑移动
        Vector3 targetPos = pagePositions[currentPage];
        while (Vector3.Distance(scrollRect.content.localPosition, targetPos) > 1)
        {
            if(isDragging)break;
            scrollRect.content.localPosition = Vector3.Lerp(
                scrollRect.content.localPosition,
                targetPos,
                snapSpeed * Time.deltaTime
            );
            yield return null;
        }
        if(!isDragging)scrollRect.content.localPosition = targetPos;
    }

    //更新页脚
    private void UpdateFooters()
    {
        if (footers != null)
        {
            for (int i = 0; i < footers.Length; i++)
            {
                footers[i].gameObject.SetActive(i==currentPage);
            }
        }
    }

    public SnapScroll AddPageChange(Action<int,int> onPageChanged)
    {
        this.onPageChanged = onPageChanged;
        return this;
    }
    
    
    public SnapScroll NextPage()
    {
        int page = Mathf.Min(currentPage + 1, pagePositions.Length - 1);
        GoToPage(page);
        return this;
    }

    
    // 按钮切换方法
    public SnapScroll GoToPage(int pageIndex)
    {
        if (pageIndex >= 0 && pageIndex < pagePositions.Length)
        {
            currentPage = pageIndex;
            scrollRect.content.localPosition = pagePositions[currentPage];
            StartCoroutine(SnapToPage());
        }
        return this;
    }
}
