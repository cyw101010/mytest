using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.Events;
[DisallowMultipleComponent]
public class UIDynamic : MonoBehaviour
{
    [HideInInspector]
    /// <summary>
    /// updatecallback
    /// </summary>
    public UnityAction<GameObject, int> UpdateItem;
    /// <summary>
    /// recyclecallback
    /// </summary>
    [HideInInspector]
    public UnityAction<GameObject, int> CollectItem;
    public enum Arrangement
    {
        Horizontal,
        Vertical,
    }

    /// <summary>
    /// layout
    /// </summary>
    public Arrangement arrangement = Arrangement.Horizontal;
    /// <summary>
    /// Maximum number per line
    /// horizontal： Quantity per column
    /// vertical： Quantity per row
    /// </summary>
    public int maxPerLine = 1;
    /// <summary>
    /// cellWidth
    /// </summary>
    public float cellWidth = 200f;
    /// <summary>
    /// cellHeight
    /// </summary>
    public float cellHeight = 200f;
    /// <summary>
    /// widthSpace
    /// </summary>
    public float widthSpace = 0f;
    /// <summary>
    /// hegithSpace
    /// </summary>
    public float hegithSpace = 0f;
    /// <summary>
    /// buttomSpace
    /// </summary>
    public float buttomSpace = 0f;
    /// <summary>
    /// horizontal:The number of objects in the visible range of each line
    /// vertical:Number of objects within viewable range per column
    /// </summary>
    [Tooltip("horizontal : The number of objects in the visible range of each line" +
             "vertical : Number of objects within viewable range per column")]
    public int preViewSpace = 1;
    private int preView = 0;
    private int preLine = 0;
    public ScrollRect scrollRect;
    public RectTransform content;
    public GameObject goItemPrefab;
    private int dataCount;
    private int curScrollPerLineIndex = -1;
    /// <summary>
    /// use list
    /// </summary>
    private List<UIDynamicItem> listItem = new List<UIDynamicItem>();
    /// <summary>
    /// Recycle list
    /// </summary>
    private Queue<UIDynamicItem> unUseItem = new Queue<UIDynamicItem>();
    /// <summary>
    /// The scroll rect trans.
    /// </summary>
    private RectTransform _scrollRectTrans;


    private float max;
    void Awake()
    {
        scrollRect.onValueChanged.AddListener(OnValueChanged);
        if (goItemPrefab != null && goItemPrefab.transform.IsChildOf(this.transform))
            this.goItemPrefab.transform.position = GetLocalPositionByIndex(-1);
    }

    public List<UIDynamicItem> useList
    { get { return listItem; } }

    public RectTransform scrollRectTrans
    {
        get
        {
            if (_scrollRectTrans == null)
            {
                _scrollRectTrans = scrollRect.GetComponent<RectTransform>();
            }

            return _scrollRectTrans;
        }
    }

    void PrintErrorInfo()
    {
        if (scrollRect == null)
            Debug.LogError("UIDynamic:ScrollRect == null");
        if (content == null)
            Debug.LogError("UIDynamic:content == null");
        if (goItemPrefab == null)
            Debug.LogError("UIDynamic:goItemPrefab == null");
    }
    /// <summary>
    /// editor
    /// </summary>
    [ContextMenu("Execute")]
    public void Execute()
    {
        curScrollPerLineIndex = -1;
        for (int i = 0; i < listItem.Count; i++)
        {
            if (listItem[i] != null)
            {
                DestroyImmediate(listItem[i].gameObject);
            }
        }
        UIDynamicItem[] arr = unUseItem.ToArray();
        for (int i = 0; i < arr.Length; i++)
        {
            DestroyImmediate(arr[i].gameObject);
        }
        listItem.Clear();
        unUseItem.Clear();

        Init(preView * maxPerLine);
    }

    public void Init(int dataCount,GameObject prefab)
    {
        goItemPrefab = prefab;
        Init(dataCount);
    }

    /// <summary>
    /// init
    /// </summary>
    /// <param name="dataCount">Data count.</param>
    public void Init(int dataCount)
    {
        var rect = ((RectTransform)transform).rect;
        if (arrangement == Arrangement.Vertical)
        {
            preView = preViewSpace+Mathf.FloorToInt(rect.height / (cellHeight + hegithSpace));
            int maxLine = Mathf.FloorToInt(rect.width / cellWidth);
            if (maxLine <= 0) maxLine = 1;
            preLine = maxPerLine > maxLine ? maxLine : maxPerLine;
        }
        else
        {
            preView = preViewSpace+Mathf.FloorToInt(rect.width / (cellWidth + widthSpace));
            int maxLine = Mathf.FloorToInt(rect.height / cellHeight);
            if (maxLine <= 0) maxLine = 1;
            preLine = maxPerLine > maxLine ? maxLine : maxPerLine;
        }
        
        if (scrollRect == null || content == null || goItemPrefab == null)
        {
            Debug.LogError((object)("check:<" + gameObject.name + "> UIWarpContent { ScrollRect、Content、GoItemPrefab } val...."));
            PrintErrorInfo();
            return;
        }
        if (curScrollPerLineIndex == -1)
        {
            this.dataCount = dataCount;
            SetUpdateContentSize();
            SetUpdateRectItem(0);
        }
        else if (dataCount < this.dataCount)
        {
            this.dataCount = dataCount;
            SetUpdateContentSize();
            SetUpdateRectItem(GetCurScrollPerLineIndex(), true);
        }
        else
        {
            this.dataCount = dataCount;
            SetUpdateContentSize();
            SetUpdateRectItem(curScrollPerLineIndex, true);
        }
    }

