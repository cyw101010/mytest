using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Game.SDK;
using UnityEngine;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

namespace Framework
{
    public static class CommonUtils
    {
        public static string FirstCharToUpper(string str)
        {
            char[] a = str.ToCharArray();
            a[0] = char.ToUpper(a[0]);
            return new string(a);
        }

        public static bool IsLE_16_10()
        {
            float maxR = Mathf.Max(Screen.width, Screen.height);
            float minR = Mathf.Min(Screen.width, Screen.height);
            var ratio = (maxR / minR) <= 1.605f;
            //DebugUtil.LogError($"IsPad {Screen.width} {Screen.height} {isiPad}");
            return ratio;
        }

       
        /// <summary>
        /// Set the layer of a gameobject and all child objects
        /// </summary>
        /// <param name="o"></param>
        /// <param name="layer"></param>
        public static void SetLayerRecursive(this GameObject o, int layer)
        {
            SetLayerInternal(o.transform, layer);
        }

        private static void SetLayerInternal(Transform t, int layer)
        {
            t.gameObject.layer = layer;

            foreach (Transform o in t)
            {
                SetLayerInternal(o, layer);
            }
        }

        public static bool HasAnim(Animator animator, string playAnimName)
        {
            if (!animator) return false;
            if (animator.runtimeAnimatorController == null) return false;
            var clips = animator.runtimeAnimatorController.animationClips;
            foreach (var clip in clips)
            {
                if (clip.name.Equals(playAnimName)) return true;
            }

            return false;
        }

        public static float GetAnimTime(Animator animator, string playAnimName)
        {
            float length = 0f;
            if (animator.runtimeAnimatorController == null)
                return 0;
            var clips = animator.runtimeAnimatorController.animationClips;
            foreach (var clip in clips)
            {
                if (clip.name.Equals(playAnimName))
                {
                    length = clip.length;
                    break;
                }
            }

            return length / animator.speed;
        }

        public static float CustomPlay(this Animator animator, string animName, int layer = 0, bool rePlay = false)
        {
            if (rePlay)
            {
                var currentState = animator.GetCurrentAnimatorStateInfo(layer);
                if (currentState.IsName(animName))
                {
                    animator.Play(currentState.fullPathHash, layer, 0f);
                }
                else
                {
                    animator.Play(animName, layer);
                }
            }
            else
            {
                animator.Play(animName, layer);
            }

            return GetAnimTime(animator, animName);
        }


        public static int GetStringLength(string str)
        {
            System.Text.ASCIIEncoding ascii = new System.Text.ASCIIEncoding();
            int tempLen = 0;
            byte[] s = ascii.GetBytes(str);
            for (int i = 0; i < s.Length; i++)
            {
                if ((int)s[i] == 63)
                    tempLen += 2;
                else
                    tempLen += 1;
            }

            return tempLen;
        }

        public static bool IsMatchChar(string text, string pattern)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(text, pattern);
        }

        public static bool ContainsEmoji(string text)
        {
            // string pattern = @"\u00a9|\u00ae|[\u2000-\u3300]|\ud83c[\ud000-\udfff]|\ud83d[\ud000-\udfff]|\ud83e[\ud000-\udfff]";
            string pattern = @"1/(\ud83c[\udf00-\udfff])|(\ud83d[\udc00-\ude4f\ude80-\udeff])|[\u2600-\u2B55]/g";
            bool containEmoji = IsMatchChar(text, pattern);
            return containEmoji;
        }

        public static bool IsIllegalChar(string text)
        {
            string pattern = @"^[0-9a-zA-Z\u4E00-\u9FA5 ]+$"; //只包含数字字母中文
            bool illeag = IsMatchChar(text, pattern);
            return illeag;
        }

        public static long GetTimeStampLocal()
        {
            return GetTimeStampLocal(DateTime.Now);
        }

        public static long GetTimeStampLocal(DateTime date)
        {
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            long timeStamp = (long)(date - startTime).TotalMilliseconds;
            return timeStamp;
        }

