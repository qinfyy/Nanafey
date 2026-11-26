using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using Ellen.Configuration;
using Ellen.Database;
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
                if (datagram.Length == 20)
                {
                    try { if (HandleOperation(datagram, remote)) continue; }
                    catch (SocketException exception) { Log.Debug(exception, "UDP 握手输出失败"); continue; }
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
    private bool HandleOperation(byte[] bytes, IPEndPoint remote)
    {
        uint head = BinaryPrimitives.ReadUInt32BigEndian(bytes), tail = BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(16));
        uint conv = BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(4)), token = BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(8));
        uint data = BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(12));
        if (head == 0x194 && tail == 0x19419494)
        {
            if (_sessions.TryGetValue(conv, out var old) && old.Token == token && old.RemoteAddress.Equals(remote)) old.Close(data);
            return true;
        }
        if (head != 0xff || tail != 0xffffffff) return false;
        foreach (var endpoint in _endpoints.Where(item => item.Value.IsClosed).Select(item => item.Key).ToArray()) _endpoints.Remove(endpoint);
        if (_endpoints.TryGetValue(remote, out var existing))
        {
            if (!existing.IsClosed && existing.HandshakeData == data) { SendOperation(remote, 0x145, existing.Conv, existing.Token, data, 0x14514545); return true; }
            existing.Close(1); _endpoints.Remove(remote);
        }
        if (_sessions.Count >= Config.Server.MaxSessions) return true;
        do { conv = RandomId(); } while (_sessions.ContainsKey(conv));
        token = RandomId(); uint assignedConv = conv, assignedToken = token;
        GatewaySession session = new(conv, token, data, remote,
            (output, count) => _socket!.SendTo(output.AsSpan(0, count), SocketFlags.None, remote),
            reason => SendOperation(remote, 0x194, assignedConv, assignedToken, reason, 0x19419494),
            closed => _sessions.TryRemove(closed.Conv, out _));
        if (!_sessions.TryAdd(conv, session)) { session.Close(); return true; }
        _endpoints[remote] = session; session.Start();
        SendOperation(remote, 0x145, conv, token, data, 0x14514545); return true;
    }
    private void SendOperation(IPEndPoint remote, uint head, uint conv, uint token, uint data, uint tail)
    {
        Span<byte> bytes = stackalloc byte[20];
        BinaryPrimitives.WriteUInt32BigEndian(bytes, head); BinaryPrimitives.WriteUInt32BigEndian(bytes[4..], conv);
        BinaryPrimitives.WriteUInt32BigEndian(bytes[8..], token); BinaryPrimitives.WriteUInt32BigEndian(bytes[12..], data);
        BinaryPrimitives.WriteUInt32BigEndian(bytes[16..], tail); _socket?.SendTo(bytes, SocketFlags.None, remote);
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
