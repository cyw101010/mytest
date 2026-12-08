using System.IO;
using UnityEngine;
using YooAsset;

namespace DragonPlus.Asset
{
    public class CustomStream : FileStream
    {
        byte key1;
        byte key2;
        byte add1;
        byte add2;

        public CustomStream(string path, FileMode mode) : base(path, mode)
        {
            SetKey(base.Length);
        }

        public CustomStream(string path, FileMode mode, FileAccess access, FileShare share) : base(path, mode, access, share)
        {
            SetKey(base.Length);
        }

        public void SetKey(long value)
        {
            string secret = AssetConfigController.Instance.EnhancedEncryptionSecret;
            key1 = (byte)((value * 2673 + 29171) % ((secret[0] + secret[1]) % 200) + (secret[2] + secret[3]) % 56);
            key2 = (byte)((value * 8372 + 32913) % ((secret[4] + secret[5]) % 190) + (secret[6] + secret[7]) % 66);
            add1 = (byte)((value * 1292 + 93812) % ((secret[8] + secret[9]) % 180) + (secret[10] + secret[11]) % 76);
            add2 = (byte)((value * 8921 + 59171) % ((secret[12] + secret[13]) % 160) + (secret[14] + secret[15]) % 96);
        }

        public int ReadRaw(byte[] array, int offset, int count)
        {
            return base.Read(array, offset, count);
        }

        public void Encrypt(byte[] array, int offset, int count)
        {
            for (int i = offset; i < count; i++)
            {
                array[i] = (byte)((((array[i] - add2) ^ key2) - add1) ^ key1);
            }
        }

        public void Decrypt(byte[] array, int offset, int count)
        {
            for (int i = offset; i < count; i++)
            {
                array[i] = (byte)((((array[i] ^ key1) + add1) ^ key2) + add2);
            }
        }

        public override int Read(byte[] array, int offset, int count)
        {
            count = base.Read(array, offset, count);
            Decrypt(array, offset, count);
            return count;
        }

        public override void Write(byte[] array, int offset, int count)
        {
            Encrypt(array, offset, count);
            base.Write(array, offset, count);
        }
    }

    public class FileStreamEncryption : IEncryptionServices
    {
        public EncryptResult Encrypt(EncryptFileInfo fileInfo)
        {
            using (CustomStream stream = new CustomStream(fileInfo.FilePath, FileMode.Open))
            {
                var bytes = new byte[stream.Length];
                stream.ReadRaw(bytes, 0, bytes.Length);
                stream.Encrypt(bytes, 0, bytes.Length);

                return new EncryptResult
                {
                    Encrypted = true,
                    EncryptedData = bytes,
                };
            }
        }
    }

    public class FileStreamDecryption : IDecryptionServices
    {
        public AssetBundle LoadAssetBundle(DecryptFileInfo fileInfo, out Stream managedStream)
        {
            CustomStream stream = new CustomStream(fileInfo.FileLoadPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            managedStream = stream;
            return AssetBundle.LoadFromStream(stream, fileInfo.ConentCRC, 1024);
        }

        public AssetBundleCreateRequest LoadAssetBundleAsync(DecryptFileInfo fileInfo, out Stream managedStream)
        {
            CustomStream stream = new CustomStream(fileInfo.FileLoadPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            managedStream = stream;
            return AssetBundle.LoadFromStreamAsync(stream, fileInfo.ConentCRC, 1024);
        }
    }
}