using System.Buffers.Binary;
using Google.Protobuf;

namespace Ellen.Gateway.Protocol;

public sealed record NetPacket(ushort CmdId, byte[] Header, byte[] Body)
{
    public const uint HeadMagic = 0x9d74c714;
    public const uint TailMagic = 0xd7a152c8;
    public const int PrefixSize = 12;
    public const int MinimumSize = 16;
    public static int GetFrameLength(ReadOnlySpan<byte> prefix, int maximum)
    {
        if (prefix.Length < PrefixSize || BinaryPrimitives.ReadUInt32BigEndian(prefix) != HeadMagic) throw new InvalidDataException("游戏包头无效。");
        long length = MinimumSize + (long)BinaryPrimitives.ReadUInt16BigEndian(prefix[6..]) + BinaryPrimitives.ReadUInt32BigEndian(prefix[8..]);
        if (length > maximum) throw new InvalidDataException("游戏包长度超过限制。");
        return checked((int)length);
    }
    public static NetPacket Parse(byte[] frame, int maximum)
    {
        if (frame.Length < MinimumSize || GetFrameLength(frame, maximum) != frame.Length ||
            BinaryPrimitives.ReadUInt32BigEndian(frame.AsSpan(frame.Length - 4)) != TailMagic) throw new InvalidDataException("游戏包长度或尾部无效。");
        int headerSize = BinaryPrimitives.ReadUInt16BigEndian(frame.AsSpan(6));
        return new(BinaryPrimitives.ReadUInt16BigEndian(frame.AsSpan(4)), frame.AsSpan(PrefixSize, headerSize).ToArray(),
            frame.AsSpan(PrefixSize + headerSize, frame.Length - MinimumSize - headerSize).ToArray());
    }
    public static byte[] Pack(ushort command, IMessage message, ReadOnlySpan<byte> header, int maximum)
    {
        byte[] body = message.ToByteArray();
        int length = checked(MinimumSize + header.Length + body.Length);
        if (header.Length > ushort.MaxValue || length > maximum) throw new InvalidDataException("游戏包长度超过限制。");
        byte[] frame = new byte[length];
        BinaryPrimitives.WriteUInt32BigEndian(frame, HeadMagic); BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(4), command);
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(6), (ushort)header.Length); BinaryPrimitives.WriteUInt32BigEndian(frame.AsSpan(8), (uint)body.Length);
        header.CopyTo(frame.AsSpan(PrefixSize)); body.CopyTo(frame, PrefixSize + header.Length);
        BinaryPrimitives.WriteUInt32BigEndian(frame.AsSpan(length - 4), TailMagic);
        return frame;
    }
}
