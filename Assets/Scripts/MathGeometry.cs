using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Mathematics;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace EasyGPUInstancingMath
{
	public static class MathGeometry
	{
		internal static Quaternion MultiplyQuaternion(this Quaternion quaternion, Quaternion tq)
		{
			Quaternion theR = Quaternion.identity;

			theR.w = quaternion.w * tq.w - quaternion.x * tq.x - quaternion.y * tq.y - quaternion.z * tq.z;
			theR.x = quaternion.w * tq.x + quaternion.x * tq.w + quaternion.y * tq.z - quaternion.z * tq.y;
			theR.y = quaternion.w * tq.y + quaternion.y * tq.w + quaternion.z * tq.x - quaternion.x * tq.z;
			theR.z = quaternion.w * tq.z + quaternion.z * tq.w + quaternion.x * tq.y - quaternion.y * tq.x;
				
			return theR;
		}
		
		internal static Vector3 MultiplyPoint(this Quaternion quaternion, Vector3 tp)
		{
			Vector3 theR = Vector3.zero;

			Quaternion qTemp = Quaternion.identity;
			qTemp.x = tp.x;
			qTemp.y = tp.y;
			qTemp.z = tp.z;
			qTemp.w = 0;

			qTemp = quaternion.MultiplyQuaternion(qTemp);
			qTemp = qTemp.MultiplyQuaternion(Quaternion.Inverse(quaternion));

			theR.x = qTemp.x;
			theR.y = qTemp.y;
			theR.z = qTemp.z;

			return theR;
		}
		
		//圆和矩形是否有重叠
		internal static bool CheckOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2)
		{ 
			double dist = 0;
			if (xCenter < x1 || xCenter > x2) {
				dist += Math.Min(Math.Pow(x1 - xCenter, 2), math.pow(x2 - xCenter, 2));
			}
			if (yCenter < y1 || yCenter > y2) {
				dist += Math.Min(Math.Pow(y1 - yCenter, 2), Math.Pow(y2 - yCenter, 2));
			}
			return dist <= radius * radius;
		}
		
		internal static Vector3 MultiplyPointEx(this Quaternion quaternion, Vector3 vec)
		{
			Vector3 uv, uuv;
			Vector3 qvec = new Vector3(quaternion.x, quaternion.y, quaternion.z);
			uv = Vector3.Cross(qvec, vec);
			uuv = Vector3.Cross(qvec, uv);

			uv *= (2.0f * quaternion.w);
			uuv *= 2.0f;

			return vec + uv + uuv;
		}
		
		internal static Quaternion QPow(this Quaternion quaternion, float t)
		{
			float fRadian = Mathf.Acos(quaternion.w);
			if (quaternion.w < 0.99999)
			{
				float fNewRadian = fRadian * t;
				// var angle = Mathf.Rad2Deg * fNewRadian * 2;
				// angle = angle %360;
				// if(math.abs(angle - 0) < 0.000001f )
				// {
				// 	quaternion.w = 1;
				// 	return quaternion;
				// }
				
				quaternion.w = Mathf.Cos(fNewRadian);
				float fMulti = Mathf.Sin(fNewRadian) / Mathf.Sin(fRadian);
				quaternion.x *= fMulti;
				quaternion.y *= fMulti;
				quaternion.z *= fMulti;
			}
			else
			{
				Debug.LogError("除零错误");
			}
			
			
			return quaternion;
		}
		
		internal static void toAxisAngle(this Quaternion quaternion, out float angle, out Vector3 axis)
		{
			angle = 0.0f;
			axis = Vector3.zero;

			var temQ = Quaternion.identity;
			temQ.x = quaternion.x;
			temQ.y = quaternion.y;
			temQ.z = quaternion.z;
			temQ.w = quaternion.w;
			temQ.Normalize();
			
			var radian = Mathf.Acos(temQ.w);
			angle = Mathf.Rad2Deg * radian;
			angle *= 2;

			var s = Mathf.Sqrt(1 - temQ.w * temQ.w);
			axis.x = temQ.x/s;
			axis.y = temQ.y/s;
			axis.z = temQ.z/s;
		}

		internal static Vector3 WorldToViewportPoint(Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix, Vector3 wolrdPos)
		{
			Vector4 pos = new Vector4(wolrdPos.x, wolrdPos.y, wolrdPos.z, 1);
			var matrixVp = projectionMatrix * viewMatrix;
			var clipPos = matrixVp * pos;
			
			float x = 0.5f + 0.5f * clipPos.x / clipPos.w;
			float y = 0.5f + 0.5f * clipPos.y / clipPos.w;
 
			Vector3 screenPos = new Vector3(x, y, clipPos.w);
			return screenPos;
		}
		
		internal static Quaternion QSlerp(Quaternion qBegin, Quaternion qEnd, float lerp)
		{
			Quaternion theRes = new Quaternion(qBegin.x, qBegin.y, qBegin.z, qBegin.w);
			if (lerp == 0.0f)
			{
				return theRes;
			}
			else if (Math.Abs(lerp - 1.0f) < float.Epsilon)
			{
				theRes.x = qEnd.x;
				theRes.y = qEnd.y;
				theRes.z = qEnd.z;
				theRes.w = qEnd.w;
			}
			
			if (qBegin == qEnd)
			{
				return theRes;
			}
			
			float cosAlpha = qBegin.x * qEnd.x + qBegin.y * qEnd.y + qBegin.z * qEnd.z + qBegin.w * qEnd.w;
			if (Mathf.Abs(cosAlpha) >= 1.0f)
			{
				return theRes;
			}

			var sinAlpha = Math.Sqrt(1.0f - cosAlpha * cosAlpha);
			if (sinAlpha <= 0.000001f)
			{
				return theRes;
			}
			
			if (cosAlpha < 0.0f)
			{
				theRes.x = -theRes.x;
				theRes.y = -theRes.y;
				theRes.z = -theRes.z;
				theRes.w = -theRes.w;
				cosAlpha = -cosAlpha;
			}
			
			float fAlpha = Mathf.Acos(cosAlpha);
			Debug.Log(string.Format("qBegin_qEnd--Angle is {0:R}", Mathf.Rad2Deg*fAlpha));
			float fInverseSinAlpha = 1.0f / (float)sinAlpha;
			float k0 = Mathf.Sin((1 - lerp) * fAlpha) * fInverseSinAlpha;
			float k1 = Mathf.Sin(lerp * fAlpha) * fInverseSinAlpha;
			
			theRes.x = k0 * theRes.x + k1 * qEnd.x;
			theRes.y = k0 * theRes.y + k1 * qEnd.y;
			theRes.z = k0 * theRes.z + k1 * qEnd.z;
			theRes.w = k0 * theRes.w + k1 * qEnd.w;

			return theRes;
		}

		/// <summary>
		/// pointA 减 pointB
		/// </summary>
		/// <param name="pointA"></param>
		/// <param name="pointB"></param>
		/// <returns></returns>
		internal static Vector2 PointReduce(this Vector2 pointA, Vector2 pointB)
		{
			Vector2 p = new Vector2 {x = pointA.x - pointB.x, y = pointA.y - pointB.y};
			return p;
		}

		/// <summary>
		/// 向量的叉乘(两个线段构成的四边形的面积, 面积为0表示平行)
		/// </summary>
		/// <param name="vecA"></param>
		/// <param name="vecB"></param>
		/// <returns></returns>
		internal static double VecMultiply(this Vector2 vecA, Vector2 vecB)
		{//第三轴向(K)的差集为0表示两个向量重合
			return vecA.x * vecB.y - vecB.x * vecA.y;
		}
		
		/// <summary>
		/// 向量的点乘
		/// </summary>
		/// <param name="vecA"></param>
		/// <param name="vecB"></param>
		/// <returns></returns>
		internal static double VecDot(this Vector2 vecA, Vector2 vecB)
		{//第三轴向(K)的差集为0表示两个向量重合
			return vecA.x * vecB.y + vecB.x * vecA.y;
		}
		
		/// <summary>
		/// 检测指定点是否在一个线段上
		/// </summary>
		/// <param name="sgPoint1"></param>
		/// <param name="sgPoint2"></param>
		/// <param name="targetPoint"></param>
		/// <returns></returns>
		internal static bool CheckSegmentContainPoint(Vector2 sgPoint1, Vector2 sgPoint2, Vector2 targetPoint)
		{
			if (targetPoint == sgPoint1 || targetPoint == sgPoint2)
			{
				return true;
			}
			
			bool bRes = false;
			if (Math.Abs((targetPoint.PointReduce(sgPoint1)).VecMultiply(targetPoint.PointReduce(sgPoint2))) < float.Epsilon)
			{
				bool bNotIn = targetPoint.x < Math.Min(sgPoint1.x, sgPoint2.x) ||
				              targetPoint.x > Math.Max(sgPoint1.x, sgPoint2.x);
				if ( !bNotIn )
				{
					bNotIn = targetPoint.y < Math.Min(sgPoint1.y, sgPoint2.y) ||
					         targetPoint.y > Math.Max(sgPoint1.y, sgPoint2.y);
					if ( !bNotIn )
					{
						bRes = true;
					}
				}
			}

			return bRes;
		}
		
		/// <summary>
		/// 检测指定点是否在一个多边形面上
		/// </summary>
		/// <param name="polygonPoints"></param>
		/// <param name="targetPoint"></param>
		/// <returns></returns>
		internal static bool CheckPolygonContainPoint(List<Vector2> polygonPoints, Vector2 targetPoint)
		{
			bool bRes = false;
			Vector2 theMin = new Vector2(float.MaxValue, float.MaxValue);
			Vector2 theMax = new Vector2(float.MinValue, float.MinValue);
			var theSize = polygonPoints.Count;
			
			for (int i = 0; i < theSize; i++)
			{
				var thePoint = polygonPoints[i];
				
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

			var bInRectangle = (targetPoint.x >= theMin.x && targetPoint.x <= theMax.x) &&
			                   (targetPoint.y >= theMin.y && targetPoint.y <= theMax.y);
			
			if (!bInRectangle)
			{
				return bRes;
			}
			
			for (int i = 1; i <= theSize; i++)
			{

				var thePointA = polygonPoints[i % theSize];
				var thePointB = polygonPoints[i - 1];
				
				if (CheckSegmentContainPoint(thePointA, thePointB, targetPoint))
				{
					return true;
				}
				
				if (Math.Abs(thePointA.x - thePointB.x) < float.Epsilon)
				{
					continue;
				}

				bool bAbove = false;
				if (Math.Abs(thePointA.y - thePointB.y) < float.Epsilon)
				{
					bAbove = thePointA.y > targetPoint.y;
				}
				else
				{
					double slope = (thePointA.y - thePointB.y) /
					               (thePointA.x - thePointB.x);
					bAbove = targetPoint.y < (slope * (targetPoint.x - thePointB.x) + thePointB.y);
				}

				if (bAbove && targetPoint.x >= thePointA.x != targetPoint.x >= thePointB.x )
				{
					bRes = !bRes;
				}
			}
			return bRes;
		}

		internal static float HandleGngle(Vector3 v1, Vector3 v2)
		{			
			float dx = v1.y * v2.z - v1.z * v2.y;
			float dy = v1.z * v2.x - v1.x * v2.z;
			float dz = v1.x * v2.y - v1.y * v2.x;
			//1. 叉乘结果为组成的平行四边形面积S，Y = S/|v2|;
			//2. v1.V2 = |v1||v2|cosA=> X = V1.CosA = (v1.v2)/|v2|;
			// tan(A) = Y/X = S/(v1.v2)=>A
			
			return math.atan2(math.sqrt(dx * dx + dy * dy + dz * dz) + float.Epsilon, Vector3.Dot(v1, v2));
		}


		/// <summary>
		/// 检测列表里的点是否同面
		/// </summary>
		/// <param name="polygonPoints">3D空间中的点列表(个数小于3返回false)</param>
		/// <param name="panelNormal">返回面的法向量</param>
		/// <returns></returns>
		internal static bool CheckPointsInSamePanel(List<Vector3> polygonPoints, ref Vector3 panelNormal)
		{
			if (polygonPoints.Count < 3)
			{
				return false;
			}
			bool bRes = true;
			Vector3 vec1 = polygonPoints[1] - polygonPoints[0];
			Vector3 vec2 = polygonPoints[2] - polygonPoints[0];
			panelNormal = Vector3.Cross(vec1, vec2);
			panelNormal.Normalize();
			if (polygonPoints.Count > 3)
			{
				for (int i = 3; i < polygonPoints.Count; i++)
				{
					vec1 = polygonPoints[i] - polygonPoints[0];
					if (Vector3.Dot(panelNormal, vec1) != 0)
					{
						bRes = false;
						break;
					}
				}
			}
			
			return bRes;
		}

		private static float AlmostZero = 0.0000001f;
		internal static bool CheckPointInsidePolygon(List<Vector2> polygonPoints, Vector2 targetPoint)
		{
			bool flag = false;
			int size = polygonPoints.Count;
			for (int i = 0, j = size - 1; i < size; j = i, i++)
			{
				var x1 = polygonPoints[i].x;
				var y1 = polygonPoints[i].y;
				var x2 = polygonPoints[j].x;
				var y2 = polygonPoints[j].y;

				// 点与多边形顶点重合
				if ((Math.Abs(x1 - targetPoint.x) < AlmostZero && Math.Abs(y1 - targetPoint.y) < AlmostZero) 
				    || (Math.Abs(x2 - targetPoint.x) < AlmostZero && Math.Abs(y2 - targetPoint.y) < AlmostZero))
				{
					//return 'on'; // 点在轮廓上
					return true;
				}

				// 判断线段两端点是否在射线两侧
				if ((y1 < targetPoint.y && y2 >= targetPoint.y) || (y1 >= targetPoint.y && y2 < targetPoint.y)) // 只有一边取等号，当射线经过多边形顶点时，只计一次
				{
					// 线段上与射线 Y 坐标相同的点的 X 坐标
					var crossX = (targetPoint.y - y1) * (x2 - x1) / (y2 - y1) + x1;  // y=kx+b变换成x=(y-b)/k 其中k=(y2-y1)/(x2-x1)
					// 点在多边形的边上
					if (Math.Abs(crossX - targetPoint.x) < AlmostZero)
					{
						//return 'on'; // 点在轮廓上
						return true;
					}

					// 右射线穿过多边形的边界，每穿过一次flag的值变换一次
					if (crossX > targetPoint.x)
					{
						flag = !flag;  // 穿过奇数次为true，偶数次为false
					}
				}
			}

			return flag;
		}
		
		/// <summary>
		/// 获取 线与面的焦点
		/// </summary>
		/// <param name="panelNormal"></param>
		/// <param name="panelPoint"></param>
		/// <param name="lineStartPoint"></param>
		/// <param name="lineVector"></param>
		/// <returns></returns>
		internal static bool GetIntersectionPointInPanel(Vector3 panelNormal, Vector3 panelPoint, Vector3 lineStartPoint, Vector3 lineVector, ref Vector3 intersectionPoint)
		{
			if (Vector3.Dot(lineVector, panelNormal) > 0)
			{
				return false;
			}
			

			Vector3 vec1 = panelPoint - lineStartPoint;
			
			if (Vector3.Dot(vec1, panelNormal) == 0)
			{
				intersectionPoint = lineStartPoint;
				return true;
			}
			// 假设相较于p点
			// 这里我们就能推倒出已知的公式1：(p - panelPoint) dot panelNormal = 0;
			// 而由于交点p是属于直线上的一点，所以我们能推倒出公式2:P=lineStartPoint+d*lineVector;
			// 然后我们把公式2导入到公式1得到：
			// 	(lineStartPoint+d*lineVector-panelPoint) dot panelNormal=0
			// 	(lineStartPoint-panelPoint) dot panelNormal+d*lineVector dot panelNormal=0(点乘满足分配率)
			// 	(panelPoint-lineStartPoint) dot panelNormal=d*lineVector dot panelNormal
			// 	d=(panelPoint-lineStartPoint) dot panelNormal/lineVector dot panelNormal(点乘满足结合律)

			Vector3 tempLineVector = lineVector.normalized;
			
			float d = Vector3.Dot(vec1, panelNormal) / Vector3.Dot(tempLineVector, panelNormal);
			intersectionPoint = lineStartPoint + d * tempLineVector;
			return true;
		}
		
		/// <summary>
		/// 检测点是否在指定的面上
		/// </summary>
		/// <param name="panelNormal"></param>
		/// <param name="panelPoint"></param>
		/// <param name="targetPoint"></param>
		/// <returns></returns>
		internal static bool CheckPointInPanel(Vector3 panelNormal, Vector3 panelPoint, Vector3 targetPoint)
		{
			bool bRes = false;

			var theVec = targetPoint - panelPoint;
			if (Vector3.Dot(theVec, panelNormal) == 0)
			{
				bRes = true;
			}
			return bRes;
		}
		
		/// <summary>
		/// 检测指定点是否在一个多边形面内(3D空间)
		/// </summary>
		/// <param name="polygonPoints">3D空间中的多边形面对应的各个顶点(个数小于3返回false)</param>
		/// <param name="targetPoint"></param>
		/// <returns></returns>
		internal static bool CheckPolygonContainPoint_3d(List<Vector3> polygonPoints, Vector3 targetPoint)
		{
			Vector3 panelNormal = Vector3.one;
			if (!CheckPointsInSamePanel(polygonPoints, ref panelNormal))
			{
				return false;
			}

			if (!CheckPointInPanel(panelNormal, polygonPoints[0], targetPoint))
			{
				return false;
			}

			Vector2 tempTargetPoint;
			if (panelNormal[0] != 0)
			{
				tempTargetPoint = new Vector2(targetPoint.y, targetPoint.z);
			}
			else if (panelNormal[1] != 0)
			{
				tempTargetPoint = new Vector2(targetPoint.x, targetPoint.z);
			}
			else 
			{
				tempTargetPoint = new Vector2(targetPoint.x, targetPoint.y);
			}
			//投影三维目标点到二维面上

			List<Vector2> tempPolygonPoints = new List<Vector2>();
			for (int i = 0; i < polygonPoints.Count; i++)
			{//投影三维点到二维面上
				var theP = polygonPoints[i];
				if (panelNormal[0] != 0)
				{
					tempPolygonPoints.Add(new Vector2(theP.y, theP.z));
				}
				else if (panelNormal[1] != 0)
				{
					tempPolygonPoints.Add(new Vector2(theP.x, theP.z));
				}
				else
				{
					tempPolygonPoints.Add(new Vector2(theP.x, theP.y));
				}
			}
			
			bool bRes = CheckPolygonContainPoint(tempPolygonPoints, tempTargetPoint);

			return bRes;
		}


		/// <summary>
		/// (面积法)计算三角形内指定点的插值
		/// </summary>
		/// <param name="polygonPoints"></param>
		/// <param name="targetPoint"></param>
		/// <param name="t0"></param>
		/// <param name="t1"></param>
		/// <param name="t2"></param>
		/// <returns>返回true表示成功，返回false表示不在三角形内</returns>
		internal static bool RayTriangleIntersect(List<Vector2> polygonPoints, Vector2 targetPoint, ref float t0, ref float t1, ref float t2)
		{
			if (polygonPoints.Count != 3)
			{
				return false;
			}
			
			Vector2 v01 = polygonPoints[1] - polygonPoints[0];
			Vector2 v02 = polygonPoints[2] - polygonPoints[0];
			Vector2 v12 = polygonPoints[2] - polygonPoints[1];
			Vector2 v0T = targetPoint - polygonPoints[0];
			Vector2 v1T = targetPoint - polygonPoints[1];
			var theAllArea = Math.Abs(v01.VecMultiply(v02));
			var theArea0 = Math.Abs(v1T.VecMultiply(v12));
			var theArea1 = Math.Abs(v0T.VecMultiply(v02));
			var theArea2 = Math.Abs(v0T.VecMultiply(v01));
			var theAreaSum = (theArea0 + theArea1 + theArea2);
		
			if (Math.Abs(theAllArea - theAreaSum) > float.Epsilon)
			{
				return false;
			}

			t1 = (float)(theArea1 / theAllArea);
			t2 = (float)(theArea2 / theAllArea);
			t0 = 1 - t1 - t2;
			
			return true;
		}

		/// <summary>
		/// (重心坐标法)计算三角形内指定点的插值
		/// </summary>
		/// <param name="polygonPoints"></param>
		/// <param name="targetPoint"></param>
		/// <param name="t0"></param>
		/// <param name="t1"></param>
		/// <param name="t2"></param>
		/// <returns>返回true表示成功，返回false表示不在三角形内</returns>
		internal static bool CenterTriangleIntersect(List<Vector2> polygonPoints, Vector2 targetPoint, ref float s0, ref float s1, ref float s2)
		{
			
			if (polygonPoints.Count != 3)
			{
				return false;
			}
			
			Vector2 v1 = polygonPoints[1] - polygonPoints[0];
			Vector2 v2 = polygonPoints[2] - polygonPoints[0];
			Vector2 vt = polygonPoints[0] - targetPoint;

			var Vx = new Vector3(v1.x, v2.x, vt.x);
			var Vy = new Vector3(v1.y, v2.y, vt.y);

			var tempV = Vector3.Cross(Vx,Vy);
			s1 = tempV.x/tempV.z;
			if (s1 < 0 || s1 > 1)
			{
				return false;
			}

			s2 = tempV.y/tempV.z;
			if (s2< 0 || s2 > 1)
			{
				return false;
			}
			s0 = 1-s1-s2;

			return true;
		}
		
		/// <summary>
		/// (重心坐标法)计算三角形内指定点的插值
		/// </summary>
		/// <param name="polygonPoints"></param>
		/// <param name="targetPoint"></param>
		/// <param name="t0"></param>
		/// <param name="t1"></param>
		/// <param name="t2"></param>
		/// <returns>返回true表示成功，返回false表示不在三角形内</returns>
		internal static bool rayTriangleIntersect_ad(List<Vector2> polygonPoints, Vector2 targetPoint, ref float t0, ref float t1, ref float t2)
		{
			
			if (polygonPoints.Count != 3)
			{
				return false;
			}
			
			Vector2 v1 = polygonPoints[2] - polygonPoints[0];
			Vector2 v2 = polygonPoints[1] - polygonPoints[0];
			Vector2 vt = targetPoint - polygonPoints[0];

			var dot11 = v1.VecDot(v1);
			var dot12 = v1.VecDot(v2);
			var dot1T = v1.VecDot(vt);
			var dot22 = v2.VecDot(v2);
			var dot2T = v2.VecDot(vt);

			var inverDeno = 1 / (dot11 * dot22 - dot12 * dot12);
			var u = (dot22 * dot1T - dot12 * dot2T) * inverDeno;
			if (u < 0 || u > 1)
			{
				return false;
			}
			
			var v = (dot11 * dot2T - dot12 * dot1T) * inverDeno;
			if (v < 0 || v > 1) // if v out of range, return directly
			{
				return false ;
			}

			if (u + v > 1.0)
			{
				return false;
			}
			
			t2 = (float) u;
			t1 = (float) v;
			t0 = 1 - t1 - t2;
			
			return true;
		}
		
    }

	public static class Sample
	{
		public static void HandleSample()
		{
			float fDegree = 60;
			float fAngle = 0.0f;
			Vector3 vAxis;
			
		    Quaternion Qx = Quaternion.Euler(0, 180, 0);
			Qx.toAxisAngle(out fAngle, out vAxis);
			var tempQx = Qx.QPow(2);
			tempQx.toAxisAngle(out fAngle, out vAxis);

			tempQx =  Qx.MultiplyQuaternion(Qx);

			var theQ = Quaternion.AngleAxis(60, Vector3.up) * Quaternion.AngleAxis(60, Vector3.right) * Quaternion.AngleAxis(60, Vector3.forward);
			theQ.toAxisAngle(out fAngle, out vAxis);
			Debug.Log(string.Format("fAngle:{0:R}, vAxis:{1}, theQ:{2}", fAngle, vAxis.ToString("R"), theQ.ToString("R")));
			
			var theP = Vector3.forward;
			var theResult = theQ.MultiplyPoint(theP);
			Debug.Log($"theResult1:{theResult.ToString("R")}");
			theResult = theQ*theP;
			Debug.Log($"theResult2:{theResult.ToString("R")}");
			theResult = theQ.MultiplyPointEx(theP);
			Debug.Log($"theResult3:{theResult.ToString("R")}");
			
			// Quaternion Qx = Quaternion.Euler(0, 60, 0);
			// Matrix4x4 theMatrix = Matrix4x4.Rotate(Qx);
			// Debug.Log(string.Format("theMatrix:\n{0}", theMatrix.ToString("R")));
			// Qx.ToAngleAxis(out fAngle, out vAxis);
			// Debug.Log(string.Format("fAngle:{0:R}, vAxis:{1}, Qx:{2}", fAngle, vAxis.ToString("R"), Qx.ToString("R")));
			//
			// Quaternion QxLerp1 = Quaternion.Euler(0, -60, 0);
			// Quaternion QxLerp2 = Quaternion.Euler(0, 200, 0);
			//
			// var lerpQx1 = Quaternion.Slerp(QxLerp1, QxLerp2, 0.6f);
			// Matrix4x4 theMatrix1 = Matrix4x4.Rotate(lerpQx1);
			// Debug.Log(string.Format("theMatrix1:\n{0}", theMatrix1.ToString("R")));
			// var lerpQx2 = MathGeometry.QSlerp(QxLerp1, QxLerp2, 0.6f);
			// Matrix4x4 theMatrix2 = Matrix4x4.Rotate(lerpQx2);
			// Debug.Log(string.Format("theMatrix2:\n{0}", theMatrix2.ToString("R")));
			//
			//
			// List<Vector2> thePs = new List<Vector2>();
			// thePs.Add(new Vector2(-4, -1));
			// thePs.Add(new Vector2(16, -2));
			// thePs.Add(new Vector2(-8, 6));
			//
			// var targetPoint = new Vector2(-3.75f, 0);
			//
			// var theRes = MathGeometry.CheckPolygonContainPoint(thePs, targetPoint);
			// Debug.Log(string.Format("theRes:{0}", theRes));
			// float t0 = 0, t1 = 0, t2 = 0;
			// theRes = MathGeometry.RayTriangleIntersect(thePs, targetPoint, ref t0, ref t1, ref t2);
			// Debug.Log(string.Format("theRes:{3},t0:{0:R},t1:{1:R},t2:{2:R}", t0, t1, t2, theRes));
			// t0 = 0;
			// t1 = 0;
			// t2 = 0;
			// theRes = MathGeometry.rayTriangleIntersect_ad(thePs, targetPoint, ref t0, ref t1, ref t2);
			// Debug.Log(string.Format("theRes:{3},t0:{0:R},t1:{1:R},t2:{2:R}", t0, t1, t2, theRes));
			//
			// for (int i = 0; i < 16; i++)
			// {
			// 	targetPoint.x = -4.375f + i * 0.5f;
			// 	targetPoint.y = -1;
			// 	t0 = 0;
			// 	t1 = 0;
			// 	t2 = 0;
			// 	theRes = MathGeometry.rayTriangleIntersect_ad(thePs, targetPoint, ref t0, ref t1, ref t2);
			// 	Debug.Log(string.Format("i:{3}, theRes:{5}---t0:{0:R},t1:{1:R},t2:{2:R}--targetPoint:{4}", t0, t1, t2, i, targetPoint.ToString("R"), theRes.ToString()));
			// }
			//
			// var theSize = 1000000;
			// Stopwatch stopwatch = new Stopwatch();
			//
			// stopwatch.Start();
			// for (int i = 0; i < theSize; i++)
			// {
			// 	t0 = 0;
			// 	t1 = 0;
			// 	t2 = 0;
			// 	theRes = MathGeometry.RayTriangleIntersect(thePs, targetPoint, ref t0, ref t1, ref t2);
			// }
			// stopwatch.Stop();
			// Debug.Log(string.Format("time-rayTriangleIntersect:{0}", stopwatch.ElapsedMilliseconds.ToString()));
			//
			// stopwatch.Start();
			// for (int i = 0; i < theSize; i++)
			// {
			// 	t0 = 0;
			// 	t1 = 0;
			// 	t2 = 0;
			// 	theRes = MathGeometry.rayTriangleIntersect_ad(thePs, targetPoint, ref t0, ref t1, ref t2);
			// }
			// stopwatch.Stop();
			// Debug.Log(string.Format("time-rayTriangleIntersect_ad:{0}", stopwatch.ElapsedMilliseconds.ToString()));
			//
		}
	}
}