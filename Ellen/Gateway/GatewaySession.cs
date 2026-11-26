using System.Net;
using System.Threading.Channels;
using Ellen.Configuration;
using Ellen.Game;
using Ellen.Gateway.Protocol;
using Ellen.Kcp;
using Ellen.Proto;
using Google.Protobuf;
using Serilog;

namespace Ellen.Gateway;

public sealed class GatewaySession
{
    private readonly object _inputLock = new();
    private readonly UDPSession _transport;
    private readonly ByteBuffer _input;
    private readonly Channel<NetPacket> _requests;
    private readonly Action<GatewaySession> _onClosed;
    private readonly Action<uint> _disconnect;
    private int _closed;
    private long _pendingBytes;
    public uint Conv => _transport.Conv;
    public uint Token => _transport.Token;
    public IPEndPoint RemoteAddress => _transport.RemoteAddress;
    public uint HandshakeData { get; }
    public long LastActivity => _transport.LastActivity;
    public bool IsClosed => Volatile.Read(ref _closed) != 0;
    public bool IsLoggedIn { get; private set; }
    public bool IsLoginFinished { get; internal set; }
    public Player? Player { get; private set; }
    public byte[] RequestHead { get; private set; } = [];
    public Task Completion { get; private set; } = Task.CompletedTask;
    internal GatewaySession(uint conv, uint token, uint data, IPEndPoint remote, Action<byte[], int> output,
        Action<uint> disconnect, Action<GatewaySession> onClosed)
    {
        HandshakeData = data; _disconnect = disconnect; _onClosed = onClosed;
        var options = Config.Server;
        _transport = new(conv, token, remote, output, options.MaxFrameBytes, options.KcpIntervalMs, options.KcpMtu, options.KcpWindow, options.MaxPendingBytes);
        _input = ByteBuffer.Allocate(4096, true, options.MaxFrameBytes);
        // 登录会突发数百个小包；限制总字节数，不以小包数量切断正常连接。
        _requests = Channel.CreateUnbounded<NetPacket>(new UnboundedChannelOptions
        { SingleReader = true, SingleWriter = true, AllowSynchronousContinuations = false });
    }
    internal void Start() => Completion = Task.Run(ProcessRequests);
    internal void Input(byte[] bytes, IPEndPoint remote)
    {
        lock (_inputLock)
        {
            if (IsClosed) return;
            foreach (var message in _transport.Input(bytes, remote))
            {
                // Stream 模式不保证 KCP 消息与游戏帧一一对应；逐段填充，避免多帧合计突破单帧限额。
                int offset = 0;
                while (offset < message.Length)
                {
                    int target = _input.ReadableBytes < NetPacket.PrefixSize ? NetPacket.PrefixSize
                        : NetPacket.GetFrameLength(_input.ReadableSpan, Config.Server.MaxFrameBytes);
                    int count = Math.Min(target - _input.ReadableBytes, message.Length - offset);
                    _input.WriteBytes(message.AsSpan(offset, count)); offset += count;
                    if (_input.ReadableBytes < NetPacket.PrefixSize) continue;
                    int length = NetPacket.GetFrameLength(_input.ReadableSpan, Config.Server.MaxFrameBytes);
                    if (_input.ReadableBytes < length) continue;
                    var packet = NetPacket.Parse(_input.ReadBytes(length), Config.Server.MaxFrameBytes);
                    Log.Information("接收数据包 {Command} ({CommandId})", (CmdIds)packet.CmdId, packet.CmdId);
                    if (!GatewayRouter.CanHandle(packet.CmdId))
                    {
                        Log.Debug("忽略未处理的数据包 {Command} ({CommandId})", (CmdIds)packet.CmdId, packet.CmdId);
                        continue;
                    }
                    if (Interlocked.Add(ref _pendingBytes, length) > Config.Server.MaxPendingBytes)
                    {
                        Interlocked.Add(ref _pendingBytes, -length);
                        throw new IOException("请求队列超过字节限制。");
                    }
                    if (!_requests.Writer.TryWrite(packet)) { Interlocked.Add(ref _pendingBytes, -length); return; }
                }
            }
        }
    }
    internal void Update()
    {
        bool dead;
        lock (_inputLock) { if (IsClosed) return; _transport.Update(); dead = _transport.IsDead; }
        if (dead) Close(2);
    }
    public void Authenticate(Player player)
    {
        if (IsClosed || IsLoggedIn) throw new PlayerActionException(1, "会话无法再次认证。");
        Player = player;
    }
    internal void Login()
    {
        var player = Player ?? throw new PlayerActionException(1, "会话未认证。");
        player.RequireLock();
        if (IsClosed) throw new IOException("登录连接已断开。");
        var old = player.Session; player.Session = this; IsLoggedIn = true;
        if (old is not null && !ReferenceEquals(old, this)) old.Close(1);
    }
    public void Send(CmdIds command, IMessage message, ReadOnlySpan<byte> header = default)
    {
        if (IsClosed) return;
        if (header.IsEmpty && message.Descriptor.Name.EndsWith("ScRsp", StringComparison.Ordinal)) header = RequestHead;
        byte[] frame = NetPacket.Pack((ushort)command, message, header, Config.Server.MaxFrameBytes);
        lock (_inputLock)
        {
            if (IsClosed) return;
            _transport.Send(frame);
        }
        Log.Information("发送数据包 {Command} ({CommandId})", command, (int)command);
    }
    public void Close(uint reason = 0)
    {
        lock (_inputLock)
        {
            if (Interlocked.Exchange(ref _closed, 1) != 0) return;
            _requests.Writer.TryComplete(); _transport.Dispose(); _input.Dispose();
        }
        try { _disconnect(reason); } catch (Exception exception) { Log.Debug(exception, "发送断线通知失败"); }
    }
    private async Task ProcessRequests()
    {
        try
        {
            await foreach (var packet in _requests.Reader.ReadAllAsync())
            {
                if (IsClosed) break;
                try
                {
                    RequestHead = packet.Header;
                    GatewayRouter.Dispatch(this, packet.CmdId, packet.Body);
                }
                finally
                {
                    RequestHead = [];
                    Interlocked.Add(ref _pendingBytes, -(NetPacket.MinimumSize + packet.Header.Length + packet.Body.Length));
                }
            }
        }
        catch (Exception exception) { Log.Error(exception, "KCP 会话 {Conv} 处理失败", Conv); }
        finally
        {
            Close();
            while (_requests.Reader.TryRead(out _)) { }
            Interlocked.Exchange(ref _pendingBytes, 0);
            if (Player is { } player)
            {
                lock (player.SyncRoot)
                {
                    if (ReferenceEquals(player.Session, this))
                    {
                        player.Session = null;
                        try { player.Save(); } catch (Exception exception) { Log.Error(exception, "玩家 {Uid} 断线存盘失败", player.Uid); }
                    }
                }
            }
            IsLoggedIn = IsLoginFinished = false; Player = null; _onClosed(this);
        }
    }
}
