using System;
using System.Threading.Tasks;

namespace DragonU3DSDK.Storage
{
    public class LocalStorage : ISaveProvider
    {
        private readonly ISerializationProvider m_SerializationProvider;
        private readonly IFileProvider m_FileProvider;

        public LocalStorage(ISerializationProvider storageSerialization, IFileProvider storageFile)
        {
            m_SerializationProvider = storageSerialization ?? throw new ArgumentNullException(nameof(storageSerialization));
            m_FileProvider = storageFile ?? throw new ArgumentNullException(nameof(storageFile));
        }

        public bool DeleteStorageFile(string fileName)
        {
            return m_FileProvider.DeleteStorageFile(fileName);
        }

        public string GetStorageFilePath(string fileName)
        {
            return m_FileProvider.GetStorageFilePath(fileName);
        }

        public bool IsStorageFileExists(string fileName)
        {
            return m_FileProvider.IsStorageFileExists(fileName);
        }

        public T Load<T>(string fileName)
        {
            return m_SerializationProvider.Deserialize<T>(m_FileProvider.Read(GetStorageFilePath(fileName)));
        }

        public string Load(string fileName)
        {
            return m_SerializationProvider.DeserializeReturnJsonString(m_FileProvider.Read(GetStorageFilePath(fileName)));
        }

        public Task<T> LoadAsync<T>(string fileName)
        {
            return m_FileProvider.ReadAsync(GetStorageFilePath(fileName))
                .ContinueWith(task => m_SerializationProvider.DeserializeAsync<T>(task.Result))
                .Unwrap();
        }

        public void Save<T>(T data, string fileName)
        {
            m_FileProvider.Write(m_SerializationProvider.Serialize(data), GetStorageFilePath(fileName));
        }

        public Task SaveAsync<T>(T data, string fileName)
        {
            return m_SerializationProvider.SerializeAsync(data).ContinueWith(task => m_FileProvider.WriteAsync(task.Result, GetStorageFilePath(fileName)));
        }
    }
}
