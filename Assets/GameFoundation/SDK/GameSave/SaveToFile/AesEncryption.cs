using System;
using System.Threading.Tasks;

namespace DragonU3DSDK.Storage
{
    public class AesEncryption : IEncryptionProvider
    {
        private readonly IEncryptionSettings m_EncryptionSettings;

        public AesEncryption(IEncryptionSettings encryptionSettings)
        {
            m_EncryptionSettings = encryptionSettings ?? throw new ArgumentNullException(nameof(encryptionSettings));
        }

        public byte[] Decrypt(byte[] data)
        {
            return AesUtil.Decrypt(data, m_EncryptionSettings.Key, m_EncryptionSettings.IV);
        }

        public Task<byte[]> DecryptAsync(byte[] data)
        {
            return AesUtil.DecryptAsync(data, m_EncryptionSettings.Key, m_EncryptionSettings.IV);
        }

        public byte[] Encrypt(byte[] data)
        {
            return AesUtil.Encrypt(data, m_EncryptionSettings.Key, m_EncryptionSettings.IV);
        }

        public Task<byte[]> EncryptAsync(byte[] data)
        {
            return AesUtil.EncryptAsync(data, m_EncryptionSettings.Key, m_EncryptionSettings.IV);
        }
    }
}