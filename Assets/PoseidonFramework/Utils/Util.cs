using System;
using System.Collections.Generic;
//using DragonPlus.Localization;
using UnityEngine;

namespace Framework.Utils
{
    public enum LevelAdaptiveDir
    {
        Top = 0,
        TopRight,
        Right,
        DownRight,
        Down,
        DownLeft,
        Left,
        TopLeft
    }

    public static class Util
    {
        public struct LeftTimeInfo
        {
            public string   term;
            public string[] parameter;
        }

        private const string term_h_d = "UI_common_time_h_d";
        private const string term_h_m = "UI_common_time_h_m";
        private const string term_m_s = "UI_common_time_m_s";

        private const string term_h_d_1 = "UI_common_time_h_d_1";
        private const string term_h_m_1 = "UI_common_time_h_m_1";
        private const string term_m_s_1 = "UI_common_time_m_s_1";
        private const string term_s_1   = "UI_common_time_s_1";

        private const string term_s = "UI_common_time_s";
        private const string term_m = "UI_common_time_m";
        private const string term_h = "UI_common_time_h";
        private const string term_d = "UI_common_time_d";

        public static string FormatTimeStrWithSecond(long l)
        {
            int minute = 0;
            int second = 0;

            l = l < 0 ? 0 : l;
            second = (int)l;

            if (second >= 60)
            {
                minute = second / 60;
                second %= 60;
            }

            minute = (int)((l - second) / 60);

            return $"{minute}:{second:D2}";
        }

        public static LeftTimeInfo GetLeftTimeInfo(long l, bool withClockIcon = false)
        {
            var info = new LeftTimeInfo();

            int hour = 0;
            int minute = 0;
            int second = 0;
            int day = 0;

            l = l < 0 ? 0 : l;
            second = (int)(l / 1000);

            if (second >= 60)
            {
                minute = second / 60;
                second %= 60;
            }

            if (minute >= 60)
            {
                hour = minute / 60;
                minute %= 60;
            }

            if (hour >= 24)
            {
                day = hour / 24;
                hour %= 24;
            }

            if (day > 0)
            {
                info.term = withClockIcon ? term_h_d_1 : term_h_d;
                info.parameter = new[] { $"{day}", $"{hour:D2}" };
            }
            else
            {
                if (hour > 0)
                {
                    info.term = withClockIcon ? term_h_m_1 : term_h_m;
                    info.parameter = new[] { $"{hour}", $"{minute:D2}" };
                }
                else if (minute > 0)
                {
                    info.term = withClockIcon ? term_m_s_1 : term_m_s;
                    info.parameter = new[] { $"{minute}", $"{second:D2}" };
                }
                else
                {
                    info.term = withClockIcon ? term_s_1 : term_s;
                    info.parameter = new[] { $"{second:D2}" };
                }
            }

            return info;
        }

        public static LeftTimeInfo GetRewardElementTimeInfo(long l)
        {
            var info = new LeftTimeInfo();

            int hour = 0;
            int minute = 0;
            int second = 0;
            int day = 0;

            l = l < 0 ? 0 : l;
            second = (int)(l / 1000);

            if (second >= 60)
            {
                minute = second / 60;
                second %= 60;
            }

            if (minute >= 60)
            {
                hour = minute / 60;
                minute %= 60;
            }

            if (hour >= 24)
            {
                day = hour / 24;
                hour %= 24;
            }

            if (day > 0)
            {
                info.term = hour > 0 ? term_h_d : term_d;
                info.parameter = hour > 0 ? new[] { $"{day}", $"{hour:D2}" } : new[] { $"{day}" };
            }
            else
            {
                if (hour > 0)
                {
                    info.term = minute > 0 ? term_h_m : term_h;
                    info.parameter = minute > 0 ? new[] { $"{hour}", $"{minute:D2}" } : new[] { $"{hour}" };
                }
                else if (minute > 0)
                {
                    info.term = second > 0 ? term_m_s : term_m;
                    info.parameter = second > 0 ? new[] { $"{minute}", $"{second:D2}" } : new[] { $"{minute}" };
                }
                else
                {
                    info.term = term_s;
                    info.parameter = new[] { $"{second:D2}" };
                }
            }

            return info;
        }


