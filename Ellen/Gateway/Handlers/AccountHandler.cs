using Ellen.Configuration;
using Ellen.Database;
using Ellen.Game;
using Ellen.Proto;
using Google.Protobuf;
using Serilog;

namespace Ellen.Gateway.Handlers;

public static class AccountHandler
{
    public static void OnPlayerGetTokenCsReq(GatewaySession session, byte[] bytes)
    {
        var request = PlayerGetTokenCsReq.Parser.ParseFrom(bytes);
        if (session.IsLoggedIn || request.ChannelId > int.MaxValue ||
            !GameDatabase.Instance.ValidateAccountComboToken((int)request.ChannelId, request.AccountUid, request.Token))
            throw new PlayerActionException(1, "Combo 令牌无效。");
        var player = GameDatabase.Instance.GetOrCreateByAccount((int)request.ChannelId, request.AccountUid);
        if (request.Uid != 0 && request.Uid != player.Uid) throw new PlayerActionException(1, "玩家身份不匹配。");
        session.Authenticate(player); session.Send(CmdIds.PlayerGetTokenScRsp, new PlayerGetTokenScRsp { Uid = player.Uid });
    }
    public static void OnPlayerLoginCsReq(GatewaySession session, byte[] bytes)
    {
        var request = PlayerLoginCsReq.Parser.ParseFrom(bytes);
        var player = session.Player ?? throw new PlayerActionException(1, "请先取得玩家令牌。");
        lock (player.SyncRoot)
        {
            if (session.IsLoggedIn || session.IsClosed || request.ChannelId != player.SaveData.ChannelId) throw new PlayerActionException(1, "登录会话或渠道无效。");
            player.Save(); byte[] snapshot = SaveFile.Serializer.Serialize(player.SaveData);
            try { player.Profile.SetLanguage((uint)request.LanguageType); player.OnLogin(); player.Save(); }
            catch { player.Restore(SaveFile.Serializer.DeserializeExact<PlayerSaveData>(snapshot)); throw; }
            session.Login();
            player.Send(CmdIds.StaminaInfoScNotify, new StaminaInfoScNotify { Stamina = player.SaveData.Profile.Stamina, NextRecoverTime = player.SaveData.Profile.LastStaminaRecover + 360 });
            Log.Information("玩家 {Uid} 已登录，等待场景加载", player.Uid);
            session.Send(CmdIds.PlayerLoginScRsp, new PlayerLoginScRsp { BasicInfo = player.Profile.ToProto(), Stamina = player.SaveData.Profile.Stamina, LoginRandom = request.LoginRandom,
                ServerTimestampMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                CurTimezone = (int)TimeZoneInfo.FindSystemTimeZoneById(Config.Server.TimeZone).GetUtcOffset(DateTimeOffset.UtcNow).TotalHours });
        }
    }
    public static void OnPlayerLoginFinishCsReq(GatewaySession session, byte[] bytes)
    {
        PlayerLoginFinishCsReq.Parser.ParseFrom(bytes);
        if (!session.IsLoginFinished)
        {
            var player = session.Player!;
            player.Send(CmdIds.ContentPackageSyncDataScNotify, new ContentPackageSyncDataScNotify { Data = player.Missions.ContentPackages() });
            FinishedMissionScNotify missions = new();
            missions.FinishedMainMissionIdList.Add(player.Missions.FinishedMainMissions());
            player.Send(CmdIds.FinishedMissionScNotify, missions); session.IsLoginFinished = true;
            Log.Information("玩家 {Uid} 已完成登录，场景入口 {EntryId}", player.Uid, player.SaveData.Scene.EntryId);
        }
        session.Send(CmdIds.PlayerLoginFinishScRsp, new PlayerLoginFinishScRsp());
    }
    public static void OnPlayerHeartBeatCsReq(GatewaySession session, byte[] bytes)
    {
        var request = PlayerHeartBeatCsReq.Parser.ParseFrom(bytes);
        session.Send(CmdIds.PlayerHeartBeatScRsp, new PlayerHeartBeatScRsp { ClientTimeMs = request.ClientTimeMs, ServerTimeMs = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() });
    }
    public static void OnSyncClientResVersionCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SyncClientResVersionCsReq.Parser.ParseFrom(bytes);
        session.Send(CmdIds.SyncClientResVersionScRsp, new SyncClientResVersionScRsp { ClientResVersion = request.ClientResVersion });
    }
}
