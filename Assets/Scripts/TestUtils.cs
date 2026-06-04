using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using EasyGPUInstancingMath;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Serialization.Json;
using UnityEngine;

//[StructLayout(LayoutKind.Explicit)]
//[StructLayout(LayoutKind.Sequential)]
// public class Foobar
// {
//     public int Foo { get; set; }
//     public double Bar { get; set; }
//
//     public int tV;
// }

[ExecuteInEditMode]
public class TestUtils : MonoBehaviour
{
    public float fSpeedX = 0.002f;
    public Transform child;
    // Start is called before the first frame update
    void Start()
    {
        AndroidJavaObject javaObject = new AndroidJavaObject("com.zhyan8.test.JavaTest");
        // 静态无参方法
        int[] intArray = new int[12];
        javaObject.CallStatic("fun1", AndroidJNI.ToIntArray(intArray));
        // 非静态int返回值, N个参数方法
        int val2 = javaObject.Call<int>("fun2", "param", 12);
        Debug.Log("UnityTest, val2=" + val2); // 打印

        // var theGc = GCHandle.Alloc(new Foobar(), GCHandleType.Pinned);
        // theGc.Free();
        //

        WeakReference weakRefObj = new WeakReference(Camera.main);
        if (Camera.main is not null)
        {
            var theProjectionMatrix = Camera.main.projectionMatrix;
            var theWorldToCameraMatrix = Camera.main.worldToCameraMatrix;
            Debug.LogError($"theProjectionMatrix:{theProjectionMatrix}");
            Debug.LogError($"view:{theWorldToCameraMatrix}");
            Debug.LogError($"viewProjection:{theProjectionMatrix*theWorldToCameraMatrix}");
            Debug.LogError($"localPosition:{this.transform.worldToLocalMatrix}");
        }

        var a = new float3(1, 0, 0);
        var b = new float3(0, 1, 0);
        var c = math.cross(a, b);
        Debug.LogError($"theProjectionMatrix:{c}, {GC.MaxGeneration}");
        GC.Collect(1, GCCollectionMode.Forced);
    }

    private void ShowList(List<int> tempList)
    {
        StringBuilder sb = new StringBuilder();
        foreach (var ele in tempList)
        {
            sb.Append($"{ele},");
        }
        Debug.LogError($"theList is {sb.ToString()}");
    }
    
    
    private void OnEnable()
    {
        Camera.main.TryGetCullingParameters(false, out var cullingParams);
        for (int i = 0; i < 6; i++)
        {
            var thePanel = cullingParams.cameraProperties.GetCameraCullingPlane(i);
            Debug.LogError($"Panel{i} is {thePanel.normal}==={thePanel.distance}");
        }
        
        
        int[] theArray = {2, 12, 34, 11, 45, 76, 1, 54, 8, 7};
        var theList = theArray.ToList();
        TestPolygon.HeapSort(theList, true);
        ShowList(theList);
        
        int[] theArray1 = {12, 6, 9, 3, 5, 7};
        theList = theArray1.ToList();
        TestPolygon.Quick_Sort(theList);
        ShowList(theList);
        theList = theArray.ToList();
        TestPolygon.Insert_Sort(theList);
        ShowList(theList);
        
        Debug.LogError($"transform Dir is {transform.worldToLocalMatrix}");
        
        var theP1 = new Vector2(0, 0);
        var theP2 = new Vector2(5, 5);

        var theQ1 = new Vector2(0, 2);
        var theQ2 = new Vector2(2, -8);

        Vector2 cp = Vector2.zero;
        var theRes = TestPolygon.GetCrossPoint(theP1, theP2, theQ1, theQ2, ref cp);
       
        Sample.HandleSample();
    }

    private void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        
    }

    private void OnRenderObject()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (fSpeedX > 0.00001f)
        {
            var transform1 = transform;
            var thePos = transform1.position;
            thePos.x += fSpeedX;
            transform1.position = thePos;
        }
        
    }
}
