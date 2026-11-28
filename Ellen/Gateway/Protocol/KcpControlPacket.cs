using System.Buffers.Binary;

namespace Ellen.Gateway.Protocol;

// 原生握手发送 RVA 0x3BF200、响应读取 RVA 0x3BFCAE；控制包为大端，KCP 正文仍为小端。
internal readonly record struct KcpControlPacket(uint Head, uint Conv, uint Token, uint Data)
{
    public const int Size = 20;
    public const uint Connect = 0xFF;
    public const uint Connected = 0x145;
    public const uint Disconnect = 0x194;
    // 0.75.2 在 RVA 0x3BF39E 写入五个大端 uint32；第二项是 0xFF 占位符，不是已分配会话号。
    public bool IsInitialConnect => Head == Connect && Conv == 0xFF && Token == 0 && Data == 0xFF;

    public static bool TryRead(ReadOnlySpan<byte> bytes, out KcpControlPacket packet)
    {
        packet = default;
        if (bytes.Length != Size) return false;
        uint head = BinaryPrimitives.ReadUInt32BigEndian(bytes);
        if (Tail(head) is not { } tail || BinaryPrimitives.ReadUInt32BigEndian(bytes[16..]) != tail) return false;
        packet = new(head, BinaryPrimitives.ReadUInt32BigEndian(bytes[4..]), BinaryPrimitives.ReadUInt32BigEndian(bytes[8..]),
            BinaryPrimitives.ReadUInt32BigEndian(bytes[12..]));
        return true;
    }

    public void Write(Span<byte> bytes)
    {
        if (bytes.Length != Size) throw new ArgumentException("KCP 控制包必须是 20 字节。", nameof(bytes));
        uint tail = Tail(Head) ?? throw new InvalidOperationException("未知的 KCP 控制包类型。");
        BinaryPrimitives.WriteUInt32BigEndian(bytes, Head);
        BinaryPrimitives.WriteUInt32BigEndian(bytes[4..], Conv);
        BinaryPrimitives.WriteUInt32BigEndian(bytes[8..], Token);
        BinaryPrimitives.WriteUInt32BigEndian(bytes[12..], Data);
        BinaryPrimitives.WriteUInt32BigEndian(bytes[16..], tail);
    }

    private static uint? Tail(uint head) => head switch
    {
        Connect => 0xFFFFFFFF, Connected => 0x14514545, Disconnect => 0x19419494, _ => null
    };
}
