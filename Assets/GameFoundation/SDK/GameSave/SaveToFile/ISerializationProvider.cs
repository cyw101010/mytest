using System.Threading.Tasks;

namespace DragonU3DSDK.Storage
{
    public interface ISerializationProvider : ISerializationProviderSync, ISerializationProviderAsync
    {
    }

    public interface ISerializationProviderSync
    {
        byte[] Serialize<T>(T data);
        T Deserialize<T>(byte[] data);
        string DeserializeReturnJsonString(byte[] data);
    }

    public interface ISerializationProviderAsync
    {
        Task<byte[]> SerializeAsync<T>(T data);
        Task<T> DeserializeAsync<T>(byte[] data);
        Task<string> DeserializeReturnJsonStringAsync(byte[] data);
    }
}
