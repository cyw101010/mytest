
namespace DragonU3DSDK.Storage
{
    public interface IEncryptionSettings
    {
        byte[] Key { get; }
        byte[] IV { get; }//InitializationVector
    }
}
