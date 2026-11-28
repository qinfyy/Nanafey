using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Ellen.Database;
using Nanafey.Protocol;
using Serilog;

namespace Ellen.Gateway.Handlers;

internal static class LoginHandlers
{
    internal static uint ServerTimestamp => checked((uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds());

    internal static void OnGetPlayerTokenReq(GatewaySession session, byte[] body)
    {
        var request = AbcProtoSerializer.Default.Deserialize<GetPlayerTokenReq>(body);
        if (session.Player is not null)
        {
            session.SendProto(CmdId.GetPlayerTokenRsp, new GetPlayerTokenRsp { Retcode = Retcode.RetRetryLogin });
            return;
        }
        if (request.ChannelId is 0 or > int.MaxValue || string.IsNullOrWhiteSpace(request.AccountUid) ||
            request.AccountUid.Length > 20 || string.IsNullOrEmpty(request.Token) || request.Token.Length > 1024)
        {
            session.SendProto(CmdId.GetPlayerTokenRsp, new GetPlayerTokenRsp { Retcode = Retcode.RetReqParaInvalid });
            return;
        }

        var database = GameDatabase.Instance;
        if (!database.ValidateAccountComboToken((int)request.ChannelId, request.AccountUid, request.Token))
        {
            Log.Information("网关会话 {Conv} 的 Combo 票据无效或过期", session.Conv);
            session.SendProto(CmdId.GetPlayerTokenRsp, new GetPlayerTokenRsp { Retcode = Retcode.RetAccountVerifyError });
            return;
        }

        try
        {
            var player = database.GetOrCreateByAccount((int)request.ChannelId, request.AccountUid);
            lock (player.SyncRoot)
            {
                if (session.IsClosed) return;
                session.Authenticate(player);
                session.SendProto(CmdId.GetPlayerTokenRsp, new GetPlayerTokenRsp { Retcode = Retcode.RetSucc, Uid = player.Uid });
            }
            Log.Information("网关会话 {Conv} 已认证玩家 {Uid}", session.Conv, player.Uid);
        }
        catch (AccountIdentityException)
        {
            session.SendProto(CmdId.GetPlayerTokenRsp, new GetPlayerTokenRsp { Retcode = Retcode.RetAccountVerifyError });
        }
    }

    internal static void OnPlayerLoginReq(GatewaySession session, byte[] body)
    {
        var request = AbcProtoSerializer.Default.Deserialize<PlayerLoginReq>(body);
        var player = session.Player;
        if (player is null)
        {
            session.SendProto(CmdId.PlayerLoginRsp, CreateLoginResponse(Retcode.RetAccountVerifyError));
            return;
        }
        lock (player.SyncRoot)
        {
            if (session.IsClosed) return;
            if (session.IsLoggedIn)
            {
                session.SendProto(CmdId.PlayerLoginRsp, CreateLoginResponse(Retcode.RetRetryLogin));
                return;
            }
            if (request.ChannelId != (uint)player.SaveData.ChannelId)
            {
                session.SendProto(CmdId.PlayerLoginRsp, CreateLoginResponse(Retcode.RetReqParaInvalid));
                return;
            }
            player.OnLogin();
            player.Save();
            if (!session.CompleteLogin(CreateLoginResponse(Retcode.RetSucc))) return;

            // 登录成功后客户端先等待 315。tag 7 指定冒险入口，战斗数据保持缺席。
            session.SendProto(CmdId.EnterBattleNotify, new EnterBattleNotify { EnterAdventure = true });
            Log.Information("玩家 {Uid} 已完成网关登录，冒险入口通知已入队，会话 {Conv}", player.Uid, session.Conv);
        }
    }

    // 0.75.2 先读取 tag 9 和 10，再判断普通登录应答的返回码。
    private static PlayerLoginRsp CreateLoginResponse(Retcode retcode) => new()
    {
        Retcode = retcode, ServerTimestamp = ServerTimestamp, NativeLoginData = []
    };
}
