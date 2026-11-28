using System.Net;
using System.Threading.Channels;
using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Ellen.Configuration;
using Ellen.Game;
using Ellen.Gateway.Protocol;
using Ellen.Kcp;
using Nanafey.Protocol;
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
    public Player? Player { get; private set; }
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
                    var id = (CmdId)packet.CmdId;
                    string? command = Enum.GetName(id);
                    Log.Debug("接收数据包 {Command} ({CommandId})",
                        command, packet.CmdId, Conv, packet.Header.Length, packet.Body.Length);
                    if (!GatewayRouter.CanHandle(id))
                    {
                        Log.Warning("会话 {Conv} 收到未注册的数据包 {Command} ({CommandId})，正文 {BodyLength} 字节", Conv, command, packet.CmdId, packet.Body.Length);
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
        player.RequireLock();
        if (IsClosed || Player is not null) throw new PlayerActionException(1, "会话无法再次认证。");
        Player = player;
    }
    internal bool CompleteLogin(PlayerLoginRsp response)
    {
        var player = Player ?? throw new PlayerActionException(1, "会话未认证。");
        player.RequireLock();
        byte[] body = AbcProtoSerializer.Default.Serialize(response);
        GatewaySession? old;
        lock (_inputLock)
        {
            if (IsClosed) return false;
            if (IsLoggedIn) throw new PlayerActionException(1, "会话已经登录。");
            // 入队失败时保留原会话和玩家的登录状态。
            Send(CmdId.PlayerLoginRsp, body);
            old = player.Session;
            player.Session = this;
            IsLoggedIn = true;
        }
        if (old is not null && !ReferenceEquals(old, this))
        {
            Log.Debug("会话 {Conv} 替换玩家 {Uid} 的旧会话 {OldConv}", Conv, player.Uid, old.Conv);
            old.Close(1);
        }
        return true;
    }
    public void Send(CmdId command, ReadOnlySpan<byte> body, ReadOnlySpan<byte> header = default)
    {
        if (IsClosed) return;
        byte[] frame = NetPacket.Pack((ushort)command, body, header, Config.Server.MaxFrameBytes);
        lock (_inputLock)
        {
            if (IsClosed) return;
            _transport.Send(frame);
        }
        Log.Debug("发送数据包 {Command} ({CommandId})",
            Enum.GetName(command), (ushort)command, Conv, header.Length, body.Length);
    }
    public void SendProto(CmdId command, object body) => Send(command, AbcProtoSerializer.Default.Serialize(body).AsSpan());
    public void Close(uint reason = 0)
    {
        lock (_inputLock)
        {
            if (Interlocked.Exchange(ref _closed, 1) != 0) return;
            _requests.Writer.TryComplete(); _transport.Dispose(); _input.Dispose();
        }
        Log.Debug("关闭会话 {Conv}，原因 {Reason}", Conv, reason);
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
                    GatewayRouter.Dispatch(this, packet);
                }
                finally
                {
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
            IsLoggedIn = false; Player = null; _onClosed(this);
        }
    }
}
