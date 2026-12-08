using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class UIIrregularDynamic : MonoBehaviour
{
    #region mono

    /// <summary>
    /// did play anim when init data?
    /// </summary>
    public bool initAnim;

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
    /// CellSize
    /// </summary>
    public Func<int, Vector2> CellSize;

    /// <summary>
    /// widthSpace
    /// </summary>
    public float widthSpace = 0f;

    /// <summary>
    /// hegithSpace
    /// </summary>
    public float hegithSpace = 0f;

    /// <summary>
    /// bottom Space
    /// </summary>
    public float buttomSpace = 0f;

    /// <summary>
    /// pre view line
    /// </summary>
    public int preViewSpace = 1;

    public ScrollRect scrollRect;
    public RectTransform content;
    public GameObject goItemPrefab;

    #endregion

    #region var

    private int _dataCount;
    private int _curScrollPerLineIndex = -1;

    /// <summary>
    /// updatecallback
    /// </summary>
    public UnityAction<GameObject, int> UpdateItem;

    /// <summary>
    /// recyclecallback
    /// </summary>
    public UnityAction<GameObject, int> CollectItem;

    /// <summary>
    /// use list
    /// </summary>
    private List<UIIrregularDynamicItem> _listItem = new();

    /// <summary>
    /// Recycle list
    /// </summary>
    //private Queue<UIIrregularDynamicItem> _unUseItem = new();

    private List<UIIrregularDynamicItem> _unUseListItem = new();

    /// <summary>
    /// The scroll rect trans.
    /// </summary>
    private RectTransform _scrollRectTrans;

    private Coroutine _coroutine;
    private float _max;

    #endregion

    private Vector3 CollectPosition => new Vector3(-widthSpace, hegithSpace);
    private Rect ScrollRect => ((RectTransform)transform).rect;
    private float ArrangementHeight => arrangement == Arrangement.Horizontal ? ScrollRect.height : ScrollRect.width;
    private float ArrangementWidth => arrangement == Arrangement.Horizontal ? ScrollRect.width : ScrollRect.height;
    
    private readonly Dictionary<int, Vector3> _cachePositions = new ();
    private readonly Dictionary<int, int> _cacheStartLineIndex = new ();
    private readonly Dictionary<int, int> _cacheEndLineIndex = new ();

    private void Awake()
    {
        scrollRect.onValueChanged.AddListener(OnValueChanged);
        if (goItemPrefab != null && goItemPrefab.transform.IsChildOf(transform))
            goItemPrefab.transform.position = GetLocalPositionByIndex(-1);
    }

    private RectTransform ScrollRectTrans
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

    #region Test Editor

    /// <summary>
    /// editor
    /// </summary>
    [ContextMenu("Execute")]
    public void Execute()
    {
        _curScrollPerLineIndex = -1;
        foreach (var t in _listItem.Where(t => t != null))
        {
            DestroyImmediate(t.gameObject);
        }

        //var arr = _unUseItem.ToArray();
        var arr = _unUseListItem;
        foreach (var t in arr)
        {
            DestroyImmediate(t.gameObject);
        }

        _listItem.Clear();
        _unUseListItem.Clear();
        UpdateItem = UpdateItemForTest;
        CellSize = CellSizeForTest;
        Init(TestVector2s.Count);
    }

    public List<Vector2> TestVector2s = new();

    private Vector2 CellSizeForTest(int index)
    {
        return TestVector2s[index];
    }

    private void UpdateItemForTest(GameObject gameObj, int i)
    {
        //GameLogger.Log($"Executed test data index:{i}");
    }

    #endregion

    public void Init(int dataCount, GameObject prefab)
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
        if (scrollRect == null || content == null || goItemPrefab == null)
        {
            Debug.LogError((object)("check:<" + gameObject.name +
                                    "> UIWarpContent { ScrollRect、Content、GoItemPrefab } val...."));
            PrintErrorInfo();
            return;
        }
        Reset();
        StopAllCoroutine();
        _dataCount = dataCount;
        if (_curScrollPerLineIndex != -1)
            _curScrollPerLineIndex = GetCurScrollPerLineIndex();
        if (_curScrollPerLineIndex == -1)
        {
            SetUpdateContentSize();
            if (initAnim)
                _coroutine = StartCoroutine(SetUpdateRectItemCor(0));
            else
                SetUpdateRectItem(0);
        }
        else if (dataCount < _dataCount)
        {
            SetUpdateContentSize();
            _coroutine = StartCoroutine(SetUpdateRectItemCor(GetCurScrollPerLineIndex(), true));
            SetUpdateRectItem(GetCurScrollPerLineIndex(),true);
        }
        else
        {
            SetUpdateContentSize();
            _coroutine = StartCoroutine(SetUpdateRectItemCor(_curScrollPerLineIndex, true));
            SetUpdateRectItem(_curScrollPerLineIndex,true);
        }
    }

    /// <summary>x
    /// scroll
    /// </summary>
    /// <param name="vt2">Vt2.</param>
    private void OnValueChanged(Vector2 vt2)
    {
        var scrollPerLineIndex = GetCurScrollPerLineIndex();
        if (scrollPerLineIndex == _curScrollPerLineIndex)
        {
            return;
        }

        SetUpdateRectItem(scrollPerLineIndex);
    }

    private int GetStartIndex(int startLine)
    {
        
        if (_cacheStartLineIndex.TryGetValue(startLine, out var index))
        {
            return index;
        }
        var value = 0f;
        var line = 0;
        var counter = 0;
        for (var i = 0; i < _dataCount; i++)
        {
            if (line == startLine) return i;
            var addV = arrangement == Arrangement.Horizontal
                ? CellSize.Invoke(i).y + hegithSpace
                : CellSize.Invoke(i).x + widthSpace;
            var tempV = value + addV;
            var space = arrangement == Arrangement.Horizontal ? hegithSpace : widthSpace;
            if (counter > maxPerLine - 1 || tempV - space > ArrangementHeight)
            {
                counter = 0;
                value = addV;
                line++;
                if (line != startLine) continue;
                _cacheStartLineIndex[startLine] = i;
                return i;

            }
            counter++;
            value = tempV;
        }
        _cacheStartLineIndex[startLine] = line;
        return line;
    }

    private int GetEndIndex(int startIndex)
    {
        if (_cacheEndLineIndex.TryGetValue(startIndex, out var index))
        {
            return index;
        }
        var value = 0f;
        var tempValue = 0f;
        var totalValue = 0f;
        var counter = 0;
        var line = 0;
        for (var i = startIndex; i < _dataCount; i++)
        {
            var addV = arrangement == Arrangement.Horizontal
                ? CellSize.Invoke(i).y + hegithSpace
                : CellSize.Invoke(i).x + widthSpace;
            var tempV = value + addV;
            var tempValue2 = arrangement == Arrangement.Horizontal
                ? CellSize.Invoke(i).x + widthSpace
                : CellSize.Invoke(i).y + hegithSpace;
            var space = arrangement == Arrangement.Horizontal ? hegithSpace : widthSpace;
            if (counter > maxPerLine - 1 || tempV - space > ArrangementHeight)
            {
                counter = 0;
                value = addV;
                totalValue += tempValue;
                tempValue = tempValue2;
                if (totalValue > ArrangementWidth)
                    line++;
                if (line - 2 < preViewSpace) continue;
                _cacheEndLineIndex[startIndex] = i;
                return i;

            }
            counter++;
            value = tempV;
            tempValue = Mathf.Max(tempValue, tempValue2);
        }
        _cacheEndLineIndex[startIndex] = _dataCount - 1;
        return _dataCount - 1;
    }

    /// <param name="scrollPerLineIndex">Scroll per line index.</param>
    /// <param name="forceUpdate">If set to <c>true</c> force update.</param>
    private void SetUpdateRectItem(int scrollPerLineIndex, bool forceUpdate = false)
    {
        _curScrollPerLineIndex = scrollPerLineIndex;
        var startDataIndex = GetStartIndex(scrollPerLineIndex);
        var endDataIndex = GetEndIndex(startDataIndex);
        endDataIndex = Mathf.Min(endDataIndex, _dataCount);
        for (var i = _listItem.Count - 1; i >= 0; i--)
        {
            var item = _listItem[i];
            var index = item.Index;
            if (index < startDataIndex || index > endDataIndex)
            {
                CollectOne(item);
            }
        }

        for (var dataIndex = startDataIndex; dataIndex <= endDataIndex; dataIndex++)
        {
            if (dataIndex >= _dataCount)
            {
                continue;
            }

            if (IsExistDataByDataIndex(dataIndex, out var tmpItem))
            {
                if (forceUpdate)
                {
                    tmpItem.transform.localPosition = GetLocalPositionByIndex(dataIndex);
                    tmpItem.transform.SetSiblingIndex(tmpItem.Index);
                    tmpItem.GetComponent<RectTransform>().sizeDelta = CellSize.Invoke(dataIndex);
                    CallUpdateItem(tmpItem);
                }

                continue;
            }

            CreateItem(dataIndex);
        }
    }

    /// <param name="scrollPerLineIndex">Scroll per line index.</param>
    /// <param name="forceUpdate">If set to <c>true</c> force update.</param>
    private IEnumerator SetUpdateRectItemCor(int scrollPerLineIndex, bool forceUpdate = false, bool showAnim = true)
    {
        _curScrollPerLineIndex = scrollPerLineIndex;
        var startDataIndex = GetStartIndex(scrollPerLineIndex);
        var endDataIndex = GetEndIndex(startDataIndex);
        endDataIndex = Mathf.Min(endDataIndex, _dataCount);
        for (var i = _listItem.Count - 1; i >= 0; i--)
        {
            var item = _listItem[i];
            var index = item.Index;
            if (index < startDataIndex || index > endDataIndex)
            {
                CollectOne(item);
            }
            else
            {
                if (initAnim && showAnim)
                    item.gameObject.SetActive(false);
            }
        }

        for (var dataIndex = startDataIndex; dataIndex <= endDataIndex; dataIndex++)
        {
            if (dataIndex >= _dataCount)
            {
                continue;
            }

            if (IsExistDataByDataIndex(dataIndex, out var tmpItem))
            {
                if (forceUpdate)
                {
                    tmpItem.transform.localPosition = GetLocalPositionByIndex(dataIndex);
                    tmpItem.transform.SetSiblingIndex(tmpItem.Index);
                    tmpItem.GetComponent<RectTransform>().sizeDelta = CellSize.Invoke(dataIndex);
                    CallUpdateItem(tmpItem);
                    if (initAnim && showAnim)
                        yield return new WaitForSeconds(0.02f);
                    tmpItem.gameObject.SetActive(true);
                }

                continue;
            }

            yield return CreateItemCor(dataIndex, showAnim);
        }
    }

    private void CollectOne(UIIrregularDynamicItem item)
    {
        //item.Index = -1;
        item.name = "collectItem";
        _listItem.Remove(item);
        //_unUseItem.Enqueue(item);
        _unUseListItem.Add(item);
        item.transform.localPosition = CollectPosition;
        item.gameObject.SetActive(false);
        CallCollectItem(item);
    }

    /// <returns>The local position by index.</returns>
    /// <param name="index">Index.</param>
    private Vector3 GetLocalPositionByIndex(int index)
    {
        if (_cachePositions.TryGetValue(index, out var pos))
        {
            return pos;
        }
        var x = 0f;
        var y = 0f;
        var value = 0f;
        var tempValue = 0f;
        var totalValue = 0f;
        var counter = 0;
        for (var i = 0; i < _dataCount; i++)
        {
            var addV = arrangement == Arrangement.Horizontal
                ? CellSize.Invoke(i).y + hegithSpace
                : CellSize.Invoke(i).x + widthSpace;
            var tempV = value + addV;
            var tempValue2 = arrangement == Arrangement.Horizontal
                ? CellSize.Invoke(i).x + widthSpace
                : CellSize.Invoke(i).y + hegithSpace;
            var space = arrangement == Arrangement.Horizontal ? hegithSpace : widthSpace;
            if (counter > maxPerLine - 1 || tempV - space > ArrangementHeight)
            {
                counter = 0;
                value = addV;
                totalValue += tempValue;
                tempValue = tempValue2;
            }
            else
            {
                counter++;
                value = tempV;
                tempValue = Mathf.Max(tempValue, tempValue2);
            }

            if (i != index) continue;
            x = arrangement == Arrangement.Horizontal ? totalValue : value - addV;
            y = arrangement == Arrangement.Horizontal ? addV - value : -totalValue;
            break;
        }
        _cachePositions[index] = new Vector3(x, y, 0);
        return _cachePositions[index];
    }

    private UIIrregularDynamicItem GetUnUseItem(int dataIndex)
    {
        var findItem = _unUseListItem.FirstOrDefault(e => e.Index == dataIndex);
        findItem = findItem == null ? _unUseListItem[0] : findItem;
        _unUseListItem.Remove(findItem);
        return findItem;
    }

    /// <param name="dataIndex">Data index.</param>
    private void CreateItem(int dataIndex)
    {
        //var item = _unUseItem.Count > 0
        //    ? _unUseItem.Dequeue()
        //    : AddChild(goItemPrefab, content).AddComponent<UIIrregularDynamicItem>();
        var item = _unUseListItem.Count >0 ? GetUnUseItem(dataIndex) : AddChild(goItemPrefab, content).AddComponent<UIIrregularDynamicItem>();
        item.root = this;
        item.Index = dataIndex;
        item.transform.localPosition = GetLocalPositionByIndex(item.Index);
        item.GetComponent<RectTransform>().sizeDelta = CellSize.Invoke(dataIndex);
        item.name = dataIndex.ToString("D5");
        if (_listItem.Count > 0)
        {
            var endIndex = _listItem[^1].Index;
            if (item.Index > endIndex)
                item.transform.SetAsLastSibling();
            else
                item.transform.SetAsFirstSibling();
        }

        _listItem.Add(item);
        item.gameObject.SetActive(true);
        CallUpdateItem(item);
    }

    /// <param name="dataIndex">Data index.</param>
    private IEnumerator CreateItemCor(int dataIndex, bool showAnim = true)
    {
        var item = _unUseListItem.Count >0 ? GetUnUseItem(dataIndex) : AddChild(goItemPrefab, content).AddComponent<UIIrregularDynamicItem>();
        item.root = this;
        item.Index = dataIndex;
        item.transform.localPosition = GetLocalPositionByIndex(item.Index);
        item.GetComponent<RectTransform>().sizeDelta = CellSize.Invoke(dataIndex);
        item.name = dataIndex.ToString("D5");
        if (_listItem.Count > 0)
        {
            var endIndex = _listItem[^1].Index;
            if (item.Index > endIndex)
                item.transform.SetAsLastSibling();
            else
                item.transform.SetAsFirstSibling();
        }

        _listItem.Add(item);
        CallUpdateItem(item);
        if (initAnim && showAnim)
            yield return new WaitForSeconds(0.02f);
        item.gameObject.SetActive(true);
        
    }

    /// </summary>
    /// <param name="item">Item.</param>
    private void CallUpdateItem(UIIrregularDynamicItem item)
    {
        UpdateItem?.Invoke(item.gameObject, item.Index);
    }


    /// <param name="item">Item.</param>
    private void CallCollectItem(UIIrregularDynamicItem item)
    {
        CollectItem?.Invoke(item.gameObject, item.Index);
    }

    /// <summary>
    /// check in List
    /// </summary>
    /// <returns><c>true</c> if this instance is exist data by data index the specified dataIndex item; otherwise, <c>false</c>.</returns>
    /// <param name="dataIndex">Data index.</param>
    /// <param name="item">Item.</param>
    private bool IsExistDataByDataIndex(int dataIndex, out UIIrregularDynamicItem item)
    {
        item = null;
        if (_listItem is not { Count: > 0 })
        {
            return false;
        }

        foreach (var t in _listItem.Where(t => t.Index == dataIndex))
        {
            item = t;
            return true;
        }

        return false;
    }

    /// <summary>
    /// According to the content offset, calculate the row or column in the data list where the current display starts
    /// </summary>
    /// <returns>The current scroll per line index.</returns>
    private int GetCurScrollPerLineIndex()
    {
        var curOffset = arrangement == Arrangement.Horizontal
            ? Mathf.Abs(Mathf.Clamp(content.anchoredPosition.x, _max, 0))
            : Mathf.Abs(Mathf.Clamp(content.anchoredPosition.y, 0, _max));
        var value = 0f;
        var tempValue = 1f;
        var line = 0;
        var totalValue = 0f;
        var counter = 0;
        for (var i = 0; i < _dataCount; i++)
        {
            var addV = arrangement == Arrangement.Horizontal
                ? CellSize.Invoke(i).y + hegithSpace
                : CellSize.Invoke(i).x + widthSpace;
            var tempV = value + addV;
            var tempValue2 = arrangement == Arrangement.Horizontal
                ? CellSize.Invoke(i).x + widthSpace
                : CellSize.Invoke(i).y + hegithSpace;
            var space = arrangement == Arrangement.Horizontal ? hegithSpace : widthSpace;
            if (counter > maxPerLine - 1 || tempV - space > ArrangementHeight)
            {
                counter = 0;
                value = addV;
                totalValue += tempValue;
                tempValue = tempValue2;
                if (totalValue > curOffset)
                    return Mathf.Max(line - 1, 0);
                line++;
            }
            else
            {
                counter++;
                value = tempV;
                tempValue = Mathf.Max(tempValue, tempValue2);
            }
        }

        return line;
    }

    /// <summary>
    /// set Content size
    /// </summary>
    private void SetUpdateContentSize()
    {
        var totalValue = GetTotalValue();
        switch (arrangement)
        {
            case Arrangement.Horizontal:
            {
                var sizeDelta = content.sizeDelta;
                var before = sizeDelta;
                sizeDelta = new Vector2(totalValue - widthSpace + buttomSpace, sizeDelta.y);
                content.sizeDelta = sizeDelta;
                var maxX = Mathf.Max(sizeDelta.x - ScrollRectTrans.sizeDelta.x, 0);
                if (content.sizeDelta.x < before.x && content.anchoredPosition.x < maxX)
                {
                    content.anchoredPosition = new Vector2(maxX, content.anchoredPosition.y);
                }

                _max = Mathf.Min(0, ScrollRectTrans.sizeDelta.x - content.sizeDelta.x);
            }
                break;
            case Arrangement.Vertical:
            {
                var delta = content.sizeDelta;
                var sizeDelta = delta;
                delta = new Vector2(sizeDelta.x, totalValue - hegithSpace + buttomSpace);
                content.sizeDelta = delta;
                var maxY = Mathf.Max(delta.y - ScrollRectTrans.sizeDelta.y, 0);
                if (content.sizeDelta.y < sizeDelta.y && content.anchoredPosition.y > maxY)
                {
                    content.anchoredPosition = new Vector2(content.anchoredPosition.x, maxY);
                }

                _max = Mathf.Max(0, content.sizeDelta.y - ScrollRectTrans.sizeDelta.y);
            }
                break;
        }
    }

    private float GetTotalValue()
    {
        var value = 0f;
        var tempValue = 1f;
        var totalValue = 0f;
        var counter = 0;
        for (var i = 0; i < _dataCount; i++)
        {
            var addV = arrangement == Arrangement.Horizontal
                ? CellSize.Invoke(i).y + hegithSpace
                : CellSize.Invoke(i).x + widthSpace;
            var tempV = value + addV;
            var tempValue2 = arrangement == Arrangement.Horizontal
                ? CellSize.Invoke(i).x + widthSpace
                : CellSize.Invoke(i).y + hegithSpace;
            var space = arrangement == Arrangement.Horizontal ? hegithSpace : widthSpace;
            if (counter > maxPerLine - 1 || tempV - space > ArrangementHeight)
            {
                counter = 0;
                value = addV;
                totalValue += tempValue;
                tempValue = tempValue2;
            }
            else
            {
                counter++;
                value = tempV;
                tempValue = Mathf.Max(tempValue, tempValue2);
            }
        }

        return totalValue + tempValue;
    }

    /// <returns>The child.</returns>
    /// <param name="goPrefab">Go prefab.</param>
    /// <param name="parent">Parent.</param>
    private static GameObject AddChild(GameObject goPrefab, Transform parent)
    {
        if (goPrefab == null || parent == null)
        {
            Debug.LogError("UIWarpContent.cs addChild(goPrefab = null  || parent = null)");
            return null;
        }

        var goChild = Instantiate(goPrefab, parent, false);
        goChild.layer = parent.gameObject.layer;
        ((RectTransform)goChild.transform).pivot = new Vector2(0, 1);
        return goChild;
    }

    private void OnDestroy()
    {
        scrollRect = null;
        content = null;
        goItemPrefab = null;
        UpdateItem = null;

        _listItem.Clear();
        //_unUseItem.Clear();
        _unUseListItem.Clear();

        _listItem = null;
        //_unUseItem = null;
        _unUseListItem = null;
        StopAllCoroutine();
        Reset();
    }

    private void StopAllCoroutine()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);
        _coroutine = null;
    }

    private void Reset()
    {
        _cacheEndLineIndex.Clear();
        _cachePositions.Clear();
        _cacheStartLineIndex.Clear();
    }
}