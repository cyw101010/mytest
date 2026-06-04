using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class Turntable : MonoBehaviour
{
    #region 动态设置转盘
    [Range(3, 9)]
    public int theHCount = 5;
    [Range(3, 5)]
    public int theVCount = 5;
    [Range(20,50)]
    public int mMaxHz = 20;
    #endregion
    
    public Image mOriginalImage;
    public Transform mImageContainer;
    public TMP_InputField mTargetNumIF;
    public Text mTips;
    public Button mStartBt;
    
    private List<Image> mImageList;
    private int mJumpIndex = 0;
    private int mCurPlayCount = 0;
    private int mCurStage = -1;
    
    private float mLogicTime = 0;
    private Image mPreImage = null;
    private Color mPreImageColor = Color.black;
    private List<KeyValuePair<int, float>> mSpineStages = new List<KeyValuePair<int, float>>();

    private float mImageWidth;
    private float mImageHeight;
    
    private void Awake()
    {
        TransFormInit();
    }

    private int[] mArray;
    void Start()
    {
        TurntableInit();
        Profiler.BeginSample("1121321312321312");
        mArray = new int[100 * 1024 * 1024];
        Profiler.EndSample();
    }

    private float ff = 0;
    void Update()
    {
        ff += Time.deltaTime;
        if (ff >= 2.0f)
        {
            mArray = new int[1 * 1024 * 1024];
            ff = 0;
        }
        
        
        HandleSpineUpdate();
    }

    private void TransFormInit()
    {
        if (mOriginalImage == null)
        {
            mOriginalImage = transform.Find("Image")?.GetComponent<Image>();
        }
        if (mImageContainer == null)
        {
            mImageContainer = transform.Find("ImageContainer");;
        }
        if (mStartBt == null)
        {
            mStartBt = transform.Find("StartBt")?.GetComponent<Button>();
        }
        if (mTargetNumIF == null)
        {
            mTargetNumIF = transform.Find("TargetNumIF")?.GetComponent<TMP_InputField>();
        }
        if (mTips == null)
        {
            mTips = transform.Find("Tips")?.GetComponent<Text>();
        }
        
        if (mOriginalImage == null 
            || mImageContainer == null 
            || mStartBt == null 
            || mTargetNumIF == null 
            || mTips == null)
        {
            Debug.LogError("Awake Error");
            return;
        }
        
        var theTsRect = mOriginalImage.GetComponent<RectTransform>().rect;
        mImageWidth = theTsRect.width;
        mImageHeight = theTsRect.height;
        mTargetNumIF.contentType = TMP_InputField.ContentType.IntegerNumber;
        mStartBt.onClick.AddListener(SpineAction);
    }
    
    
    private void TurntableInit()
    {
        try
        {
            var theTempWidth = (theHCount + 1) * 5 + theHCount * mImageWidth;
            var theTempHeight = (theVCount + 1) * 5 + theVCount * mImageHeight;
            mImageContainer.GetComponent<RectTransform>().sizeDelta = new Vector2(theTempWidth, theTempHeight);
            
            theTempWidth = (theTempWidth - mImageWidth) * 0.5f;
            theTempHeight = (theTempHeight - mImageHeight) * 0.5f;
            
            var theListCount = theHCount * 2 + (theVCount - 2) * 2;
            mImageList = new List<Image>(theListCount);
            int temp = 0;
            int curState = 0;
            for (int i = 0; i < theListCount; i++)
            {
                var theImage = GameObject.Instantiate(mOriginalImage, mImageContainer);
                theImage.name = $"{i.ToString()}";
                var theText = theImage.GetComponentInChildren<TextMeshProUGUI>();
                if (theText != null)
                {
                    theText.text = $"{(i+1).ToString()}";
                }
                
                
                mImageList.Add(theImage);
                var theX = 5.0f;
                var theY = -5.0f;
                if (curState == 0)
                { 
                    theX = 5 * (temp + 1) + temp * mImageWidth;
                    temp++;
                    if (temp == theHCount)
                    {
                        curState = 1;
                        temp = 1;
                    }
                }
                else if (curState == 1)
                {
                     theX = 5 * theHCount + (theHCount - 1) * mImageWidth;
                     theY = 5 * (temp + 1) + temp * mImageHeight;
                     theY = -theY;
                     temp++;
                    if (temp == theVCount)
                    {
                        curState = 2;
                        temp = theHCount - 1;
                    }
                }
                else if (curState == 2)
                {
                    temp--;
                     theX = 5 * (temp + 1) + temp * mImageWidth;
                     theY = 5 * theVCount  + (theVCount - 1) * mImageHeight;
                     theY = -theY;
                    
                    if (temp == 0)
                    {
                        curState = 3;
                        temp = theVCount - 1;
                    }
                }
                else if (curState == 3)
                {
                    temp--;
                    theY = 5 * (temp + 1) + temp * mImageHeight;
                    theY = -theY;
                    
                    if (temp == 0)
                    {
                        curState = 3;
                        temp = theVCount - 2;
                    }
                }
                theImage.transform.localPosition = new Vector3(theX - theTempWidth, theY + theTempHeight);
            }
            
            mOriginalImage.gameObject.SetActive(false);
            mTips.text = $"请输入1-{theListCount.ToString()}中的整数数字,代表要停止的位置";
        }
        catch (Exception e)
        {
            Debug.LogError($"TurntableInit() Ex:{e.ToString()}");
        }
        
    }
    
    private void SpineAction()
    {
        if (mCurStage != -1)
        {
            Debug.LogError($"Spine is executing");
            return;
        }
        var theValue = mTargetNumIF.text;
        var theNumber = int.Parse(theValue);
        HandleSpine(theNumber);
    }
    
    private void HandleSpineFinished()
    {
        if(mImageList != null)
        {
            for (int i = 0; i < mImageList.Count; i++)
            {
                var theImage = mImageList[i];
                var theText = theImage.GetComponentInChildren<TextMeshProUGUI>();
                if (theText != null)
                {
                    theText.text = $"{100.ToString()}";
                }
            }
        }
        
        {//clear
            Debug.Log($"Spine Finished, mAllPlayCount:{mJumpIndex+1}");
            mJumpIndex = 0;
            mCurStage = -1;
            mSpineStages?.Clear();
        }
    }

    private void HandleSpineUpdate()
    {
        if (mSpineStages == null || mImageList == null)
        {
            return;
        }
        if(mCurStage >= 0 && mCurStage < mSpineStages.Count)
        {
            mLogicTime += Time.deltaTime;
            if (mLogicTime < mSpineStages[mCurStage].Value)
            {
                return;
            }

            mLogicTime = 0;
            var theIndex = mJumpIndex % mImageList.Count;
            var theItem = mImageList[theIndex];
            if (mPreImage)
            {
                mPreImage.color = mPreImageColor;
            }

            mPreImage = theItem;
            mPreImageColor = theItem.color;
            theItem.color = Color.red;

            mJumpIndex++;
            mCurPlayCount++;
            if (mCurPlayCount == mSpineStages[mCurStage].Key)
            {//next
                Debug.Log($"stage[{mCurStage}], mCurPlayCount:{mCurPlayCount}");
                mCurStage++;
                mCurPlayCount = 0;
                if (mCurStage == mSpineStages.Count)
                {
                    theItem.color = Color.green;
                    HandleSpineFinished();
                }
            }
        }
    }
    
    private void HandleSpine(int targetNum)
    {
        if (mImageList == null)
        {
            return;
        }
        
        if (targetNum < 1 || targetNum > mImageList.Count)
        {
            Debug.LogError($"HandleSpine Error-[{targetNum.ToString()}]");
            return;
        }

        if (mSpineStages == null)
        {
            mSpineStages = new List<KeyValuePair<int, float>>();
        }
        mSpineStages.Clear();
        
        var theHz = mMaxHz;
        var theAll = 0;
        while (true )
        {
            var tempTime = Random.Range(1.0f, 3.0f);
            theHz -= 3;
            if (theHz <= 2)
            {
                theHz = 2;
                tempTime = 2;
            }
            
            var tempInterval = 1 / (float) theHz;
            var playCount = (int)((float)theHz * tempTime);
            theAll += playCount;
            
            mSpineStages.Add(new KeyValuePair<int, float>(playCount, tempInterval));
            
            if (theHz == 2)
            {
                break;
            }
        }

        var theMod = theAll % mImageList.Count;
        var theExtra = 0;
        if (theMod < targetNum)
        {
            theExtra = targetNum - theMod;
        }
        else
        {
            theExtra = mImageList.Count + targetNum - theMod;
        }

        
        if (theExtra > 0)
        {
            var temp = mSpineStages[0];
            var theCount = temp.Key + theExtra;
            mSpineStages[0]= new KeyValuePair<int, float>(theCount, temp.Value);
        }
        
        {
            Debug.Log($"HandleSpine--AllJump:{theAll+theExtra}");
            foreach (var stage in mSpineStages)
            {
                Debug.Log($"HandleSpine--{stage.Key}:{stage.Value}");
            }
        }

        for (int i = 0; i < mImageList.Count; i++)
        {
            var theImage = mImageList[i];
            var theText = theImage.GetComponentInChildren<TextMeshProUGUI>();
            if (theText != null)
            {
                theText.text = $"{(i + 1).ToString()}";
            }
        }
        
        mJumpIndex = 0;
        mCurStage = 0;
        mCurPlayCount = 0;
        mLogicTime = 0;
        if (mPreImage)
        {
            mPreImage.color = mPreImageColor;
        }
        
    }
}
