using AbcDumper.Bin.Serialization;
using AbcDumper.Proto;
using Ellen.Database;
using Ellen.Game;
using Ellen.Gateway.Handlers;
using Ellen.Gateway.Protocol;
using Nanafey.Protocol;
using ProtoBuf;
using Serilog;

namespace Ellen.Gateway;

public static class GatewayRouter
{
    private static readonly Dictionary<CmdId, (Action<GatewaySession, byte[]> Handler, bool RequiresLogin)> Handlers = [];

    static GatewayRouter()
    {
        Register(CmdId.GetPlayerTokenReq, LoginHandlers.OnGetPlayerTokenReq, requiresLogin: false);
        Register(CmdId.PlayerLoginReq, LoginHandlers.OnPlayerLoginReq, requiresLogin: false);
        Register(CmdId.PlayerHeartBeatReq, PlayerHandlers.OnPlayerHeartBeatReq);
        Register(CmdId.ConnectionReportReq, PlayerHandlers.OnConnectionReportReq);
        Register(CmdId.PlayerGetBasicInfoReq, PlayerHandlers.OnPlayerGetBasicInfoReq);
        Register(CmdId.SetNicknameReq, PlayerHandlers.OnSetNicknameReq);
        Register(CmdId.PlayerGetWorldVarReq, SceneHandlers.OnPlayerGetWorldVarReq);
        Register(CmdId.GetPlayerAvatarReq, CustomizationHandlers.OnGetPlayerAvatarReq);
        Register(CmdId.GetTrainerDataReq, TrainerHandlers.OnGetTrainerDataReq);
        Register(CmdId.GetSpriteDataReq, SpriteHandlers.OnGetSpriteDataReq);
        Register(CmdId.GetChsPlayerTeamReq, ChsHandlers.OnGetChsPlayerTeamReq);
        Register(CmdId.GetChsMatchDataReq, ChsHandlers.OnGetChsMatchDataReq);
        Register(CmdId.GetSceneInfoReq, SceneHandlers.OnGetSceneInfoReq);
        Register(CmdId.SceneEntityMoveReq, SceneHandlers.OnSceneEntityMoveReq);
        Register(CmdId.GetTeleportReq, SceneHandlers.OnGetTeleportReq);
        Register(CmdId.GetMailReq, MailHandlers.OnGetMailReq);
        Register(CmdId.GetAdventureGuideDataReq, GuideHandlers.OnGetAdventureGuideDataReq);
        Register(CmdId.GetPataActivityReq, ActivityHandlers.OnGetPataActivityReq);

        // 只确认了 0.75.2 的查询配对和初始响应结构，暂不为这些命令赋予业务名称。
        Register(CmdId.FE1A800A2400EE18, (session, body) =>
        {
            AbcProtoSerializer.Default.Deserialize<FE1A800A2400EE18>(body);
            session.SendProto(CmdId.A0BAC4DB307A4DBE, new A0BAC4DB307A4DBE
            {
                Retcode = Retcode.RetSucc, F85A697365AAE3A2 = new(), F03335AB85CB9AF6 = new()
            });
        });
        Register(CmdId.EA4F91A8FDC3E224, (session, body) =>
        {
            // 客户端传入 packed ID 列表；本地玩家没有对应的已保存记录。
            AbcProtoSerializer.Default.Deserialize<EA4F91A8FDC3E224>(body);
            session.SendProto(CmdId.F7A35A78FE9F8E8C, new F7A35A78FE9F8E8C { Retcode = Retcode.RetSucc });
        });
        Register(CmdId.FF91DB3977125A30, (session, body) =>
        {
            AbcProtoSerializer.Default.Deserialize<FF91DB3977125A30>(body);
            session.SendProto(CmdId.AA61A93567AFFBD2, new AA61A93567AFFBD2 { Retcode = Retcode.RetSucc, F9F456ECCC040993 = new() });
        });

        // 仅匹配当前版本已核对的空查询和默认应答，不为未知命令自动生成应答。
        (CmdId Request, CmdId Response)[] emptyReplies =
        [
            (CmdId.GetBuffReq, CmdId.GetBuffRsp),
            (CmdId.GetPlayerTitleReq, CmdId.GetPlayerTitleRsp),
            (CmdId.GetArchiveReq, CmdId.GetArchiveRsp),
            (CmdId.GetBagReq, CmdId.GetBagRsp),
            (CmdId.GetShopListReq, CmdId.GetShopListRsp),
            (CmdId.GetMissionReq, CmdId.GetMissionRsp),
            (CmdId.GetDialogDataReq, CmdId.GetDialogDataRsp),
            (CmdId.GetQuestReq, CmdId.GetQuestRsp),
            (CmdId.GetDungeonReq, CmdId.GetDungeonRsp),
            (CmdId.StageGetRecordReq, CmdId.StageGetRecordRsp),
            (CmdId.GetTutorialReq, CmdId.GetTutorialRsp),
            (CmdId.GetGraphicsTutorialReq, CmdId.GetGraphicsTutorialRsp),
            (CmdId.GetShortMessageReq, CmdId.GetShortMessageRsp),

            // 只有请求和应答类型的配对已确认，保留原始名称。
            (CmdId.FC1BC4104749AF0C, CmdId.B69BFCD34B15C47C),
            (CmdId.B95182E6139A35D7, CmdId.E4538400FE5399C5),
            (CmdId.F31CD6C2065D5414, CmdId.AD7B201277D6D394),
            (CmdId.EA83510B0CBCB75A, CmdId.B50258C189103977),
            (CmdId.A26C3CBD19EFBDF0, CmdId.E3BCEC5215F72F0E),
            (CmdId.E7B1B7246C64249D, CmdId.A891B99B3559C565),
            (CmdId.B566853A21155709, CmdId.AB297B0DF6211595),
            (CmdId.AD839A872EE38861, CmdId.B87E5A800BA5646E),
            (CmdId.F36F8ACEB2A699DD, CmdId.AFCADDE2C88F5482),
            (CmdId.BC472A2D3335E128, CmdId.B08358009C233BEE),
            (CmdId.EC99D8E726B07EB5, CmdId.E6FEB306242E90E7),
            (CmdId.B12E1CB6AE736730, CmdId.F40F4B5464EF2ECA),
            (CmdId.A01969B002BB7488, CmdId.A7672692338CD2C3),
        ];
        foreach (var (request, response) in emptyReplies)
        {
            Register(request, (session, body) =>
            {
                if (body.Length != 0) throw new InvalidDataException("预期空请求正文。");
                session.Send(response, []);
            });
        }
    }