        public static LeftTimeInfo FormatCommonRewardInfinityTimeWithSecond(long l)
        {
            var info = new LeftTimeInfo();
            if (l < 3600)
            {
                info.term = term_m;
                info.parameter = new[] { $"{l / 60}" };
            }
            else
            {
                info.term = term_h;
                info.parameter = new[] { $"{l / 3600}" };
            }

            return info;
        }

        public static LeftTimeInfo FormatCommonRewardInfinityTimeWithSecondF(long l)
        {
            var info = new LeftTimeInfo();
            if (l < 3600)
            {
                info.term = term_m;
                info.parameter = new[] { $"{l / 60}" };
            }
            else
            {
                info.term = term_h;
                info.parameter = new[] { FormatNumber((double)l / 3600) };
            }

            return info;
        }

        public static string FormatNumber(double number)
        {
            // 检查是否能被1整除（即是否为整数）
            if (Math.Abs(number - Math.Round(number)) < double.Epsilon)
            {
                // 如果是整数，则转换为字符串时不保留小数
                return number.ToString("F0");
            }
            else
            {
                // 如果不是整数，则保留一位小数
                return number.ToString("F1");
            }
        }

        public static LeftTimeInfo FormatLifeTimeStrWithSecond(long l)
        {
            var info = new LeftTimeInfo();
            if (l < 3600)
            {
                info.term = FormatTimeStrWithSecond(l);
            }
            else if (l < 86400)
            {
                info.term = term_h;
                info.parameter = new[] { $"{l / 3600}" };
            }
            else
            {
                info.term = term_d;
                info.parameter = new[] { $"{l / 86400}" };
            }

            return info;
        }

        public static int RandomIndexByWeight(Dictionary<int, int> idWeights)
        {
            int weights = 0;
            int id = 0;
            foreach (var kv in idWeights)
            {
                weights += kv.Value;
                id = kv.Key;
            }

            int pos = UnityEngine.Random.Range(0, weights);
            weights = 0;
            foreach (var kv in idWeights)
            {
                weights += kv.Value;
                if (pos < weights)
                {
                    id = kv.Key;
                    break;
                }
            }

            return id;
        }

        public static int RandomIndexByWeight(List<int> weightList)
        {
            int weights = 0;
            int idx = 0;
            for (int i = 0; i < weightList.Count; i++)
            {
                weights += weightList[i];
            }

            int pos = UnityEngine.Random.Range(0, weights);
            weights = 0;
            for (int i = 0; i < weightList.Count; i++)
            {
                weights += weightList[i];
                if (pos < weights)
                {
                    idx = i;
                    break;
                }
            }

            return idx;
        }

        public static int RandomIndexByWeight(int[] weightList)
        {
            int weights = 0;
            int idx = 0;
            for (int i = 0; i < weightList.Length; i++)
            {
                weights += weightList[i];
            }

            int pos = UnityEngine.Random.Range(0, weights);
            weights = 0;
            for (int i = 0; i < weightList.Length; i++)
            {
                weights += weightList[i];
                if (pos < weights)
                {
                    idx = i;
                    break;
                }
            }

            return idx;
        }

        private static System.Random _random = new System.Random();

        public static void Shuffle<T>(this IList<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }

        public static long GetNextDayMidlight(long currentTimeStamp)
        {
            var currentDate = new System.DateTime(1970, 1, 1, 0, 0, 0, System.DateTimeKind.Utc).AddMilliseconds(currentTimeStamp);
            var nextDay = currentDate.AddDays(1);
            var nextDayMidnight = new System.DateTime(nextDay.Year, nextDay.Month, nextDay.Day, 0, 0, 0, System.DateTimeKind.Utc);
            long nextDayTimeStamp = (long)(nextDayMidnight - new System.DateTime(1970, 1, 1, 0, 0, 0, System.DateTimeKind.Utc)).TotalMilliseconds;

            return nextDayTimeStamp;
        }

