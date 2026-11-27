using System.Collections.Concurrent;
using AbcDumper.Bin.Serialization;
using Ellen.Database;
using Ellen.Game;
using Ellen.Gateway.Protocol;
using Nanafey.Protocol;
using ProtoBuf;
using Serilog;

namespace Ellen.Gateway;

public static class GatewayRouter
{
    private static readonly ConcurrentDictionary<CmdId, (Action<GatewaySession, NetPacket> Handler, bool RequiresLogin)> Handlers = new();
    private static readonly AbcProtoSerializer Serializer = new();

    public static void Register(CmdId command, Action<GatewaySession, NetPacket> handler, bool requiresLogin = true)
    {
        ArgumentNullException.ThrowIfNull(handler);
        if (!Handlers.TryAdd(command, (handler, requiresLogin)))
            throw new InvalidOperationException($"命令 {command} 已注册。");
    }

    public static void Register<T>(CmdId command, Action<GatewaySession, T> handler, bool requiresLogin = true) where T : class
    {
        ArgumentNullException.ThrowIfNull(handler);
        Register(command, (session, packet) => handler(session, Serializer.Deserialize<T>(packet.Body)), requiresLogin);
    }

    internal static bool CanHandle(CmdId command) => Handlers.ContainsKey(command);

    internal static void Dispatch(GatewaySession session, NetPacket packet)
    {
        if (session.IsClosed || !Handlers.TryGetValue((CmdId)packet.CmdId, out var endpoint)) return;
        try
        {
            if (!endpoint.RequiresLogin)
            {
                endpoint.Handler(session, packet);
                return;
            }
            var player = session.Player ?? throw new PlayerActionException(1, "会话未认证。");
            lock (player.SyncRoot)
            {
                if (session.IsClosed) return;
                if (!session.IsLoggedIn || !ReferenceEquals(player.Session, session))
                    throw new PlayerActionException(1, "会话未登录或已被替换。");
                endpoint.Handler(session, packet);
            }
        }
        catch (Exception exception) when (exception is PlayerActionException or AccountIdentityException or ProtoException or InvalidDataException)
        {
            Log.Debug("拒绝命令 {CommandId} ({Error})", packet.CmdId, exception.GetType().Name);
        }
        catch (Exception exception)
        {
            Log.Error(exception, "处理 NexusAnima 命令 {CommandId} 失败", packet.CmdId);
            session.Close(2);
        }
    }
}
