using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Mathematics;
using UnityEngine;


public class ComputeTest : MonoBehaviour
{
    public string GetReferenceAddress(object obj)
    {
        
        var theRes = "";
        try
        {
            if (obj == null)
            {
                return theRes;
            }

            var theTemp = "";
            int[] ia = obj as int[];
            unsafe
            {
                fixed (int* ptr = ia)
                {
                    theTemp = ((int) (ptr + 0)).ToString("x");
                }
            }
            
            GCHandle handle = GCHandle.Alloc(obj, GCHandleType.Pinned);
            theRes = GCHandle.ToIntPtr(handle).ToString("x");
            handle.Free();
            return theRes;
        }
        catch (Exception e)
        {
            Debug.LogError($"exception is {e.ToString()}");
            return theRes;
        }
    }
    
    public string pName;
    public bool deleteTo = false;
    public bool deleteTo1 = false;
    // Start is called before the first frame update
    private GameObject cubeOriginal;
    private GameObject cubeInstance;
    private int[] TestList;
    void Start()
    {
        cubeOriginal = Resources.Load<GameObject>(pName);
        cubeInstance = GameObject.Instantiate(cubeOriginal);
        cubeInstance.transform.localPosition = Vector3.left;
        var theCount = 10 * 1024 * 1024;
        TestList = new int[theCount];
        Debug.Log($"TestList is {GetReferenceAddress(TestList)}");
    }

    public bool DoArray1 = false;
    private int[] testArray1;
    
    public bool DoArray2 = false;
    private int[] testArray2;

    private void Update()
    {
        if (DoArray1)
        {
            DoArray1 = false;
            testArray1 = new int[10 * 1024];
            Debug.Log($"testArray2 is {GetReferenceAddress(testArray1)}");
        }

        if (DoArray2)
        {
            DoArray2 = false;
            testArray2 = new int[2 * 1024 * 1024];
            Debug.Log($"testArray2 is {GetReferenceAddress(testArray2)}");
        }

        if (testArray1 != null && deleteTo)
        {
            testArray1 = null;
            GC.Collect(2, GCCollectionMode.Optimized, true, false);
            int i = 0;
            Debug.Log($"----TestList is {GetReferenceAddress(TestList)}");
            Debug.Log($"----testArray2 is {GetReferenceAddress(testArray2)}");
        }

        if (cubeInstance!= null &&deleteTo1)
        {
            Destroy(cubeInstance);
            Resources.UnloadUnusedAssets();
        }
    }

    void initPlane( Vector3 normal, float dist, out Vector3 resultNormal, out float resultDis)
    {
        Hashtable ht = new Hashtable();

        Dictionary<int, int> dd = new Dictionary<int, int>();
        
        float oneOverLength = 1 / Vector3.Magnitude(normal);
        resultNormal = normal * oneOverLength;
        resultDis = dist * oneOverLength;
    }

    
    private void OnDrawGizmos()
    {
        var mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return;
        }

        float fov = mainCamera.fieldOfView;
        float asp = mainCamera.aspect;  

        //然后计算获得一个yf参数，用来表示视锥体的上下侧面与xz平面的偏移量。
        float yf = Mathf.Tan(fov/2 * Mathf.Deg2Rad);
        //然后计算一下xf参数，同理，用来表示视锥体的左右侧面与yz平面的偏移量。
        float xf = yf * asp;  

        //然后是视锥体四个侧边（也就是不在近平面或原平面上的边）的方向向量。
        var transform1 = Camera.main.transform;
        var forward = transform1.forward;
        var right = transform1.right;
        var up = transform1.up;
        var r_xf = right * xf;
        var u_yf = up * yf;
        Vector3 f0 = forward - r_xf - u_yf;  
        Vector3 f1 = forward - r_xf + u_yf;  
        Vector3 f2 = forward + r_xf - u_yf;  
        Vector3 f3 = forward + r_xf + u_yf;
        
        Gizmos.color = Color.red;
        // Gizmos.DrawLine(mainCamera.transform.position, forward);
        // Gizmos.color = Color.green;
        // Gizmos.DrawLine(mainCamera.transform.position, r_xf);
        // Gizmos.DrawLine(mainCamera.transform.position, (forward-r_xf));
        // Gizmos.color = Color.blue;
        // Gizmos.DrawLine(mainCamera.transform.position, u_yf);
        // Gizmos.DrawLine(mainCamera.transform.position + (forward-r_xf), -f0);
        // Gizmos.color = Color.black;
        var thePosition = mainCamera.transform.position;
        Gizmos.DrawRay(thePosition, f0.normalized);
        Gizmos.DrawRay(thePosition, f1.normalized);
        Gizmos.DrawRay(thePosition, f2.normalized);
        Gizmos.DrawRay(thePosition, f3.normalized);

        var near_LB = thePosition + f0 * mainCamera.nearClipPlane;
        var near_LT = thePosition + f1 * mainCamera.nearClipPlane;
        var near_RB = thePosition + f2 * mainCamera.nearClipPlane;
        var near_RT = thePosition + f3 * mainCamera.nearClipPlane;
        
        var far_LB = thePosition + f0 * mainCamera.farClipPlane;
        var far_LT = thePosition + f1 * mainCamera.farClipPlane;
        var far_RB = thePosition + f2 * mainCamera.farClipPlane;
        var far_RT = thePosition + f3 * mainCamera.farClipPlane;

        //计算摄像机的FrustumPlanes
            var panelNormal_L = Vector3.Cross(f1.normalized, f0.normalized).normalized;
            var dis_L = -Vector3.Dot(panelNormal_L.normalized, near_LB);
            var panelNormal_R = Vector3.Cross(f2.normalized, f3.normalized).normalized;
            var dis_R = -Vector3.Dot(panelNormal_R.normalized, near_RT);
            var panelNormal_B = Vector3.Cross(f0.normalized, f2.normalized).normalized;
            var dis_B = -Vector3.Dot(panelNormal_B.normalized, near_LB);
            var panelNormal_T = Vector3.Cross(f3.normalized, f1.normalized).normalized;
            var dis_T = -Vector3.Dot(panelNormal_T.normalized, near_LT);
            
            var panelNormal_N = Vector3.Cross((near_RB - near_LB).normalized, (near_LT - near_LB).normalized).normalized;
            var dis_N = -Vector3.Dot(panelNormal_N.normalized, near_LB);
            
            var panelNormal_F = Vector3.Cross((far_LT - far_LB).normalized,(far_RB - far_LB).normalized).normalized;
            var dis_F = -Vector3.Dot(panelNormal_F.normalized, far_LB);
        //----------
        
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(near_LB, far_LB);
        Gizmos.DrawLine(near_LT, far_LT);
        Gizmos.DrawLine(near_RB, far_RB);
        Gizmos.DrawLine(near_RT, far_RT);
        
        Plane[] ps = GeometryUtility.CalculateFrustumPlanes(mainCamera);
        Gizmos.color = Color.black;
        // var theDot = Vector3.Dot((near_LT - near_LB),ps[0].normal) ;
        // var theDot1 = Vector3.Dot((far_LB - near_LB).normalized,ps[0].normal) ;
        Gizmos.DrawRay((near_LB +  (near_LT - near_LB) * 0.5f), ps[0].normal);
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay((near_RB +  (near_RT - near_RB) * 0.5f), ps[1].normal);
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay((near_LB +  (near_RB - near_LB) * 0.5f), ps[2].normal);
        Gizmos.color = Color.green;
        Gizmos.DrawRay((near_LT +  (near_RT - near_LT) * 0.5f), ps[3].normal);
    }

    private void OnEnable()
    {
       
       
    }
    
}
