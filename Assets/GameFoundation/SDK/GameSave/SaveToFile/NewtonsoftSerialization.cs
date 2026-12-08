using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Text;

namespace DragonU3DSDK.Storage
{
    public class NewtonsoftSerialization : ISerializationProvider
    {
        private readonly JsonSerializerSettings m_SerializerSettings;

        public NewtonsoftSerialization(JsonSerializerSettings serializerSettings)
        {
            m_SerializerSettings = serializerSettings;
        }

        public T Deserialize<T>(byte[] data)
        {
            return JsonConvert.DeserializeObject<T>(DeserializeReturnJsonString(data));
        }

        public string DeserializeReturnJsonString(byte[] data)
        {
            return Encoding.UTF8.GetString(data);
        }

        public Task<T> DeserializeAsync<T>(byte[] data)
        {
            return this.DeserializeSimilarAsync<T>(data);
        }

        public Task<string> DeserializeReturnJsonStringAsync(byte[] data)
        {
            return this.DeserializeReturnJsonStringSimilarAsync(data);
        }

        public byte[] Serialize<T>(T data)
        {
            return Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(data, m_SerializerSettings));
        }

        public Task<byte[]> SerializeAsync<T>(T data)
        {
            return this.SerializeSimilarAsync<T>(data);
        }
    }
}
