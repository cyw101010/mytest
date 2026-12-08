using System.Threading.Tasks;
namespace DragonU3DSDK.Storage
{
    public interface IFileProvider : IFileProviderSync, IFileProviderAsync
    {
    }

    public interface IFileProviderSync : IFileProviderBase
    {
        void Write(byte[] output, string fileName);
        byte[] Read(string fileName);
    }

    public interface IFileProviderAsync : IFileProviderBase
    {
        Task WriteAsync(byte[] output, string fileName);
        Task<byte[]> ReadAsync(string fileName);
    }

    public interface IFileProviderBase
    {
        bool DeleteStorageFile(string fileName);
        string GetStorageFilePath(string fileName);
        bool IsStorageFileExists(string fileName);
    }
}