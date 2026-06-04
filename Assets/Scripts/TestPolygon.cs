using System;
using System.Collections.Generic;
using UnityEngine;


public static class TestPolygon
{
    static void SwapList(List<int> list, int index1, int index2)
    {
        if (index1 < list.Count && index2 < list.Count)
        {
            var temp = list[index1];
            list[index1] = list[index2];
            list[index2] = temp;
        }
    }

    public static void BubblePop(List<int> list)
    {
        int theCount = list.Count;
        for (int j = 0; j < theCount - 1; j++) {

            for (int i = 0; i < theCount-1 - j ; i++) {
                if (list[i] > list[i+1]){
                    //三角交换
                    SwapList(list, i, i + 1);
                }
            }
        }
    }

    public static void SelectSort(List<int> list)
    {
        var t1 = UnityEngine.Rendering.StencilOp.Invert;
        var t2 = UnityEngine.Rendering.CompareFunction.Always;
        int theCount = list.Count;
        for (int j = 0; j < theCount; j++)
        {
            int min = j;
            for (int i = j+1; i < theCount; i++) {
                if (list[min] > list[i]){
                    min = i;
                }
            }
            SwapList(list, min, j);
        }
    }
    
    private static void BigTopHeap(List<int> list, int i, int theLength)
    {
        var theTemp = list[i];
        for (int k = i * 2 + 1; k < theLength; k = k * 2 + 1 )
        {
            if (k+1 < theLength && list[k] < list[k+1])
            {
                k++;
            }

            if (list[k] > theTemp)
            {
                list[i] = list[k];
                i = k;
            }
        }

        list[i] = theTemp;
    }
    
    private static void SmallTopHeap(List<int> list, int i, int theLength)
    {
        var theTemp = list[i];
        for (int k = i * 2 + 1; k < theLength; k = k * 2 + 1 )
        {
            if (k+1 < theLength && list[k] > list[k+1])
            {
                k++;
            }

            if (list[k] < theTemp)
            {
                list[i] = list[k];
                i = k;
            }
        }

        list[i] = theTemp;
    }
    
    //堆排序
    public static void HeapSort(List<int> list, bool smallToBig)
    {
        var theSize = list.Count;
        for (int i = theSize/2 - 1; i >= 0 ; i--)
        {
            if (smallToBig)
            {
                BigTopHeap(list, i, theSize);
            }
            else
            {
                SmallTopHeap(list, i, theSize);
            }
        }

        for (int i = theSize - 1; i > 0; i--)
        {
            SwapList(list, 0, i);
            if (smallToBig)
            {
                BigTopHeap(list, 0, i);
            }
            else
            {
                SmallTopHeap(list, 0,  i);
            }
        }
    }

    //左右指针法
    private static int QuickSort1(List<int> list, int left, int right)
    {
        var theLeft = left;
        var theRight = right;
        var theTemp = list[theLeft];
        while (theLeft < theRight)
        {
            while (list[theRight] >= theTemp && theLeft < theRight)
            {
                theRight--;
            }

            while (list[theLeft] <= theTemp && theLeft < theRight)
            {
                theLeft++;
            }
                
            if (theLeft < theRight)
            {
                SwapList(list, theLeft, theRight);
            }
               
        }

        if (left != theLeft)
        {
            SwapList(list, theLeft, left);
        }

        return theLeft;
    }
    
    //挖坑填埋法
    private static int QuickSort2(List<int> list, int left, int right)
    {
        var theLeft = left;
        var theRight = right;

        int thePivot = theLeft;
        var theKey = list[thePivot];
        while (theLeft < theRight)
        {
            while (list[theRight] >= theKey && theLeft < theRight)
            {
                theRight--;
            }

            if (thePivot < theRight)
            {
                list[thePivot] = list[theRight];
                thePivot = theRight;
            }
            
            while (list[theLeft] <= theKey && theLeft < theRight)
            {
                theLeft++;
            }
                
            if (thePivot > theLeft)
            {
                list[thePivot] = list[theLeft];
                thePivot = theLeft;
            }
               
        }

        list[thePivot] = theKey;
        thePivot = theLeft;

        return thePivot;
    }
    