        public static bool IsLE_16_10()
        {
            float maxR = Mathf.Max(Screen.width, Screen.height);
            float minR = Mathf.Min(Screen.width, Screen.height);
            var ratio = (maxR / minR) <= 1.605f;
            //DebugUtil.LogError($"IsPad {Screen.width} {Screen.height} {isiPad}");
            return ratio;
        }
        public static bool IsLE_16_9()
        {
            float maxR = Mathf.Max(Screen.width, Screen.height);
            float minR = Mathf.Min(Screen.width, Screen.height);
            var ratio = (maxR / minR) <= 1.79f;//正常是1.777，稍微多给一点
            //DebugUtil.LogError($"IsPad {Screen.width} {Screen.height} {isiPad}");
            return ratio;
        }
        /// <summary>
        /// 关卡中元素显示适配
        /// </summary>
        /// <param name="mainCamera">主摄像机</param>
        /// <param name="offset">适配偏移</param>
        /// <param name="direction">方向顺序 0-7 （↑ ↗ → ↘ ↓ ↙ ← ↖）</param>
        /// <returns></returns>
        public static Vector3 GetLevelElementAdaptive(Camera mainCamera, Transform target, Vector2 constScreenSize, Vector2 offset, LevelAdaptiveDir dir = LevelAdaptiveDir.Top)
        {
            Vector3 viewportPos = Vector3.zero;
            switch (dir)
            {
                case LevelAdaptiveDir.Top:
                    viewportPos = new Vector3(0.5f + offset.x / constScreenSize.x, 1.0f + offset.y / constScreenSize.y, 0);
                    break;
                case LevelAdaptiveDir.TopRight:
                    viewportPos = new Vector3(1.0f + offset.x / constScreenSize.x, 1.0f + offset.y / constScreenSize.y, 0);
                    break;
                case LevelAdaptiveDir.Right:
                    viewportPos = new Vector3(1.0f + offset.x / constScreenSize.x, 0.5f + offset.y / constScreenSize.y, 0);
                    break;
                case LevelAdaptiveDir.DownRight:
                    viewportPos = new Vector3(1.0f + offset.x / constScreenSize.x, 0.0f + offset.y / constScreenSize.y, 0);
                    break;
                case LevelAdaptiveDir.Down:
                    viewportPos = new Vector3(0.5f + offset.x / constScreenSize.x, 0.0f + offset.y / constScreenSize.y, 0);
                    break;
                case LevelAdaptiveDir.DownLeft:
                    viewportPos = new Vector3(0.0f + offset.x / constScreenSize.x, 0.0f + offset.y / constScreenSize.y, 0);
                    break;
                case LevelAdaptiveDir.Left:
                    viewportPos = new Vector3(0.0f + offset.x / constScreenSize.x, 0.5f + offset.y / constScreenSize.y, 0);
                    break;
                case LevelAdaptiveDir.TopLeft:
                    viewportPos = new Vector3(0.0f + offset.x / constScreenSize.x, 1.0f + offset.y / constScreenSize.y, 0);
                    break;
            }

            Vector3 worldPosition = mainCamera.ViewportToWorldPoint(viewportPos);
            Vector3 localPosition = target.InverseTransformPoint(worldPosition);
            return localPosition;
        }


        /// <summary>分钟转秒</summary>
        public static long MinuteToSecond(long minute)
        {
            return minute * 60;
        }

        /// <summary>分钟转毫秒</summary>
        public static long MinuteToMillisecond(long minute)
        {
            var second = MinuteToSecond(minute);
            var millisecond = SecondToMillisecond(second);
            return millisecond;
        }

        /// <summary>秒转毫秒</summary>
        public static long SecondToMillisecond(long second)
        {
            return second * 1000;
        }

        public static string GetGameObjectPath(GameObject gameObject, bool excludeFirst)
        {
            if (gameObject == null) return "";

            string path = gameObject.name;
            Transform parent = gameObject.transform.parent;

            while (parent != null)
            {
                if (excludeFirst && parent.parent == null) break;

                path = parent.name + "/" + path;
                parent = parent.parent;
            }

            return path;
        }
    }
}