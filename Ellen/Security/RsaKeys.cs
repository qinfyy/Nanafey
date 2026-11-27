using System.Security.Cryptography;

namespace Ellen.Security;

internal static class RsaKeys
{
    public static RSA CreateSdkPrivateKey() => LoadPrivateKey("Sdk");
    public static RSA CreateDispatchPrivateKey() => LoadPrivateKey("Dispatch");

    public static RSA CreateDispatchClientPublicKey()
    {
        using RSA key = LoadPrivateKey("DispatchClient");
        return RSA.Create(key.ExportParameters(false));
    }

    private static RSA LoadPrivateKey(string name)
    {
        using Stream resource = typeof(RsaKeys).Assembly.GetManifestResourceStream("Nanafey.Keys." + name + "PrivateKey")
            ?? throw new InvalidOperationException($"RSA 私钥资源 {name} 不存在。");
        using StreamReader reader = new(resource);
        RSA rsa = RSA.Create();
        try
        {
            rsa.FromXmlString(reader.ReadToEnd());
            return rsa;
        }
        catch
        {
            rsa.Dispose();
            throw;
        }
    }
}
