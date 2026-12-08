using System.Threading.Tasks;

namespace DragonU3DSDK.Storage
{
    public interface IEncryptionProvider : IEncryptionSyncProvider, IEncryptionAsyncProvider
    {
    }

    public interface IEncryptionSyncProvider
    {
        byte[] Encrypt(byte[] data);
        byte[] Decrypt(byte[] data);
    }

    public interface IEncryptionAsyncProvider
    {
        Task<byte[]> EncryptAsync(byte[] data);
        Task<byte[]> DecryptAsync(byte[] data);
    }
}
