/*-------------------------------------------------------------------------------------------
// Copyright (C) 2019 北京，天龙互娱
//
// 模块名：FilePathTools
// 创建日期：2019-1-10
// 创建者：waicheng.wang
// 模块描述：文件、路径操作封装
//-------------------------------------------------------------------------------------------*/

using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Framework.Utils;

namespace DragonU3DSDK.Asset
{
    public static class FilePathTools
    {
        public const string ASSET_PACK_NAME = "assetpack";

        /*========================== streamingAssets目录缓存 =============================*/
#if !UNITY_EDITOR && UNITY_ANDROID && ENABLE_ASSET_DELIVERY
        public static readonly string streamingAssetsPath_Platform = Application.streamingAssetsPath + "/" + ASSET_PACK_NAME;
#else
        public static readonly string streamingAssetsPath_Platform = Application.streamingAssetsPath + "/" + ASSET_PACK_NAME;
#endif

        // 获取文件夹下的所有文件，包括子文件夹 不包含.meta文件
        public static FileInfo[] GetFiles(string path)
        {
            DirectoryInfo folder = new DirectoryInfo(path);

            DirectoryInfo[] subFolders = folder.GetDirectories();
            List<FileInfo> filesList = new List<FileInfo>();

            foreach (DirectoryInfo subFolder in subFolders)
            {
                filesList.AddRange(GetFiles(subFolder.FullName));
            }

            FileInfo[] files = folder.GetFiles();
            foreach (FileInfo file in files)
            {
                if (file.Extension != ".meta")
                {
                    filesList.Add(file);
                }
            }

            return filesList.ToArray();
        }

        // 根据名字的正则表达式筛选
        public static string[] SelectEntries(string[] entries, string selectPattern)
        {
            List<string> selectedEntries = new List<string>();
            char[] slashes = "/".ToCharArray();
            foreach (string entry in entries)
            {
                string path = NormalizePath(entry);
                string name = Path.GetFileName(path.TrimEnd(slashes));
                if (Regex.IsMatch(name, selectPattern, RegexOptions.IgnoreCase))
                {
                    selectedEntries.Add(path);
                }
            }

            return selectedEntries.ToArray();
        }

        // 根据正则表达式获取目录下的文件
        public static string[] GetFiles(string path, string regexPattern, SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            try
            {
                string[] files = Directory.GetFiles(path, "*", searchOption);
                return SelectEntries(files, regexPattern);
            }
            catch (Exception e)
            {
                DebugUtil.Warning("Get files failed from : " + path + "\n" + e);
                return new string[0];
            }
        }

        // 根据正则表达式获取目录下的文件夹
        public static string[] GetDirectories(string path, string regexPattern, SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            try
            {
                string[] directories = Directory.GetDirectories(path, "*", searchOption);
                return SelectEntries(directories, regexPattern);
            }
            catch (Exception e)
            {
                DebugUtil.Warning("Get directories failed from : " + path + "\n" + e);
                return new string[0];
            }
        }

        // 根据全路径的正则表达式筛选
        public static string[] SelectEntriesEx(string[] entries, string selectFullPattern)
        {
            List<string> selectedEntries = new List<string>();
            foreach (string entry in entries)
            {
                string path = NormalizePath(entry);
                if (Regex.IsMatch(path, selectFullPattern, RegexOptions.IgnoreCase))
                {
                    selectedEntries.Add(path);
                }
            }

            return selectedEntries.ToArray();
        }

        // 根据正则表达式获取目录下的文件夹
        public static string[] GetDirectoriesEx(string path, string regexPatternPath, SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            try
            {
                string[] directories = Directory.GetDirectories(path, "*", searchOption);
                return SelectEntriesEx(directories, regexPatternPath);
            }
            catch (Exception e)
            {
                DebugUtil.Warning("Get directories failed from : " + path + "\n" + e);
                return new string[0];
            }
        }

        // 创建文件目录前的文件夹，保证创建文件的时候不会出现文件夹不存在的情况
        public static void CreateFolderByFilePath(string path)
        {
            FileInfo fi = new FileInfo(path);
            DirectoryInfo dir = fi.Directory;
            if (!dir.Exists)
            {
                dir.Create();
            }
        }

        // 创建指定文件夹
        public static void CreateFolder(string path)
        {
            DirectoryInfo dir = new DirectoryInfo(path);
            if (!dir.Exists)
            {
                dir.Create();
            }
        }

        // 规范化路径名称 修正路径中的正反斜杠
        public static string NormalizePath(string path)
        {
            path = path.Replace(@"\", "/");
            path = path.Replace("//", "/");
            return path;
        }

        /// <summary>将短路径拼接成编辑器下的全路径(存在不拼)</summary>
        public static string GetAssetEditorPath(string path)
        {
            var headPath = "Assets/Bundle/";

            if (path.StartsWith(headPath))
                return path;

            return headPath + path;
        }

        // 获取相对路径
        public static string GetRelativePath(string fullPath)
        {
            string path = NormalizePath(fullPath);
            //path = path.Replace(Application.dataPath,"Assets");
            path = ReplaceFirst(path, Application.dataPath, "Assets");
            return path;
        }

        // 替换掉第一个遇到的指定字符串
        public static string ReplaceFirst(string str, string oldValue, string newValue)
        {
            int i = str.IndexOf(oldValue, System.StringComparison.Ordinal);
            str = str.Remove(i, oldValue.Length);
            str = str.Insert(i, newValue);
            return str;
        }

        // 创建目录
        public static void CreateDirectory(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                string dirName = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(dirName))
                {
                    Directory.CreateDirectory(dirName);
                }
            }
        }

