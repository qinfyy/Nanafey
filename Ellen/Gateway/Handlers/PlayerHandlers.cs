using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Nanafey.Protocol;

namespace Ellen.Gateway.Handlers;

internal static class PlayerHandlers
{
    internal static void OnPlayerHeartBeatReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<PlayerHeartBeatReq>(body);
        SendHeartBeat(session);
    }

    internal static void OnConnectionReportReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<ConnectionReportReq>(body);
        // 0.75.2 的连接收包循环收到心跳应答后会减少待确认的连接报告计数。
        SendHeartBeat(session);
    }

    private static void SendHeartBeat(GatewaySession session) => session.SendProto(CmdId.PlayerHeartBeatRsp,
        new PlayerHeartBeatRsp { Retcode = Retcode.RetSucc, ServerTimestamp = LoginHandlers.ServerTimestamp });

    internal static void OnPlayerGetBasicInfoReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<PlayerGetBasicInfoReq>(body);
        session.SendProto(CmdId.PlayerGetBasicInfoRsp, new PlayerGetBasicInfoRsp { Retcode = Retcode.RetSucc, PlayerBasicInfo = session.Player!.Basic.BuildInfo() });
    }

    internal static void OnSetNicknameReq(GatewaySession session, byte[] body)
    {
        var request = AbcProtoSerializer.Default.Deserialize<SetNicknameReq>(body);
        var player = session.Player!;
        Retcode retcode = player.Basic.SetNickname(request.Nickname, out bool changed);
        if (changed) player.Save();
        session.SendProto(CmdId.SetNicknameRsp, new SetNicknameRsp { Retcode = retcode });
        if (changed) session.SendProto(CmdId.PlayerSyncNotify, new PlayerSyncNotify { PlayerBasicInfoSync = player.Basic.BuildInfo() });
    }
}
