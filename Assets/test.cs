using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.PlayerLoop;
using System.Threading;
using Cysharp.Threading.Tasks;
using Unity.Mathematics;
using EasyGPUInstancingMath;
using Unity.VisualScripting;

public class test : MonoBehaviour
{
    public Transform tt;
    public async UniTask FireAndForgetMethod()
    {
    // 干点啥...
        await UniTask.Yield();
    }
    public void Caller()
    {
        FireAndForgetMethod().Forget();
    }


    // Start is called before the first frame update
    void Start()
    {
        //SpinLock sl;
        //Thread.SpinWait(1111)；
        
        //UniversalRenderPipelineAsset urpAsset =  (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
        //UniversalRendererData rd  = null;
        //rd.depthPrimingMode = DepthPrimingMode.Auto;// Auto 模式下引擎会自动判断是否使用 Z-Prepass
        //Application.targetFrameRate = 10;

         int[] theArray1 = {3, 6, 4, 2, 1, 7};
        var theList = theArray1.ToList();
        TestPolygon.Quick_Sort(theList);

        // var theQ = Quaternion.AngleAxis(30,Vector3.up);
        // var theRA = Vector3.right;
        // theQ = theQ.MultiplyQuaternion(Quaternion.AngleAxis(30,theRA));
        // var theFA = Vector3.forward;
        // theQ = theQ.MultiplyQuaternion(Quaternion.AngleAxis(30,theFA));
        // var theMat = Matrix4x4.Rotate(theQ);
        
        var theC = GetComponent<Camera>();
        
        var vSize = theC.orthographicSize*2;
        var aspectRatio = (float)Screen.width/Screen.height;
        var hSize = aspectRatio * vSize;
        
var myQ = transform.rotation;
    myQ.toAxisAngle(out var tAngle, out var tAxis);


        if(tt)
       {
            var theQ = Quaternion.AngleAxis(30,Vector3.up);
            var theRA = Vector3.right;
            theQ = theQ.MultiplyQuaternion(Quaternion.AngleAxis(30,theRA));

            
            var tUp = Vector3.up;
            var newForward = tt.position - transform.position;
            newForward.Normalize();
            var newRight = Vector3.Cross(tUp, newForward);
            newRight.Normalize();
            var newUp = Vector3.Cross(newForward, newRight);
            newUp.Normalize();
            var theMat = Matrix4x4.identity;
            theMat.SetColumn(0, newRight);
            theMat.SetColumn(1, newUp);
            theMat.SetColumn(2, newForward);
            var ttQ = theMat.GetR();
            
        }

        var fff =  theC.transform.forward;
        var uuu =  theC.transform.up;
        var rrr =  theC.transform.right;
        var pm = theC.projectionMatrix;
var glPm = GL.GetGPUProjectionMatrix(pm, false);
bool isEqu = pm.Equals(glPm);

        var vm = theC.worldToCameraMatrix;
        var tf = transform.forward;
        var m1 = transform.worldToLocalMatrix;
        var m2 = transform.localToWorldMatrix;


        if(tt)
       {

            theC.transform.LookAt(tt);
       }

       var fff1=  theC.transform.forward;
       var uuu1 =  theC.transform.up;
       var rrr1 =  theC.transform.right;

        var m11 = transform.worldToLocalMatrix;
        var m21 = transform.localToWorldMatrix;



        List<Vector2> vList = new List<Vector2>();
        vList.Add(new Vector2(0,0));
        vList.Add(new Vector2(4,0));
        vList.Add(new Vector2(0,3));
        var tV = new Vector2(1,1);
        var s0 = 0f;
        var s1 = 0f;
        var s2 = 0f;
        EasyGPUInstancingMath.MathGeometry.CenterTriangleIntersect(vList, tV, ref s0, ref s1, ref s2);

        EasyGPUInstancingMath.MathGeometry.RayTriangleIntersect(vList, tV, ref s0, ref s1, ref s2);

        EasyGPUInstancingMath.MathGeometry.rayTriangleIntersect_ad(vList, tV, ref s0, ref s1, ref s2);
        
        int i, j;
        bool c = false;
        var count = 5;
        for (i = 0, j = count - 1; i < count; j = i++)
        {
           
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log($"Update--Time.deltaTime={Time.deltaTime},Time.time={Time.time},Time.realtimeSinceStartup={Time.realtimeSinceStartup}");
        
    }

    void FixedUpdate()
    {
       // Debug.Log($"FixedUpdate--Time.time={Time.time},Time.realtimeSinceStartup={Time.realtimeSinceStartup}");
        
    }

}