        // 拷贝文件
        public static void CopyFile(string fromFilePath, string toFilePath)
        {
            CreateDirectory(toFilePath);
            File.Copy(fromFilePath, toFilePath, true);
        }

        public static string NormalizeDirectory(string path)
        {
            path = NormalizePath(path);
            if (path != "" && !path.EndsWith("/"))
            {
                path += "/";
            }

            return path;
        }

        public static bool DeleteDirectory(string path, bool recursive = false)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, recursive);
                    Thread.Sleep(200);
                }

                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Delete directory failed : " + path + "\n" + e);
                return false;
            }
        }

        public static string GetFileExtension(string name)
        {
            string suffix = "";

            int index = name.LastIndexOf(".");
            if (index != -1)
            {
                suffix = name.Substring(index);
            }

            return suffix;
        }

        //拷贝文件夹
        public static void CopyDirectory(string sourceDirectory, string targetDirectory)
        {
            DirectoryInfo dir = new DirectoryInfo(sourceDirectory);
            FileSystemInfo[] fileinfo = dir.GetFileSystemInfos();
            foreach (FileSystemInfo i in fileinfo)
            {
                if (i is DirectoryInfo)
                {
                    if (!Directory.Exists(Path.Combine(targetDirectory, i.Name)))
                    {
                        Directory.CreateDirectory(Path.Combine(targetDirectory, i.Name));
                    }

                    CopyDirectory(i.FullName, Path.Combine(targetDirectory, i.Name));
                }
                else
                {
                    File.Copy(i.FullName, Path.Combine(targetDirectory, i.Name), true);
                }
            }
        }

        public static string GetDirectoryName(string path)
        {
            int index = path.LastIndexOf('/');
            if (index != -1)
            {
                return path.Substring(0, index);
            }

            return "";
        }

        public static string GetDirectoryPath(string path)
        {
            int index = path.LastIndexOf('/');
            if (index != -1)
            {
                return path.Substring(0, index + 1);
            }

            return "";
        }

        public static string GetFileName(string path)
        {
            int index = path.LastIndexOf('/');
            if (index != -1)
            {
                return path.Substring(index + 1);
            }

            return path;
        }

        /// <summary>
        /// 判断是否是磁盘空间已满异常
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static bool IsDiskFull(Exception ex)
        {
            if (ex == null)
            {
                return false;
            }

            const int HR_ERROR_HANDLE_DISK_FULL = unchecked((int)0x80070027);
            const int HR_ERROR_DISK_FULL = unchecked((int)0x80070070);

            return ex.HResult == HR_ERROR_HANDLE_DISK_FULL
                   || ex.HResult == HR_ERROR_DISK_FULL;
        }

        public static String BuildFileMd5(String filename)
        {
#if UNITY_EDITOR_WIN||UNITY_STANDALONE_WIN
            filename = @"\\?\" + filename;
#endif
            String filemd5 = null;
            if (File.Exists(filename))
            {
                try
                {
                    using (var fileStream = File.OpenRead(filename))
                    {
                        var md5 = MD5.Create();
                        var fileMD5Bytes = md5.ComputeHash(fileStream);
                        filemd5 = FormatMD5(fileMD5Bytes);
                    }
                }
                catch (Exception ex)
                {
                    LogTool.Error(() => ex.ToString());
                }
            }

            return filemd5;
        }

        public static string BuildStringMd5(string originString)
        {
            String stringMd5 = null;
            try
            {
                var md5 = MD5.Create();
                byte[] byteArray = Encoding.UTF8.GetBytes(originString);
                var fileMD5Bytes = md5.ComputeHash(byteArray);
                stringMd5 = FormatMD5(fileMD5Bytes);
            }
            catch (Exception ex)
            {
                LogTool.Error(() => ex.ToString());
            }

            return stringMd5;
        }

        public static string FormatMD5(Byte[] data)
        {
            return BitConverter.ToString(data).Replace("-", "").ToLower();
        }

        public static Byte[] CreateMD5(Byte[] data)
        {
            using (var md5 = MD5.Create())
            {
                return md5.ComputeHash(data);
            }
        }

        public static List<string> EncodePaths(List<string> paths)
        {
            var result = new List<string>();
            for (var index = 0; index < paths.Count; index++)
            {
                var path = paths[index];
                var encodePath = EncodePath(path);

                result.Add(encodePath);
            }

            return result;
        }

        public static string EncodePath(string path)
        {
            string[] directories = path.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < directories.Length; i++)
            {
                directories[i] = GetMD5Hash(directories[i]);
            }

            // 使用反斜杠重新构建路径
            var encodePath = string.Join("/", directories);

            return encodePath;
        }

        static string GetMD5Hash(string input)
        {
            input = input.ToLower() + Application.productName.ToLower();
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // 将字节数组转换为十六进制字符串
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }

                return sb.ToString();
            }
        }
    }
}