    public static void Quick_Sort(List<int> list)
    {
        Queue<KeyValuePair<int, int>> theQueue = new Queue<KeyValuePair<int, int>>();
        theQueue.Enqueue(new KeyValuePair<int, int>(0, list.Count - 1));
        while (theQueue.TryDequeue(out var thePair))
        {
            var theLeft = thePair.Key;
            var theRight = thePair.Value;
            //var theTemp = QuickSort1(list, theLeft, theRight);
            var theTemp = QuickSort2(list, theLeft, theRight);
            if (theLeft < theTemp - 1)
            {//子表长度大于1
                theQueue.Enqueue(new KeyValuePair<int, int>(theLeft, theTemp - 1));
            }

            if (theRight > theTemp + 1)
            {//子表长度大于1
                theQueue.Enqueue(new KeyValuePair<int, int>(theTemp + 1, theRight));
            }
        }
    }
    public static void Insert_Sort(List<int> list)
    {
        int count = list.Count;
        for (int i = 1; i < count; i++)
        {
            var tmp = list[i];
            var j = i - 1;
            while (j >= 0)
            {
                if (list[j] > tmp)
                {
                    list[j + 1] = list[j];
                    list[j] = tmp;
                }
                else
                {
                    break;
                }
            }
        }
    }
    
    //点集排序
    //若点a大于点b,即点a在点b顺时针方向,返回true,否则返回false
    private static bool PointCompare(ref Vector2 a, ref Vector2 b, ref Vector2 center)
    {
        
        if (Math.Abs(a.x - b.x) < 0.0000001f)
            return a.y > b.y;
        //向量OA和向量OB的叉积
        if (a.x > b.x)
        {
            var det = (a.x - center.x) * (b.y - center.y) - (b.x - center.x) * (a.y - center.y);
            if (det <= 0)
            { 
                return true;
            }
        }
       
        return false;
    }
    // 顺时针方向排序
    private static void ClockwiseSortPoints(List<Vector2> vPoints)
    {
        //计算重心
        Vector2 center;
        int countSize = vPoints.Count;
        float x = 0, y = 0;
        for (int i = 0; i < countSize; i++)
        {
            x += vPoints[i].x;
            y += vPoints[i].y;
        }
        center.x = x / countSize;
        center.y = y / countSize;
     
        //冒泡排序
        for (int i = 0; i < countSize - 1; i++)
        {
            for (int j = 0; j < countSize - i - 1; j++)
            {
                var theP1 = vPoints[j];
                var theP2 = vPoints[j + 1];
                if (PointCompare(ref theP1, ref theP2, ref center))
                {
                    var tmp = theP1;
                    vPoints[j] = theP2;
                    vPoints[j + 1] = tmp;
                }
            }
        }
    }
     
