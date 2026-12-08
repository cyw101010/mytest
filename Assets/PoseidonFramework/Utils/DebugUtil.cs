using UnityEngine;
using System.Collections;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Utils
{
    [Obsolete("使用LogTool替换, 会避免参数的构建")]
    public class DebugUtil
    {
        public static bool LogEnable = true;

        [Conditional("DEBUG"), Conditional("DEVELOPMENT_BUILD")]
        public static void Info(object obj, params object[] args)
        {
            if (LogEnable)
            {
                string msg = obj == null ? "NULL" : obj.ToString();

                Info(msg, args);
            }
        }

        [Conditional("DEBUG"), Conditional("DEVELOPMENT_BUILD")]
        public static void Info(string str, params object[] args)
        {
            if (LogEnable)
            {
                if (args != null && args.Length > 0)
                {
                    str = GetLogString(str, args);
                }
#if DEBUG_LOG_EXTEND
                UnityEngine.Debug.Log($"{GetLogModuleName()} [I]> {str}");
#else
                UnityEngine.Debug.Log($"[I]> {str}");
#endif
            }
        }

        [Conditional("DEBUG"), Conditional("DEVELOPMENT_BUILD")]
        public static void Warning(object obj, params object[] args)
        {
            if (LogEnable)
            {
                string msg = obj == null ? "NULL" : obj.ToString();

                Warning(msg, args);
            }
        }

        [Conditional("DEBUG"), Conditional("DEVELOPMENT_BUILD")]
        public static void Warning(string str, params object[] args)
        {
            if (LogEnable)
            {
                if (args != null && args.Length > 0)
                {
                    str = GetLogString(str, args);
                }
#if DEBUG_LOG_EXTEND
                UnityEngine.Debug.LogWarning($"{GetLogModuleName()} [W]> {str}");
#else
                UnityEngine.Debug.LogWarning($"[W]> {str}");
#endif
            }
        }


        [Conditional("DEBUG"), Conditional("DEVELOPMENT_BUILD")]
        public static void Error(object obj, params object[] args)
        {
            if (LogEnable)
            {
                string msg = obj == null ? "NULL" : obj.ToString();

                Error(msg, args);
            }
        }

        [Conditional("DEBUG"), Conditional("DEVELOPMENT_BUILD")]
        public static void Error(string str, params object[] args)
        {
            if (LogEnable)
            {
                if (args != null && args.Length > 0)
                {
                    str = GetLogString(str, args);
                }
#if DEBUG_LOG_EXTEND
                UnityEngine.Debug.LogError($"{GetLogModuleName()} [E]> {str}");
#else
                UnityEngine.Debug.LogError($"[E]> {str}");
#endif
            }
        }

        public static void ThrowException(string str, params object[] args)
        {
#if DEBUG || DEVELOPMENT_BUILD
            if (LogEnable)
            {
                if (args != null && args.Length > 0)
                {
                    str = GetLogString(str, args);
                }

                throw new Exception("[EX]> " + str);
            }
#endif
        }

        private static string GetLogString(string str, params object[] args)
        {
            StringBuilder sb = new StringBuilder();

            DateTime now = DateTime.Now;

            sb.Append(now.ToString("HH:mm:ss.fff", System.Globalization.CultureInfo.CreateSpecificCulture("en-US")));
            sb.Append(" ");

            sb.AppendFormat(str, args);

            return sb.ToString();
        }
    }
}