    /// <summary>
    /// jump
    /// </summary>
    /// <param name="index"></param>
    public void JumpToIndex(int index) {

        float value = 0;
        index = index / preLine;
        if (arrangement == Arrangement.Horizontal)
        {
            value = scrollRectTrans.sizeDelta.x / 2 - (index + 0.5f) * cellWidth;
            value = Mathf.Clamp01(value);
            scrollRect.horizontalNormalizedPosition = value;
        }
        else {
            var offset = (cellHeight + hegithSpace) * index + hegithSpace / 2;
            value = Mathf.Clamp01(offset/(content.rect.height - scrollRectTrans.rect.height));
            scrollRect.verticalNormalizedPosition = 1-value;
        }
    }

    public void MoveToIndex(int index)
    {
        float value;
        index /= preLine;
        var mySequence = DOTween.Sequence();
        if (arrangement == Arrangement.Horizontal)
        {
            value = scrollRectTrans.sizeDelta.x / 2 - (index + 0.5f) * cellWidth;
            value = Mathf.Clamp01(value);
        }
        else {
            var offset = (cellHeight + hegithSpace) * index + hegithSpace / 2;
            value = 1 - Mathf.Clamp01(offset/(content.rect.height - scrollRectTrans.rect.height));
        }
        mySequence.Insert(0, DOTween.To(() => scrollRect.verticalNormalizedPosition, x => scrollRect.verticalNormalizedPosition = x, value, 0.5f));
    }

    /// <summary>x
    /// scroll
    /// </summary>
    /// <param name="vt2">Vt2.</param>
    private void OnValueChanged(Vector2 vt2)
    {
        int _curScrollPerLineIndex = GetCurScrollPerLineIndex();
        if (_curScrollPerLineIndex == curScrollPerLineIndex)
        {
            return;
        }
        SetUpdateRectItem(_curScrollPerLineIndex);
    }

    /// <param name="scrollPerLineIndex">Scroll per line index.</param>
    /// <param name="forceUpdate">If set to <c>true</c> force update.</param>
    private void SetUpdateRectItem(int scrollPerLineIndex, bool forceUpdate = false)
    {

        curScrollPerLineIndex = scrollPerLineIndex;
        int startDataIndex = curScrollPerLineIndex * preLine;
        int endDataIndex = (curScrollPerLineIndex + preView) * preLine;
        endDataIndex = Mathf.Min(endDataIndex, dataCount);
        for (int i = listItem.Count - 1; i >= 0; i--)
        {
            UIDynamicItem item = listItem[i];
            int index = item.Index;
            if (index < startDataIndex || index >= endDataIndex)
            {
                CollectOne(item);
            }
        }
        UIDynamicItem tmpItem = null;
        for (int dataIndex = startDataIndex; dataIndex < endDataIndex; dataIndex++)
        {
            if (dataIndex >= dataCount)
            {
                continue;
            }
            if (IsExistDataByDataIndex(dataIndex, out tmpItem))
            {
                if (forceUpdate)
                {
                    tmpItem.transform.localPosition = GetLocalPositionByIndex(dataIndex);
                    CallUpdateItem(tmpItem);
                }
                tmpItem.transform.SetSiblingIndex(tmpItem.Index);
                continue;
            }
            CreateItem(dataIndex);
        }
    }

    private void CollectOne(UIDynamicItem item)
    {
        item.Index = -1;
        item.name = "collectItem";
        listItem.Remove(item);
        unUseItem.Enqueue(item);
        item.transform.localPosition = CollectPosition;
        item.gameObject.SetActive(false);
        CallCollectItem(item);
    }

    private Vector3 CollectPosition {
        get {
            return new Vector3(-cellWidth-widthSpace,cellHeight+ hegithSpace);
        }
    }


    /// <returns>The local position by index.</returns>
    /// <param name="index">Index.</param>
    private Vector3 GetLocalPositionByIndex(int index)
    {
        float x = 0f;
        float y = 0f;
        float z = 0f;

        if (preLine != 0)
        {
            switch (arrangement)
            {
                case Arrangement.Horizontal:
                    x = (index / preLine) * (cellWidth + widthSpace);
                    y = -(index % preLine) * (cellHeight + hegithSpace);
                    break;
                case Arrangement.Vertical:
                    x = (index % preLine) * (cellWidth + widthSpace);
                    y = -(index / preLine) * (cellHeight + hegithSpace);
                    break;
            }
        }
        return new Vector3(x, y, z);
    }

