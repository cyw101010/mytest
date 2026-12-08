using System.Threading.Tasks;
using System.Text;

namespace DragonU3DSDK.Storage
{
    public static class StorageExtensions
    {
        public static string FromBytes(this byte[] bytes)
        {
            return Encoding.UTF8.GetString(bytes);
        }

        public static byte[] ToBytes(this string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }

        public static Task<byte[]> SerializeSimilarAsync<T>(this ISerializationProviderSync provider, T data)
        {
            return Task.FromResult(provider.Serialize(data));
        }

        public static Task<T> DeserializeSimilarAsync<T>(this ISerializationProviderSync provider, byte[] data)
        {
            return Task.FromResult(provider.Deserialize<T>(data));
        }

        public static Task<string> DeserializeReturnJsonStringSimilarAsync(this ISerializationProviderSync provider, byte[] data)
        {
            return Task.FromResult(provider.DeserializeReturnJsonString(data));
        }

        public static Task<byte[]> ReadSimilarAsync(this IFileProviderSync provider, string fileName)
        {
            return Task.FromResult(provider.Read(fileName));
        }

        public static Task WriteSimilarAsync(this IFileProviderSync provider, byte[] output, string fileName)
        {
            provider.Write(output, fileName);
            return Task.CompletedTask;
        }
    }
}