    //判断点是否在多边形内部(射线法检测)
    private static bool IsPointInPolygon(Polygon _poly, Vector2 pt)
    {
        var poly = _poly.GetPoints();
        int count = poly.Count;
        {//宏观判定
            Vector2 theMin = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 theMax = new Vector2(float.MinValue, float.MinValue);
            for (int k = 0; k < count; k++)
            {
                var thePoint = poly[k];
				
                if (theMin.x > thePoint.x)
                {
                    theMin.x = thePoint.x;
                }
                if (theMin.y > thePoint.y)
                {
                    theMin.y = thePoint.y;
                }
                if (theMax.x < thePoint.x)
                {
                    theMax.x = thePoint.x;
                }
                if (theMax.y < thePoint.y)
                {
                    theMax.y = thePoint.y;
                }
            }
            var bTemp = (pt.x >= theMin.x && pt.x <= theMax.x) &&
                        (pt.y >= theMin.y && pt.y <= theMax.y);
            if (!bTemp)
            {
                return false;
            }
        }

        int i, j;
        bool c = false;
        for (i = 0, j = count - 1; i < count; j = i++)
        {
            if ((((poly[i].y <= pt.y) && (pt.y < poly[j].y)) ||
                ((poly[j].y <= pt.y) && (pt.y < poly[i].y))) 
                && (pt.x < (poly[j].x - poly[i].x) * (pt.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x))
            {
                c = !c;
            }
        }
     
        return c;
    }
     
     ///线段相交判断//
    //排斥实验
    private static bool IsRectCross(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2)
     {
         bool ret = Mathf.Min(p1.x, p2.x) <= Mathf.Max(q1.x, q2.x) &&
                    Mathf.Min(q1.x, q2.x) <= Mathf.Max(p1.x, p2.x) &&
                    Mathf.Min(p1.y, p2.y) <= Mathf.Max(q1.y, q2.y) &&
                    Mathf.Min(q1.y, q2.y) <= Mathf.Max(p1.y, p2.y);
     
        return ret;
    }
     
          /**
      * 两线段是否存在点在对方线段上
      *
      * @param lineSegment1 线段1
      * @param lineSegment2 线段2
      * @return bool
      */
     private static bool IsPointOnline(LineSegment lineSegment1, LineSegment lineSegment2,
               ref Vector2 crossPoint) 
          {
              if (IsCollinearIntersection(lineSegment1.GetStartPoint(), lineSegment2))
              {
                  crossPoint = lineSegment1.GetStartPoint();
                  return true;
              }
              if (IsCollinearIntersection(lineSegment1.GetEndPoint(), lineSegment2))
              {
                  crossPoint = lineSegment1.GetEndPoint();
                  return true;
              }
              if (IsCollinearIntersection(lineSegment2.GetStartPoint(), lineSegment1))
              {
                  crossPoint = lineSegment2.GetStartPoint();
                  return true;
              }
              if (IsCollinearIntersection(lineSegment2.GetEndPoint(), lineSegment1))
              {
                  crossPoint = lineSegment2.GetEndPoint();
                  return true;
              }

              return false;
          }
    
    /***
      // 判断两线是否平行(通过斜率判定)
      **/
      private static bool DetectParallel(LineSegment lineSegment1, LineSegment lineSegment2)
      {
          return (lineSegment1.GetEndPoint().y - lineSegment1.GetStartPoint().y) 
              * (lineSegment2.GetEndPoint().x - lineSegment2.GetStartPoint().x) 
              - (lineSegment2.GetEndPoint().y - lineSegment2.GetStartPoint().y) 
              * (lineSegment1.GetEndPoint().x - lineSegment1.GetStartPoint().x) == 0;
      }
  
    /**
      * 向量叉乘
      *
      * @param point1Start 向量1起点
      * @param point1End   向量1尾点
      * @param point2Start 向量2起点
      * @param point2End   向量2尾点
      * @return 向量叉乘结果
      */
     private static float CrossProduct(Vector2 point1Start, Vector2 point1End, Vector2 point2Start, Vector2 point2End) {
         // 向量a
         var aVectorX = point1End.x - point1Start.x;
         var aVectorY = point1End.y - point1Start.y;
         // 向量b
         var bVectorX = point2End.x - point2Start.x;
         var bVectorY = point2End.y - point2Start.y;
         // 向量a叉乘向量b
         return aVectorX * bVectorY - bVectorX * aVectorY;
     }
     /**
      [
        x = x1 + k(x2-x1);
        y = y1 + k(y2-y1);
      ]=>
      k = (x-x1)/(x2-x1) = (y-y1)/(y2-y1)
      => (x-x1) * (y2-y1) = (y-y1) * (x2-x1)
      * 点是否在线段上
      *
      * @param point            点
      * @param lineSegmentStart 线段起始点
      * @param lineSegmentEnd   线段尾点
      * @return bool
      */
     public static bool IsCollinearIntersection(Vector2 point, Vector2 lineSegmentStart, Vector2 lineSegmentEnd)
     {
         var theTemp = Mathf.Abs((point.x - lineSegmentStart.x) * (lineSegmentEnd.y - lineSegmentStart.y)
                                 - (point.y - lineSegmentStart.y) * (lineSegmentEnd.x - lineSegmentStart.x));
         if (theTemp <= Single.Epsilon)
         {//在一条线上
             var theK = (point.x - lineSegmentStart.x) / (lineSegmentEnd.x - lineSegmentStart.x);
             return theK is >= 0 and <= 1;//在线段上
         }
         
         // 排除在延长线上的情况
         // if (point.x >= Mathf.Min(lineSegmentStart.x, lineSegmentEnd.x)
         //         && point.x <= Mathf.Max(lineSegmentStart.x, lineSegmentEnd.x)
         //         && point.y >= Mathf.Min(lineSegmentStart.y, lineSegmentEnd.y)
         //         && point.y <= Mathf.Max(lineSegmentStart.y, lineSegmentEnd.y)) {
         //     // 任意两点之间形成的向量叉乘等于0，表示在线段上或延长线上（三点共线）
         //     return CrossProduct(point, lineSegmentStart, point, lineSegmentEnd) == 0;
         // }
         return false;
     }
     
          /**
      * 点是否在线段上
      *
      * @param point       点
      * @param lineSegment 线段
      * @return bool
      */
     private static bool IsCollinearIntersection(Vector2 point, LineSegment lineSegment) {
         return IsCollinearIntersection(point, lineSegment.GetStartPoint(), lineSegment.GetEndPoint());
     }
     
    //跨立判断
    public static bool IsLineSegmentCross(Vector2 aPoint, Vector2 bPoint, Vector2 cPoint, Vector2 dPoint, 
        ref Vector2 crossPoint)
    {
        var lineSegment1 = new LineSegment(aPoint, bPoint);
        var lineSegment2 = new LineSegment(cPoint, dPoint);
        // 如果存在任意一点在对方线段上，则相交
        if (DetectParallel(lineSegment1, lineSegment2))
        {
            if (IsPointOnline(lineSegment1, lineSegment2, ref crossPoint)) {
                return true;
            }

            return false;
        }
        
         // AB向量叉乘AC向量
         var bc = CrossProduct(aPoint, bPoint, aPoint, cPoint);
         // AB向量叉乘AD向量
         var bd = CrossProduct(aPoint, bPoint, aPoint, dPoint);
         // CD向量叉乘CA向量
         var da = CrossProduct(cPoint, dPoint, cPoint, aPoint);
         // CD向量叉乘CB向量
         var db = CrossProduct(cPoint, dPoint, cPoint, bPoint);
         if (bc * bd < 0 && da * db < 0)
         {//叉积算交点(bc / bd 为交点分开的两个三角形面积比例)
             var theK = Mathf.Abs(bc / bd);
             theK /= (theK + 1);
             crossPoint.x = cPoint.x + theK * (dPoint.x - cPoint.x);
             crossPoint.y = cPoint.y + theK * (dPoint.y - cPoint.y);
             return true;
         }

         return false;
    }
     
    public static bool GetCrossPoint(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2, ref Vector2 crossPoint)
    {
        if (IsRectCross(p1, p2, q1, q2))
        {
            if (IsLineSegmentCross(p1, p2, q1, q2, ref crossPoint))
            {
                Debug.Log($"crossPoint is {crossPoint:R}");
                //求交点
                /*
                 * theK2 = V(1->3) X V(1->2) / V(1->2) X V(3->4)
                 */
                float theK2 = 1 / ((p2.x - p1.x) * (q2.y - q1.y) - (q2.x - q1.x) * (p2.y - p1.y));
                theK2 *= (q1.x - p1.x) * (p2.y - p1.y) - (p2.x - p1.x) * (q1.y - p1.y);
                crossPoint.x = q1.x + theK2 * (q2.x - q1.x);
                crossPoint.y = q1.y + theK2 * (q2.y - q1.y);
                Debug.Log($"--crossPoint is {crossPoint:R}");
                return true;
            }
        }
        return false;
    }

    //多边形相交后的新多边形集
    public static bool PolygonCross(Polygon poly1, Polygon poly2, ref List<Vector2> newPoly)
    {
        if (poly1.PointListIsInvalid() || poly2.PointListIsInvalid())
        {
            return false;
        }

        bool bCross = false;
        Vector2 crossPoint;
        //计算多边形交点
        int count1 = poly1.GetPoints().Count;
        int count2 = poly2.GetPoints().Count;
        for (int i = 0; i < count1; i++)
        {
            int poly1NextIdx = (i + 1) % count1;
            for (int j = 0; j < count2; j++)
            {
                crossPoint = Vector2.zero;
                int poly2NextIdx = (j + 1) % count2;
                if (GetCrossPoint(poly1.GetPoints()[i], poly1.GetPoints()[poly1NextIdx],
                    poly2.GetPoints()[j], poly2.GetPoints()[poly2NextIdx],
                    ref crossPoint))
                {
                    newPoly.Add(crossPoint);
                }
            }
        }

        bCross = newPoly.Count > 0;
        
        //计算多边形内部点
        for (int i = 0; i < count1; i++)
        {
            if ( IsPointInPolygon(poly2, poly1.GetPoints()[i]) )
            {//多边形内部的点不在新多边形里
                bCross = true;
            }
            else
            {
                newPoly.Add(poly1.GetPoints()[i]);
            }
        }
        for (int i = 0; i < count2; i++)
        {
            if ( IsPointInPolygon(poly1, poly2.GetPoints()[i]) )
            {
                bCross = true;
            }
            else
            {
                newPoly.Add(poly1.GetPoints()[i]);
            }
        }

        if (bCross)
        {
            //点集排序
            ClockwiseSortPoints(newPoly);
            return true;
        }
        return false;
    }
    
     //多边形交集
    public static bool PolygonClip(Polygon poly1, Polygon poly2, ref List<Vector2> interPoly)
    {
        if (poly1.PointListIsInvalid() || poly2.PointListIsInvalid())
        {
            return false;
        }
     
        Vector2 crossPoint;
        //计算多边形交点
        int count1 = poly1.GetPoints().Count;
        int count2 = poly2.GetPoints().Count;
        for (int i = 0; i < count1; i++)
        {
            int poly1NextIdx = (i + 1) % count1;
            for (int j = 0; j < count2; j++)
            {
                crossPoint = Vector2.zero;
                int poly2NextIdx = (j + 1) % count2;
                if (GetCrossPoint(poly1.GetPoints()[i], poly1.GetPoints()[poly1NextIdx],
                    poly2.GetPoints()[j], poly2.GetPoints()[poly2NextIdx],
                    ref crossPoint))
                {
                    interPoly.Add(crossPoint);
                }
            }
        }
     
        //计算多边形内部点
        for (int i = 0; i < count1; i++)
        {
            if ( IsPointInPolygon(poly2, poly1.GetPoints()[i]) )
            {
                interPoly.Add(poly1.GetPoints()[i]);
            }
        }
        for (int i = 0; i < count2; i++)
        {
            if ( IsPointInPolygon(poly1, poly2.GetPoints()[i]) )
            {
                interPoly.Add(poly2.GetPoints()[i]);
            }
        }
     
        if (interPoly.Count <= 0)
            return false;
     
        //点集排序
        ClockwiseSortPoints(interPoly);
     
        return true;
    }
    
    //计算摄像机的FrustumPlanes
    private static void HandleCameraFrustumPlanes()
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
}

    
public class LineSegment {
    private Vector2 startPoint;
    private Vector2 endPoint;

    public LineSegment(Vector2 start, Vector2 end)
    {
        startPoint = start;
        endPoint = end;
    }

    public Vector2 GetStartPoint()
    {
        return startPoint;
        
    }

    public Vector2 GetEndPoint()
    {
        return endPoint;
    }
}
    
public class Polygon {
    private List<Vector2> points;

    public Polygon(List<Vector2> _points)
    {
        points = _points;
    }
    public bool PointListIsInvalid()
    {
        return points == null || points.Count < 3;
    }
    
    public List<Vector2> GetPoints()
    {
        return points;
    }
}