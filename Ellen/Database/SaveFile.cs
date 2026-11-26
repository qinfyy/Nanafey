using System.Buffers.Binary;
using System.Security.Cryptography;
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Database;

internal static class SaveFile
{
    private static readonly byte[] Magic = "ELLENSAV"u8.ToArray();
    internal static readonly HsrSerializer Serializer = new();
    internal static T Read<T>(string path)
    {
        using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (file.Length is < 44 or > 32 * 1024 * 1024) throw new InvalidDataException($"存档大小无效：{path}");
        byte[] bytes = new byte[(int)file.Length]; file.ReadExactly(bytes);
        if (!bytes.AsSpan(0, 8).SequenceEqual(Magic) || BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(8)) != 1 ||
            !CryptographicOperations.FixedTimeEquals(bytes.AsSpan(12, 32), SHA256.HashData(bytes.AsSpan(44)))) throw new InvalidDataException($"存档版本或校验失败：{path}");
        return Serializer.DeserializeExact<T>(bytes.AsMemory(44));
    }
    internal static void Write<T>(string path, T value)
    {
        byte[] payload = Serializer.Serialize(value);
        if (payload.Length > 32 * 1024 * 1024 - 44) throw new InvalidDataException("存档超过大小限制。");
        byte[] header = new byte[44]; Magic.CopyTo(header, 0); BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(8), 1);
        SHA256.HashData(payload).CopyTo(header, 12);
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        try
        {
            using (FileStream file = new(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, FileOptions.WriteThrough))
            {
                file.Write(header); file.Write(payload); file.Flush(flushToDisk: true);
            }
            if (File.Exists(path)) File.Replace(temporary, path, path + ".bak");
            else File.Move(temporary, path);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}