    private static void Register(CmdId command, Action<GatewaySession, byte[]> handler, bool requiresLogin = true)
        => Handlers.Add(command, (handler, requiresLogin));

    internal static bool CanHandle(CmdId command) => Handlers.ContainsKey(command);

    internal static void Dispatch(GatewaySession session, NetPacket packet)
    {
        if (session.IsClosed || !Handlers.TryGetValue((CmdId)packet.CmdId, out var endpoint)) return;
        try
        {
            if (!endpoint.RequiresLogin)
            {
                endpoint.Handler(session, packet.Body);
                return;
            }
            var player = session.Player ?? throw new PlayerActionException(1, "会话未认证。");
            lock (player.SyncRoot)
            {
                if (session.IsClosed) return;
                if (!session.IsLoggedIn || !ReferenceEquals(player.Session, session))
                    throw new PlayerActionException(1, "会话未登录或已被替换。");
                endpoint.Handler(session, packet.Body);
            }
        }
        catch (Exception exception) when (exception is PlayerActionException or AccountIdentityException or ProtoException or InvalidDataException)
        {
            // 不记录正文、票据或客户端可控的异常文本。
            Log.Warning("拒绝会话 {Conv} 的命令 {CommandId} ({Error})，正文 {BodyLength} 字节", session.Conv, packet.CmdId,
                exception.GetType().Name, packet.Body.Length);
            if (exception is ProtoException or InvalidDataException) session.Close(2);
        }
        catch (Exception exception)
        {
            Log.Error(exception, "处理 NexusAnima 命令 {CommandId} 失败", packet.CmdId);
            session.Close(2);
        }
    }
}