        public static bool IsEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return false;
            }

            if (email.Length > 320) return false;
            var atIndex = email.IndexOf("@");
            if (atIndex < 1) return false;
            var frontChars = email.Substring(0, atIndex);
            var endChars = email.Substring(atIndex + 1, email.Length - atIndex - 1);
            if (frontChars.Length > 64 || endChars.Length > 255) return false;

            email = email.Trim();
            string pattern = @"^([0-9a-zA-Z]([-.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$";
            return Regex.IsMatch(email, pattern);
        }

        /// <summary>
        /// 是否跨天
        /// </summary>
        /// <param name="time">时间</param>
        /// <returns></returns>
        public static bool IsDayAfter(long time, bool useLocal = false)
        {
            var cur = CommonUtils.GetServerTime(); // APIManager.Instance.GetServerTime();
            if (useLocal) cur = GetTimeStampLocal();
            if (cur < time) return false;
            DateTime dateTime = new DateTime(1970, 1, 1).AddMilliseconds(time);
            DateTime curDateTime = new DateTime(1970, 1, 1).AddMilliseconds(cur);
            return dateTime.Year != curDateTime.Year || dateTime.Month != curDateTime.Month || dateTime.Day != curDateTime.Day;
        }
        
        public static bool IsSameDay(long time, bool useLocal = false)
        {
            var cur = CommonUtils.GetServerTime(); // APIManager.Instance.GetServerTime();
            if (useLocal) cur = GetTimeStampLocal();
            if (cur < time) return false;
            DateTime dateTime = new DateTime(1970, 1, 1).AddMilliseconds(time);
            DateTime curDateTime = new DateTime(1970, 1, 1).AddMilliseconds(cur);
            return dateTime.Year == curDateTime.Year && dateTime.Month == curDateTime.Month && dateTime.Day == curDateTime.Day;
        }

        //向上取为3的倍数
        public static int UpToMultipleOf3(int value)
        {
            return (value / 3 + (value % 3 > 1 ? 1 : 0)) * 3;
        }

        public static void ListRandom<T>(List<T> sources)
        {
            int index = 0;
            T temp;
            for (int i = 0; i < sources.Count; i++)
            {
                index = Random.Range(0, sources.Count - 1);
                if (index != i)
                {
                    temp = sources[i];
                    sources[i] = sources[index];
                    sources[index] = temp;
                }
            }
        }

        public static DateTime ConvertFromUnixTimestamp(ulong timestamp)
        {
            DateTime origin = new DateTime(1970, 1, 1);
            return origin.AddMilliseconds(timestamp);
        }

        public static long ConvertDateTimeToTimeStamp(DateTime date)
        {
            DateTime startTime = new DateTime(1970, 1, 1);
            long timeStamp = (long)(date - startTime).TotalMilliseconds;
            return timeStamp;
        }

        /// <summary>
        /// 获取当日 UTC 0点
        /// </summary>
        public static long GetTodayUTCZeroTime(ulong time)
        {
            var date = ConvertFromUnixTimestamp(time);
            return ConvertDateTimeToTimeStamp(date.Date);
        }

        /// <summary>
        /// 获取本地时间 0 点时间戳
        /// </summary>
        public static long GetTodayLocalRegionZeroTime()
        {
            // 获取当前本地时间
            var now = DateTime.Now;

            // 获取本地时区的零点时间
            var zeroTime = now.Date;

            // 将本地时区的零点时间转换为 UTC 时间
            var utcZeroTime = zeroTime.ToUniversalTime();

            // 获取当天零点的毫秒值
            var milliseconds = (long)(utcZeroTime - new DateTime(1970, 1, 1)).TotalMilliseconds;

            return milliseconds;
        }

        public static DateTime ConvertMillisToDateTime(long millis)
        {
            // Unix epoch start time (January 1, 1970, 00:00:00 UTC)
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return epoch.AddMilliseconds(millis);
        }

        public static void SetTop(this RectTransform rectTransform, float newTop)
        {
            // 获取当前的offsetMax值
            Vector2 offsetMax = rectTransform.offsetMax;

            // 修改y轴上的值为新的Top值
            offsetMax.y = -newTop;

            // 重新设置offsetMax值
            rectTransform.offsetMax = offsetMax;
        }

        public static void SetBottom(this RectTransform rectTransform, float newTop)
        {
            // 获取当前的offsetMax值
            Vector2 offsetMax = rectTransform.offsetMax;

            // 修改y轴上的值为新的Bottom值
            offsetMax.y = +newTop;

            // 重新设置offsetMax值
            rectTransform.offsetMin = offsetMax;
        }

        /// <summary>获取服务器当前时间ms</summary>
        public static long GetServerTime()
        {
            return SDK<INetwork>.Instance.GetValidateServerTime();
        }

        public static long GetLastSyncServerTime()
        {
            return SDK<INetwork>.Instance.GetLastSyncServerTime();
        }

        public static long CurrentTimeInMilliseconds()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        public static bool IsFullScreenIOS()
        {
#if UNITY_IOS && !UNITY_EDITOR
        var generation = UnityEngine.iOS.Device.generation;
        if (generation == UnityEngine.iOS.DeviceGeneration.iPhoneX ||
            generation == UnityEngine.iOS.DeviceGeneration.iPhoneXR ||
            generation == UnityEngine.iOS.DeviceGeneration.iPhoneXS ||
            generation == UnityEngine.iOS.DeviceGeneration.iPhoneXSMax ||
            generation == UnityEngine.iOS.DeviceGeneration.iPhone11 ||
            generation == UnityEngine.iOS.DeviceGeneration.iPhone11Pro ||
            generation == UnityEngine.iOS.DeviceGeneration.iPhone11ProMax ||
            generation.ToString().Contains("iPhone12") ||
            generation.ToString().Contains("iPhone13") ||
            generation.ToString().Contains("iPhone14") ||
            generation.ToString().Contains("iPhone15") ||
            (generation == UnityEngine.iOS.DeviceGeneration.iPhoneUnknown))
        {
            return true;
        }
#endif
            return false;
        }

        /// <summary>
        /// Get the component T, or add it to the GameObject if none exists
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T GetComponentOrAdd<T>(this GameObject obj) where T : Component
        {
            var t = obj.GetComponent<T>();

            if (t == null)
            {
                t = obj.AddComponent<T>();
            }

            return t;
        }

        public static bool IsPointerOverUIObject()
        {
            Vector2 position = Vector2.zero;

#if UNITY_EDITOR
            // 检测电脑上的鼠标左键点击
            if (Input.GetMouseButton(0))
            {
                position = Input.mousePosition;
            }
#else
            // 检测手机或平板上的触摸输入
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                position = touch.position;
            }
