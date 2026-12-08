using System;
using System.IO;

namespace Game.Core
{
    public static class SDKUtil
    {
        public static string GetName()
        {
            return "";
        }

        /// <summary>时间相关工具。</summary>
        public static class TimeDate
        {
            /// <summary>当前 UTC 时间戳（秒）。</summary>
            public static long CurrentTimeInSecond()
            {
                return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            }

            /// <summary>当前 UTC 时间戳（毫秒）。</summary>
            public static long CurrentTimeInMillisecond()
            {
                return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            }
        }

        /// <summary>文件与目录操作工具。</summary>
        public static class FilePath
        {
            /// <summary>创建目录，已存在时不报错。</summary>
            public static void CreateDirectory(string path)
            {
                if (string.IsNullOrEmpty(path))
                {
                    return;
                }

                Directory.CreateDirectory(path);
            }

            /// <summary>删除目录；目录不存在时直接返回。recursive 为 false 时仅删除空目录。</summary>
            public static void DeleteDirectory(string path, bool recursive)
            {
                if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
                {
                    return;
                }

                try
                {
                    Directory.Delete(path, recursive);
                }
                catch (IOException) when (!recursive)
                {
                    // 目录非空且不递归：保持原目录不动
                }
            }

            /// <summary>递归复制目录到目标目录，已存在的同名文件会被覆盖。</summary>
            public static void CopyDirectory(string sourceDir, string destDir)
            {
                if (string.IsNullOrEmpty(sourceDir) || !Directory.Exists(sourceDir))
                {
                    return;
                }

                CreateDirectory(destDir);

                string root = Path.GetFullPath(sourceDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

                foreach (string dir in Directory.GetDirectories(root, "*", SearchOption.AllDirectories))
                {
                    CreateDirectory(Path.Combine(destDir, ToRelativePath(root, dir)));
                }

                foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
                {
                    string target = Path.Combine(destDir, ToRelativePath(root, file));
                    CreateDirectory(Path.GetDirectoryName(target));
                    File.Copy(file, target, true);
                }
            }

            /// <summary>取相对 root 的子路径（不依赖 Path.GetRelativePath，兼容较低 .NET 版本）。</summary>
            private static string ToRelativePath(string root, string fullPath)
            {
                string path = Path.GetFullPath(fullPath);
                if (!path.StartsWith(root, StringComparison.Ordinal))
                {
                    return Path.GetFileName(path);
                }

                return path.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            }

            /// <summary>写入文本文件（UTF-8，无 BOM），父目录不存在时自动创建。</summary>
            public static void WriteText(string path, string content)
            {
                if (string.IsNullOrEmpty(path))
                {
                    return;
                }

                CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, content ?? string.Empty, new System.Text.UTF8Encoding(false));
            }

            /// <summary>读取文本文件；文件不存在时返回空字符串。</summary>
            public static string ReadText(string path)
            {
                return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
            }
        }
    }
}
