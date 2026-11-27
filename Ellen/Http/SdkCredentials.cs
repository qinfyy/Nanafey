using System.Security.Cryptography;
using System.Text;
using Ellen.Database;
using Ellen.Security;

namespace Ellen.Http;

internal static class SdkCredentials
{
    private static readonly UTF8Encoding Utf8 = new(false, true);

    public static string Decrypt(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 4096)
            throw new AccountIdentityException(-10, "SDK 登录凭据格式无效。");

        using RSA rsa = RsaKeys.CreateSdkPrivateKey();

        try
        {
            byte[] ciphertext = Convert.FromBase64String(value);
            if (ciphertext.Length != (rsa.KeySize + 7) / 8)
                throw new AccountIdentityException(-10, "SDK 登录密钥不匹配，请更新 Patch 并重启客户端。");
            byte[] plain = rsa.Decrypt(ciphertext, RSAEncryptionPadding.Pkcs1);
            try { return Utf8.GetString(plain); }
            finally { CryptographicOperations.ZeroMemory(plain); }
        }
        catch (Exception exception) when (exception is CryptographicException or FormatException or DecoderFallbackException)
        {
            throw new AccountIdentityException(-10, "SDK 登录凭据格式无效。");
        }
    }
}