#endif
            // 创建一个指向当前点的射线
            PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current)
            {
                position = position
            };

            // 存储射线碰撞到的对象
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);

            // 如果碰撞到的对象列表不为空,说明碰到了UI
            return results.Count > 0;
        }
        
        public static void AddChild(Transform parent, Transform obj, bool resetState = true)
        {
            if (obj != null && parent != null)
            {
                obj.transform.SetParent(parent, false);
                if (resetState)
                {
                    obj.localPosition = Vector3.zero;
                    obj.localRotation = Quaternion.identity;
                    obj.localScale = Vector3.one;
                }
            }
        }
        
        public static void AddChildTo(Transform parent, Transform obj)
        {
            if (obj != null && parent != null)
            {
                obj.transform.SetParent(parent);
                obj.localPosition = Vector3.zero;
                obj.localRotation = Quaternion.identity;
                obj.localScale = Vector3.one;
            }
        }
        
        private static Vector3 Bezier(Vector3 startPos, Vector3 controPos, Vector3 endPos, float t)
        {
            return (1 - t) * (1 - t) * startPos + 2 * t * (1 - t) * controPos + t * t * endPos;
        }

        public static Vector3[] Bezier2Path(Vector3 startPos, Vector3 controlPos, Vector3 endPos, int count)
        {
            Vector3[] path = new Vector3[count];
            for (int i = 1; i <= count; i++)
            {
                float t = i / (float)count;
                path[i - 1] = Bezier(startPos, controlPos, endPos, t);
            }
            return path;
        }
    }
}