using System.Security.Cryptography;
using Ellen.Security;

namespace Ellen.Http;

internal static class DispatchSecurity
{
    public static (string Content, string Sign) Protect(byte[] plaintext)
    {
        ArgumentNullException.ThrowIfNull(plaintext);
        using RSA client = RsaKeys.CreateDispatchClientPublicKey();
        int blockSize = (client.KeySize + 7) / 8, chunkSize = blockSize - 11;
        int blockCount = checked((plaintext.Length + chunkSize - 1) / chunkSize);
        byte[] ciphertext = new byte[checked(blockCount * blockSize)];
        for (int offset = 0, block = 0; offset < plaintext.Length; offset += chunkSize, block++)
        {
            byte[] encrypted = client.Encrypt(plaintext.AsSpan(offset, Math.Min(chunkSize, plaintext.Length - offset)), RSAEncryptionPadding.Pkcs1);
            encrypted.CopyTo(ciphertext, block * blockSize);
        }

        // 客户端先解密 content，再以服务端公钥验证原始 protobuf 的签名。
        using RSA signer = RsaKeys.CreateDispatchPrivateKey();
        byte[] signature = signer.SignData(plaintext, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return (Convert.ToBase64String(ciphertext), Convert.ToBase64String(signature));
    }
}
