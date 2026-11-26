using System.Buffers.Binary;
using System.Net;

namespace Ellen.Kcp;

// 使用服务端共享 UDP socket 的输出委托；会话不持有或关闭监听 socket。
public sealed class UDPSession : IDisposable
{
    private readonly object _gate = new();
    private readonly KCP _kcp;
    private readonly int _maximumMessageBytes;
    private readonly int _maximumPendingSegments;
    private bool _closed;
    public uint Conv { get; }
    public uint Token { get; }
    public IPEndPoint RemoteAddress { get; }
    public long LastActivity { get; private set; } = Environment.TickCount64;
    public bool IsDead { get { lock (_gate) return _closed || _kcp.IsDead; } }
    public UDPSession(uint conv, uint token, IPEndPoint remote, Action<byte[], int> output, int maximumMessageBytes,
        int interval = 10, int mtu = 1400, int window = 256, int maximumPendingBytes = 64 * 1024 * 1024)
    {
        if (conv == 0 || token == 0 || maximumMessageBytes < 16 || maximumPendingBytes < maximumMessageBytes) throw new ArgumentOutOfRangeException(nameof(conv));
        Conv = conv; Token = token; RemoteAddress = new(remote.Address, remote.Port);
        _maximumMessageBytes = maximumMessageBytes;
        _kcp = new(conv, token, output);
        if (_kcp.SetMtu(mtu) < 0) throw new ArgumentOutOfRangeException(nameof(mtu));
        _maximumPendingSegments = checked((int)(((long)maximumPendingBytes + _kcp.Mss - 1) / _kcp.Mss));
        _kcp.NoDelay(1, interval, 2, 1); _kcp.WndSize(window, window); _kcp.SetStreamMode(true); _kcp.Update();
    }
    public IReadOnlyList<byte[]> Input(byte[] datagram, IPEndPoint remote)
    {
        lock (_gate)
        {
            if (_closed || !RemoteAddress.Equals(remote) || datagram.Length < KCP.IKCP_OVERHEAD ||
                BinaryPrimitives.ReadUInt32LittleEndian(datagram) != Conv || BinaryPrimitives.ReadUInt32LittleEndian(datagram.AsSpan(4)) != Token) return [];
            if (_kcp.Input(datagram, 0, datagram.Length, true, true) < 0) return [];
            LastActivity = Environment.TickCount64;
            List<byte[]> messages = [];
            for (int size; (size = _kcp.PeekSize()) >= 0;)
            {
                if (size > _maximumMessageBytes) throw new InvalidDataException("KCP 消息超过限制。");
                byte[] message = new byte[size];
                if (_kcp.Recv(message, 0, size) != size) throw new InvalidDataException("KCP 消息读取不完整。");
                messages.Add(message);
            }
            return messages;
        }
    }
    public void Send(byte[] bytes)
    {
        lock (_gate)
        {
            if (_closed) return;
            if (bytes.Length > _maximumMessageBytes || _kcp.WaitSnd + (bytes.Length + _kcp.Mss - 1) / _kcp.Mss > _maximumPendingSegments)
                throw new IOException("KCP 发送队列超过限制。");
            // 库的单次 Send 限制 255 段；Stream 模式可连续写入多个块，接收端按游戏帧重组。
            int blockSize = checked((int)_kcp.Mss * 255);
            for (int offset = 0; offset < bytes.Length; offset += blockSize)
                if (_kcp.Send(bytes, offset, Math.Min(blockSize, bytes.Length - offset)) < 0) throw new IOException("KCP 发送失败。");
        }
    }
    public void Update() { lock (_gate) if (!_closed) _kcp.Update(); }
    public void Dispose() { lock (_gate) { if (_closed) return; _closed = true; _kcp.Dispose(); } }
}