    /// <param name="dataIndex">Data index.</param>
    private void CreateItem(int dataIndex)
    {
        UIDynamicItem item;
        if (unUseItem.Count > 0)
        {
            item = unUseItem.Dequeue();
        }
        else
        {
            item = AddChild(goItemPrefab, content).AddComponent<UIDynamicItem>();
        }
        item.root = this;
        item.Index = dataIndex;
        item.transform.localPosition = GetLocalPositionByIndex(item.Index);
        item.name = dataIndex.ToString("D5");
        if (listItem.Count > 0)
        {
            var endIndex = listItem[^1].Index;
            if (item.Index > endIndex)
                item.transform.SetAsLastSibling();
            else
                item.transform.SetAsFirstSibling();
        }
        item.gameObject.SetActive(true);
        listItem.Add(item);
        CallUpdateItem(item);
    }

    /// </summary>
    /// <param name="item">Item.</param>
    private void CallUpdateItem(UIDynamicItem item)
    {
        if (UpdateItem != null)
            UpdateItem(item.gameObject, item.Index);
    }


    /// <param name="item">Item.</param>
    private void CallCollectItem(UIDynamicItem item)
    {
        if (CollectItem != null)
            CollectItem(item.gameObject, item.Index);
    }

    /// <summary>
    /// check in List
    /// </summary>
    /// <returns><c>true</c> if this instance is exist data by data index the specified dataIndex item; otherwise, <c>false</c>.</returns>
    /// <param name="dataIndex">Data index.</param>
    /// <param name="item">Item.</param>
    private bool IsExistDataByDataIndex(int dataIndex, out UIDynamicItem item)
    {
        item = null;
        if (listItem == null || listItem.Count <= 0)
        {
            return false;
        }
        for (int i = 0; i < listItem.Count; i++)
        {
            if (listItem[i].Index == dataIndex)
            {
                item = listItem[i];
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// According to the content offset, calculate the row or column in the data list where the current display starts
    /// </summary>
    /// <returns>The current scroll per line index.</returns>
    private int GetCurScrollPerLineIndex()
    {
        int index = 0;
        switch (arrangement)
        {
            case Arrangement.Horizontal:
                index = Mathf.CeilToInt(Mathf.Abs(Mathf.Clamp(content.anchoredPosition.x, max, 0))/ (cellWidth + widthSpace));
                break;
            case Arrangement.Vertical:
                index = Mathf.CeilToInt(Mathf.Clamp(content.anchoredPosition.y, 0, max) / (cellHeight + hegithSpace));
                break;
        }
        return Mathf.Max(index-1,0);
    }


    /// <summary>
    /// set Content size
    /// </summary>
    private void SetUpdateContentSize()
    {
        int lineCount = Mathf.CeilToInt((float)dataCount / preLine);
        switch (arrangement)
        {
            case Arrangement.Horizontal:
                {
                    Vector2 before = content.sizeDelta;
                    content.sizeDelta = new Vector2(cellWidth * lineCount + widthSpace * Mathf.Max((lineCount - 1), 0) + buttomSpace, content.sizeDelta.y);
                    float maxX = Mathf.Max(content.sizeDelta.x - scrollRectTrans.sizeDelta.x, 0);
                    if (content.sizeDelta.x < before.x && content.anchoredPosition.x < maxX)
                    {
                        content.anchoredPosition = new Vector2(maxX,content.anchoredPosition.y);
                    }
                    max =  Mathf.Min(0,scrollRectTrans.sizeDelta.x - content.sizeDelta.x);
                }
                break;
            case Arrangement.Vertical:
                {
                    Vector2 before = content.sizeDelta;
                    content.sizeDelta = new Vector2(content.sizeDelta.x, cellHeight * lineCount + hegithSpace * Mathf.Max((lineCount - 1), 0) + buttomSpace);
                    float maxY = Mathf.Max(content.sizeDelta.y - scrollRectTrans.sizeDelta.y,0);
                    if (content.sizeDelta.y < before.y && content.anchoredPosition.y> maxY)
                    {
                        content.anchoredPosition = new Vector2(content.anchoredPosition.x, maxY);
                    }
                    max = Mathf.Max(0,content.sizeDelta.y - scrollRectTrans.sizeDelta.y); 
                }
                break;
        }
    }


    /// <returns>The child.</returns>
    /// <param name="goPrefab">Go prefab.</param>
    /// <param name="parent">Parent.</param>
    private GameObject AddChild(GameObject goPrefab, Transform parent)
    {
        if (goPrefab == null || parent == null)
        {
            Debug.LogError((object)"UIWarpContent.cs addChild(goPrefab = null  || parent = null)");
            return null;
        }
        GameObject goChild = GameObject.Instantiate(goPrefab) as GameObject;
        goChild.layer = parent.gameObject.layer;
        goChild.transform.SetParent(parent, false);
        (goChild.transform as RectTransform).pivot = new Vector2(0, 1);
        return goChild;
    }

    void OnDestroy()
    {

        scrollRect = null;
        content = null;
        goItemPrefab = null;
        UpdateItem = null;

        listItem.Clear();
        unUseItem.Clear();

        listItem = null;
        unUseItem = null;
    }
}

