using System.Threading.Tasks;
using UnityEngine;
using System.IO;

namespace DragonU3DSDK.Storage
{
    public class PersistentFile : IFileProvider
    {
        private readonly string m_StorageFilePath;
        public PersistentFile() : this(null) { }

        public PersistentFile(string path)
        {
            m_StorageFilePath = string.IsNullOrEmpty(path) ? Application.persistentDataPath : Path.Combine(Application.persistentDataPath, path);
            if (!Directory.Exists(m_StorageFilePath))
            {
                Directory.CreateDirectory(m_StorageFilePath);
            }
            Debug.Log("StorageFilePath:" + m_StorageFilePath);
        }

        public bool DeleteStorageFile(string fileName)
        {
            if (IsStorageFileExists(fileName))
            {
                File.Delete(GetStorageFilePath(fileName));
                return true;
            }
            return false;
        }

        public bool IsStorageFileExists(string fileName)
        {
            return File.Exists(GetStorageFilePath(fileName));
        }

        public string GetStorageFilePath(string fileName)
        {
            return Path.Combine(m_StorageFilePath, fileName);
        }

        public byte[] Read(string fileName)
        {
            return File.ReadAllBytes(GetStorageFilePath(fileName));
        }

        public Task<byte[]> ReadAsync(string fileName)
        {
            long fileSize = new FileInfo(GetStorageFilePath(fileName)).Length;
            int buffSize = int.MaxValue;
            if (fileSize > int.MaxValue)
                Debug.LogError("[Storage]Toooooo Large File");
            else
                buffSize = (int)fileSize;
            var fileStream = CreateFileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read, buffSize);
            var buffer = new byte[fileStream.Length];
            return fileStream.ReadAsync(buffer, 0, buffer.Length)
                .ContinueWith(task =>
                {
                    fileStream.Dispose();
                    return buffer;
                });
        }

        public void Write(byte[] output, string fileName)
        {
            File.WriteAllBytes(GetStorageFilePath(fileName), output);
        }

        public Task WriteAsync(byte[] output, string fileName)
        {
            //if (m_fileStream != null)
            //{
            //    m_fileStream.Close();
            //    m_fileStream.Dispose();
            //}

            var fileStream = CreateFileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.Write, output.Length);
            return fileStream.WriteAsync(output, 0, output.Length)
                .ContinueWith(taks => fileStream.Dispose());
        }

        private FileStream CreateFileStream(string fileName, FileMode fileMode, FileAccess fileAccess, FileShare fileShare, int length)
        {
            return new FileStream(GetStorageFilePath(fileName), fileMode, fileAccess, fileShare, length, true);
        }
    }
}
