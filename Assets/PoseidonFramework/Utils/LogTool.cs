using UnityEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace Framework.Utils
{
    public static class LogTool
    {
        public static bool LogEnable = true;

        [Conditional("DEBUG"), Conditional("DEVELOPMENT_BUILD")]
        public static void Info(Func<string> message)
        {
            if (!LogEnable) return;

            UnityEngine.Debug.Log($"[I]> {message()}");
        }

        [Conditional("DEBUG"), Conditional("DEVELOPMENT_BUILD")]
        public static void Warning(Func<string> message)
        {
            if (!LogEnable) return;

            UnityEngine.Debug.LogWarning($"[W]> {message()}");
        }

        [Conditional("DEBUG"), Conditional("DEVELOPMENT_BUILD")]
        public static void Error(Func<string> message)
        {
            if (!LogEnable) return;

            UnityEngine.Debug.LogError($"[E]> {message()}");
        }

        public static void ThrowException(Func<string> message)
        {
#if DEBUG || DEVELOPMENT_BUILD
            if (LogEnable)
            {
                throw new Exception("[EX]> " + GetLogString(message()));
            }
#endif
        }

        private static string GetLogString(string str)
        {
            return $"{DateTime.Now:HH:mm:ss.fff} {str}";
        }
    }
}