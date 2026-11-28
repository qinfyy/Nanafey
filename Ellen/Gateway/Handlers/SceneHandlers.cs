using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Nanafey.Protocol;
using Serilog;

namespace Ellen.Gateway.Handlers;

internal static class SceneHandlers
{
    internal static void OnGetSceneInfoReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetSceneInfoReq>(body);
        var player = session.Player!;
        var scene = player.AdventureScene.BuildInfo();
        session.SendProto(CmdId.GetSceneInfoRsp, new GetSceneInfoRsp { Retcode = Retcode.RetSucc, SceneInfo = scene });
        Log.Debug("玩家 {Uid} 获取场景 {SceneId}，实体数 {EntityCount}", player.Uid, scene.SceneId, scene.SceneEntityList.Count);
    }

    internal static void OnSceneEntityMoveReq(GatewaySession session, byte[] body)
    {
        var request = AbcProtoSerializer.Default.Deserialize<SceneEntityMoveReq>(body);
        session.SendProto(CmdId.SceneEntityMoveRsp, new SceneEntityMoveRsp { Retcode = session.Player!.AdventureScene.Move(request) });
    }

    internal static void OnGetTeleportReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<GetTeleportReq>(body);
        session.SendProto(CmdId.GetTeleportRsp, session.Player!.AdventureProgress.GetTeleports());
    }

    internal static void OnPlayerGetWorldVarReq(GatewaySession session, byte[] body)
    {
        AbcProtoSerializer.Default.Deserialize<PlayerGetWorldVarReq>(body);
        session.SendProto(CmdId.PlayerGetWorldVarRsp, new PlayerGetWorldVarRsp { Retcode = Retcode.RetSucc });
    }
}
