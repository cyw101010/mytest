using System.Threading.Tasks;

namespace DragonU3DSDK.Storage
{
    public interface ISaveProvider : ISaveProviderAsync, ISaveProviderSync
    {
    }

    public interface ISaveProviderSync : IFileProviderBase
    {
        void Save<T>(T data, string fileName);
        T Load<T>(string fileName);
        string Load(string fileName);
    }

    public interface ISaveProviderAsync : IFileProviderBase
    {
        Task SaveAsync<T>(T data, string fileName);
        Task<T> LoadAsync<T>(string fileName);
    }
}
