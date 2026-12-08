using System.Threading.Tasks;
using System;

namespace DragonU3DSDK.Storage
{
    public class NewtonsoftSerializationAndAesEncryption : ISerializationProvider
    {
        private readonly ISerializationProvider m_SerializationProvider;
        private readonly IEncryptionProvider m_EncryptionProvider;

        public NewtonsoftSerializationAndAesEncryption(ISerializationProvider serializationProvider, IEncryptionProvider encryptionProvider)
        {
            m_SerializationProvider = serializationProvider ?? throw new ArgumentNullException(nameof(serializationProvider));
            m_EncryptionProvider = encryptionProvider ?? throw new ArgumentNullException(nameof(encryptionProvider));
        }

        public T Deserialize<T>(byte[] data)
        {
            return m_SerializationProvider.Deserialize<T>(m_EncryptionProvider.Decrypt(data));
        }

        Task<T> ISerializationProviderAsync.DeserializeAsync<T>(byte[] data)
        {
            return m_EncryptionProvider.DecryptAsync(data)
                .ContinueWith(task => m_SerializationProvider.DeserializeAsync<T>(task.Result))
                .Unwrap();
        }

        public byte[] Serialize<T>(T data)
        {
            return m_EncryptionProvider.Encrypt(m_SerializationProvider.Serialize(data));
        }

        Task<byte[]> ISerializationProviderAsync.SerializeAsync<T>(T data)
        {
            return m_SerializationProvider.SerializeAsync(data)
                .ContinueWith(task => m_EncryptionProvider.EncryptAsync(task.Result))
                .Unwrap();
        }

        public string DeserializeReturnJsonString(byte[] data)
        {
            return m_SerializationProvider.DeserializeReturnJsonString(m_EncryptionProvider.Decrypt(data));
        }

        public Task<string> DeserializeReturnJsonStringAsync(byte[] data)
        {
            return m_SerializationProvider.DeserializeReturnJsonStringAsync(m_EncryptionProvider.Decrypt(data));
        }
    }
}
