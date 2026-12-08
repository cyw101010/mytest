using System;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Utils
{
    public static class EnumExtend
    {
        public static string MemberStr(this Enum value)
        {
            var fi = value.GetType().GetField(value.ToString());
            var attrs =
                fi.GetCustomAttributes(typeof(NickNameAttribute), false) as NickNameAttribute[];
            if (attrs.Length > 0) return attrs[0].MemberStr;

            return value.ToString();
        }

        /// <summary>
        /// 获取枚举类型的所有值
        /// </summary>
        /// <typeparam name="T">枚举类型</typeparam>
        /// <returns>枚举值的数组</returns>
        public static T[] GetValues<T>() where T : Enum
        {
            return (T[])Enum.GetValues(typeof(T));
        }

        /// <summary>
        /// 获取枚举类型的所有值，并转换为指定类型
        /// </summary>
        /// <typeparam name="T">枚举类型</typeparam>
        /// <typeparam name="TResult">目标类型</typeparam>
        /// <param name="converter">转换函数</param>
        /// <returns>转换后的结果数组</returns>
        public static TResult[] GetValues<T, TResult>(Func<T, TResult> converter) where T : Enum
        {
            return GetValues<T>().Select(converter).ToArray();
        }

        /// <summary>
        /// 遍历枚举类型的所有值
        /// </summary>
        /// <typeparam name="T">枚举类型</typeparam>
        /// <param name="action">对每个枚举值执行的操作</param>
        public static void ForEach<T>(Action<T> action) where T : Enum
        {
            foreach (var value in GetValues<T>())
            {
                action(value);
            }
        }
    }
}