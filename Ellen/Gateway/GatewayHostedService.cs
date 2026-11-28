using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using Ellen.Configuration;
using Ellen.Database;
using Ellen.Gateway.Protocol;
using Serilog;

namespace Ellen.Gateway;

public sealed class GatewayHostedService : BackgroundService
{
    private readonly ConcurrentDictionary<uint, GatewaySession> _sessions = new();
    private readonly Dictionary<IPEndPoint, GatewaySession> _endpoints = [];
    private Socket? _socket;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using Socket socket = new(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        socket.ReceiveBufferSize = 4 * 1024 * 1024; socket.SendBufferSize = 4 * 1024 * 1024;
        _socket = socket; socket.Bind(new IPEndPoint(IPAddress.Any, Config.Server.GamePort));
        Log.Information("KCP 网关监听 UDP {Port}", Config.Server.GamePort);
        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        Task updates = UpdateSessions(lifetime.Token);
        Task saves = SavePlayersPeriodically(lifetime.Token);
        byte[] buffer = new byte[65535];
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                SocketReceiveFromResult received;
                try { received = await socket.ReceiveFromAsync(buffer.AsMemory(), SocketFlags.None, new IPEndPoint(IPAddress.Any, 0), stoppingToken); }
                catch (SocketException exception) when (exception.SocketErrorCode == SocketError.ConnectionReset) { continue; }
                var remote = (IPEndPoint)received.RemoteEndPoint;
                byte[] datagram = buffer.AsSpan(0, received.ReceivedBytes).ToArray();
                if (datagram.Length == KcpControlPacket.Size)
                {
                    try
                    {
                        if (KcpControlPacket.TryRead(datagram, out var operation)) HandleOperation(operation, remote);
                        else Log.Debug("忽略来自 {Remote} 的畸形 KCP 控制包", remote);
                    }
                    catch (SocketException exception) { Log.Warning(exception, "UDP 握手输出失败"); }
                    continue;
                }
                if (datagram.Length < 28) continue;
                uint conv = BinaryPrimitives.ReadUInt32LittleEndian(datagram);
                if (!_sessions.TryGetValue(conv, out var session)) continue;
                try { session.Input(datagram, remote); }
                catch (Exception exception) { Log.Warning(exception, "拒绝会话 {Conv} 的 KCP 数据", conv); session.Close(2); }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        finally
        {
            lifetime.Cancel();
            try { await Task.WhenAll(updates, saves); } catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
            var sessions = _sessions.Values.ToArray();
            foreach (var session in sessions) session.Close();
            await Task.WhenAll(sessions.Select(session => session.Completion));
            SavePlayers(); _socket = null;
        }
    }
    private void HandleOperation(KcpControlPacket operation, IPEndPoint remote)
    {
        uint data = operation.Data;
        if (operation.Head == KcpControlPacket.Disconnect)
        {
            if (_sessions.TryGetValue(operation.Conv, out var old) && old.Token == operation.Token && old.RemoteAddress.Equals(remote))
            {
                Log.Information("客户端关闭 KCP 会话 {Conv}，原因 {Reason}", old.Conv, data);
                old.Close(data);
            }
            return;
        }
        if (operation.Head != KcpControlPacket.Connect) return;
        if (!operation.IsInitialConnect)
        {
            Log.Debug("拒绝来自 {Remote} 的非初始 KCP 握手：Conv={Conv:X8}，Token={Token:X8}，Data={Data:X8}",
                remote, operation.Conv, operation.Token, data);
            return;
        }
        Log.Information("收到来自 {Remote} 的 KCP 握手", remote);
        foreach (var endpoint in _endpoints.Where(item => item.Value.IsClosed).Select(item => item.Key).ToArray()) _endpoints.Remove(endpoint);
        if (_endpoints.TryGetValue(remote, out var existing))
        {
            if (!existing.IsClosed && existing.HandshakeData == data)
            {
                SendOperation(remote, new(KcpControlPacket.Connected, existing.Conv, existing.Token, data));
                return;
            }
            existing.Close(1); _endpoints.Remove(remote);
        }
        if (_sessions.Count >= Config.Server.MaxSessions) { Log.Warning("KCP 会话数达到上限，拒绝 {Remote}", remote); return; }
        uint conv, token;
        do { conv = RandomId(); } while (_sessions.ContainsKey(conv));
        token = RandomId(); uint assignedConv = conv, assignedToken = token;
        GatewaySession session = new(conv, token, data, remote,
            (output, count) => _socket!.SendTo(output.AsSpan(0, count), SocketFlags.None, remote),
            reason => SendOperation(remote, new(KcpControlPacket.Disconnect, assignedConv, assignedToken, reason)),
            closed =>
            {
                _sessions.TryRemove(closed.Conv, out _);
                Log.Information("KCP 会话 {Conv} 已清理", closed.Conv);
            });
        if (!_sessions.TryAdd(conv, session)) { session.Close(); return; }
        _endpoints[remote] = session; session.Start();
        SendOperation(remote, new(KcpControlPacket.Connected, conv, token, data));
        Log.Information("KCP 握手已响应 {Remote}，会话 {Conv}", remote, conv);
    }
    private void SendOperation(IPEndPoint remote, KcpControlPacket operation)
    {
        Span<byte> bytes = stackalloc byte[KcpControlPacket.Size];
        operation.Write(bytes);
        _socket?.SendTo(bytes, SocketFlags.None, remote);
    }
    private async Task UpdateSessions(CancellationToken cancellation)
    {
        using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(Config.Server.KcpIntervalMs));
        while (await timer.WaitForNextTickAsync(cancellation))
        {
            long now = Environment.TickCount64;
            foreach (var session in _sessions.Values)
            {
                try
                {
                    if (now - session.LastActivity > Config.Server.IdleTimeoutSeconds * 1000L) session.Close();
                    else session.Update();
                }
                catch (Exception exception) { Log.Warning(exception, "KCP 会话 {Conv} 更新失败", session.Conv); session.Close(2); }
            }
        }
    }
    private static async Task SavePlayersPeriodically(CancellationToken cancellation)
    {
        using PeriodicTimer timer = new(TimeSpan.FromSeconds(Config.Server.SaveIntervalSeconds));
        while (await timer.WaitForNextTickAsync(cancellation)) SavePlayers();
    }
    private static void SavePlayers()
    {
        foreach (var player in GameDatabase.Instance.GetLoadedPlayers())
            lock (player.SyncRoot)
                try { player.Save(); } catch (Exception exception) { Log.Error(exception, "玩家 {Uid} 存盘失败", player.Uid); }
    }
    private static uint RandomId()
    {
        Span<byte> bytes = stackalloc byte[4]; uint id;
        do { RandomNumberGenerator.Fill(bytes); id = BinaryPrimitives.ReadUInt32LittleEndian(bytes); } while (id == 0);
        return id;
    }
}
