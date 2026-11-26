using Ellen.Game;
using Ellen.Proto;
using Ellen.Resources;
using Ellen.Resources.Tables;
using Google.Protobuf;

namespace Ellen.Gateway.Handlers;

public static class SceneHandler
{
    public static void OnGetCurSceneInfoCsReq(GatewaySession session, byte[] bytes)
    { GetCurSceneInfoCsReq.Parser.ParseFrom(bytes); session.Send(CmdIds.GetCurSceneInfoScRsp, new GetCurSceneInfoScRsp { Scene = session.Player!.Scene.ToProto() }); }
    public static void OnGetCurBattleInfoCsReq(GatewaySession session, byte[] bytes)
    {
        GetCurBattleInfoCsReq.Parser.ParseFrom(bytes);
        // 当前尚未建立战斗会话，按 LC 的非战斗登录状态省略 BattleInfo。
        session.Send(CmdIds.GetCurBattleInfoScRsp, new GetCurBattleInfoScRsp());
    }
    public static void OnEnterSceneCsReq(GatewaySession session, byte[] bytes)
    {
        var request = EnterSceneCsReq.Parser.ParseFrom(bytes); var player = session.Player!; var scene = player.Scene;
        if (request.MapRuntimeId != 0) scene.ValidateMap(request.MapRuntimeId);
        if (request.SceneIdentifier is not null && (request.SceneIdentifier.GameStoryLineId != 0 || request.SceneIdentifier.ContentId != 0))
            throw new PlayerActionException(1, "剧情实例入口尚未接入。");
        var entry = GameTableCatalog.Instance.GetTable<MapEntranceExcel>().GetRowById(request.EntryId)
            ?? throw new PlayerActionException(1, "场景入口不存在。");
        if (request.SceneIdentifier is not null && request.SceneIdentifier.FloorId != 0 && request.SceneIdentifier.FloorId != entry.FloorID)
            throw new PlayerActionException(1, "入口与场景 Floor 不匹配。");
        bool different = scene.Enter(request.EntryId, request.TeleportId, false);
        var current = scene.ToProto();
        player.Save();
        player.Send(CmdIds.EnterSceneByServerScNotify, new EnterSceneByServerScNotify { Scene = current, Lineup = player.Lineups.ToProto(player.Lineups.Current) });
        session.Send(CmdIds.EnterSceneScRsp, new EnterSceneScRsp { IsNotSameMap = different, IsCloseMap = request.IsCloseMap, SceneIdentifier = current.SceneIdentifier });
    }
    public static void OnSceneEntityMoveCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SceneEntityMoveCsReq.Parser.ParseFrom(bytes); session.Player!.Scene.Move(request);
        SceneEntityMoveScRsp response = new(); response.EntityMotionList.Add(request.EntityMotionList); session.Send(CmdIds.SceneEntityMoveScRsp, response);
    }
    public static void OnSceneEntityTeleportCsReq(GatewaySession session, byte[] bytes)
    {
        var request = SceneEntityTeleportCsReq.Parser.ParseFrom(bytes); var player = session.Player!;
        player.Scene.Teleport(request); player.Save();
        session.Send(CmdIds.SceneEntityTeleportScRsp, new SceneEntityTeleportScRsp { EntityMotion = request.EntityMotion, ClientPosVersion = 1 });
    }
    public static void OnInteractPropCsReq(GatewaySession session, byte[] bytes)
    {
        var request = InteractPropCsReq.Parser.ParseFrom(bytes);
        uint state = session.Player!.Scene.Interaction.Interact(request.MapRuntimeId, request.PropEntityId, request.InteractId);
        session.Send(CmdIds.InteractPropScRsp, new InteractPropScRsp { PropEntityId = request.PropEntityId, PropState = state });
    }
    public static void OnGetEnteredSceneCsReq(GatewaySession session, byte[] bytes)
    {
        GetEnteredSceneCsReq.Parser.ParseFrom(bytes); GetEnteredSceneScRsp result = new(); result.EnteredSceneInfo.Add(session.Player!.Scene.Map.Entered()); session.Send(CmdIds.GetEnteredSceneScRsp, result);
    }
    public static void OnGetUnlockTeleportCsReq(GatewaySession session, byte[] bytes)
    {
        var request = GetUnlockTeleportCsReq.Parser.ParseFrom(bytes); GetUnlockTeleportScRsp result = new();
        result.UnlockTeleportList.Add(session.Player!.Scene.Map.Teleports(request.EntryIdList)); session.Send(CmdIds.GetUnlockTeleportScRsp, result);
    }
    public static void OnGetSceneMapInfoCsReq(GatewaySession session, byte[] bytes)
    {
        var request = GetSceneMapInfoCsReq.Parser.ParseFrom(bytes); GetSceneMapInfoScRsp result = new();
        foreach (var scene in request.SceneIdentifiers)
        {
            var map = scene.GameStoryLineId != 0 || scene.ContentId != 0
                ? new SceneMapInfo { FloorId = scene.FloorId, SceneIdentifier = scene.Clone(), Retcode = 1 }
                : session.Player!.Scene.Map.ToProto(scene.FloorId);
            result.SceneMapInfoList.Add(map);
            if (map.Retcode != 0) result.Retcode = map.Retcode;
        }
        session.Send(CmdIds.GetSceneMapInfoScRsp, result);
    }
}
