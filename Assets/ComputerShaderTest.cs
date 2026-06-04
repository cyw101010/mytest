using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

struct bufferS
{
    public int3 logInfo;
    public int3 Id;
    //int step;
};

struct bufferT
{
    public int3 logInfo;
    public int2 pos;
    //int step;
};

public class ComputerShaderTest : MonoBehaviour
{
    public ComputeShader mSumArea;
    // Start is called before the first frame update
    public ComputeShader mCreateRt;

    private RenderTexture mRt;
    private void HandleCreateRt()
    {
        mRt = new RenderTexture(16, 8, GraphicsFormat.R32_UInt, GraphicsFormat.None);
        mRt.enableRandomWrite = true;
        mRt.Create();
        var theSize = Marshal.SizeOf(typeof(bufferT));
        var theLogBuffer = new ComputeBuffer(128, theSize);
        mCreateRt.SetBuffer(0, "resultOut", theLogBuffer);
        mCreateRt.SetTexture(0, "RtResult", mRt);
        mCreateRt.Dispatch(0, 1, 8, 1);

        StringBuilder sb = new StringBuilder();
        var theLogData = new bufferT[128];
        theLogBuffer.GetData(theLogData);
        for (int i = 0; i < 128; i++)
        {
            sb.Append($"{theLogData[i].logInfo.ToString()},");
        }
        Debug.Log($"sb is {sb.ToString()}");
        
    }
    void Start()
    {
        HandleCreateRt();
        
        RenderTexture tempRt = new RenderTexture(16, 8, GraphicsFormat.R32_UInt, GraphicsFormat.None);
        tempRt.enableRandomWrite = true;
        tempRt.Create();
        //var theSize = Marshal.SizeOf(typeof(float));
        
        //mCs.SetInts("disPatch", new int[3]{1,1,1});
        var theSize = Marshal.SizeOf(typeof(bufferS));
        var theLogBuffer = new ComputeBuffer(128, theSize);
        mSumArea.SetBuffer(0, "resultOut", theLogBuffer);
        mSumArea.SetInt("imageInWidth", 8);
        mSumArea.SetTexture(0, "imageIn", mRt);
        mSumArea.SetTexture(0, "imageOut", tempRt);
        mSumArea.Dispatch(0, 8, 1, 1);
        
        StringBuilder sb = new StringBuilder();
        
        var theLogData = new bufferS[128];
        theLogBuffer.GetData(theLogData);
        int index = 0;
        for (int i = 0; i < 128; i++)
        {
            if (index == 15)
            {
                sb.Append($"{theLogData[i].logInfo.z.ToString()},\n");
                index =0;
            }
            else
            {
                sb.Append($"{theLogData[i].logInfo.z.ToString()},");
                index++;
            }
            
        }
        Debug.Log($"sb is {sb.ToString()}");
        
        //mSumArea.SetBuffer(0, "resultOut", theLogBuffer);
        mSumArea.SetInt("imageInHeight", 4);
        mSumArea.SetTexture(1, "imageIn", tempRt);
        mSumArea.SetTexture(1, "imageOut", mRt);
        mSumArea.Dispatch(1, 16, 1, 1);
        
        
        mSumArea.SetBuffer(2, "resultOut", theLogBuffer);
        mSumArea.SetTexture(2, "imageIn", mRt);
        mSumArea.Dispatch(2, 1, 8, 1);
        sb.Clear();
        theLogBuffer.GetData(theLogData);
        index = 0;
        for (int i = 0; i < 128; i++)
        {
            if (index == 15)
            {
                sb.Append($"{theLogData[i].logInfo.z.ToString()},\n");
                index =0;
            }
            else
            {
                sb.Append($"{theLogData[i].logInfo.z.ToString()},");
                index++;
            }
        }
        Debug.Log($"sb is {sb.ToString()}");
        
        tempRt.Release();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
